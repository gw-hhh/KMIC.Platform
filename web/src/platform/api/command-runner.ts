import { computed, readonly, ref, type ComputedRef, type Ref } from 'vue';
import type { ApiClient } from './client';
import type { CommandDef } from './define-module-api';
import { KmicError } from './kmicError';

export type CommandState = 'idle' | 'saving' | 'succeeded' | 'failed' | 'unknown';

export type CommandResult<Data> = { ok: true; data: Data } | { ok: false; error: KmicError };

export interface CommandHandle<Input, Data> {
  readonly state: Readonly<Ref<CommandState>>;
  readonly error: Readonly<Ref<KmicError | null>>;
  /** 结果未知且有幂等键时可重发确认 */
  readonly canConfirm: ComputedRef<boolean>;
  /** 发起提交；在途时复用当前请求 */
  run(input: Input): Promise<CommandResult<Data>>;
  /** 结果未知时以原幂等键重发确认 */
  confirm(): Promise<CommandResult<Data>>;
  reset(): void;
}

export interface CommandRunnerOptions<Input, Data> {
  def: CommandDef<Input, Data>;
  api: ApiClient;
  onSucceeded?: (data: Data) => void;
  newId?: () => string;
  sleep?: (ms: number) => Promise<void>;
}

/** 409 处理中重试退避（毫秒） */
export const inProgressDelays = [1000, 2000, 4000, 4000, 4000] as const;

const unconfirmed = (): KmicError =>
  new KmicError({ kind: 'client', message: '上次提交结果待确认，请先重试确认或核对后再提交' });

const nothingToConfirm = (): KmicError => new KmicError({ kind: 'client', message: '没有需要确认的提交' });

interface Intent<Input> {
  input: Input;
  idempotencyKey: string | undefined;
}

/** 管理命令提交、幂等重试与待确认重发 */
export function createCommandRunner<Input, Data>(
  options: CommandRunnerOptions<Input, Data>,
): CommandHandle<Input, Data> {
  const { def, api } = options;
  const newId = options.newId ?? (() => crypto.randomUUID());
  const sleep = options.sleep ?? ((ms: number) => new Promise<void>((resolve) => setTimeout(resolve, ms)));

  const state = ref<CommandState>('idle');
  const error = ref<KmicError | null>(null);
  let intent: Intent<Input> | null = null;
  let inflight: Promise<CommandResult<Data>> | null = null;

  const canConfirm = computed(() => state.value === 'unknown' && intent?.idempotencyKey !== undefined);

  function run(input: Input): Promise<CommandResult<Data>> {
    // 防双击并发；上次结果待确认前禁止新提交
    if (inflight !== null) {
      return inflight;
    }
    if (state.value === 'unknown') {
      return Promise.resolve({ ok: false, error: unconfirmed() });
    }
    intent = { input: freeze(input), idempotencyKey: def.idempotent ? newId() : undefined };
    return execute(intent);
  }

  function confirm(): Promise<CommandResult<Data>> {
    if (inflight !== null) {
      return inflight;
    }
    if (!canConfirm.value || intent === null) {
      return Promise.resolve({ ok: false, error: nothingToConfirm() });
    }
    return execute(intent);
  }

  function reset(): void {
    if (inflight === null) {
      intent = null;
      state.value = 'idle';
      error.value = null;
    }
  }

  function execute(current: Intent<Input>): Promise<CommandResult<Data>> {
    state.value = 'saving';
    error.value = null;
    inflight = attempt(current).finally(() => {
      inflight = null;
    });
    return inflight;
  }

  async function attempt(current: Intent<Input>): Promise<CommandResult<Data>> {
    for (let retry = 0; ; retry++) {
      try {
        const sendOptions = current.idempotencyKey === undefined ? {} : { idempotencyKey: current.idempotencyKey };
        const data = await def.send(api, current.input, sendOptions);
        intent = null;
        state.value = 'succeeded';
        options.onSucceeded?.(data);
        return { ok: true, data };
      } catch (caught) {
        if (!(caught instanceof KmicError)) {
          intent = null;
          state.value = 'failed';
          throw caught;
        }
        // 同幂等键仍在执行时按退避间隔复用原键轮询
        const delay = inProgressDelays[retry];
        if (caught.code === 'Common.RequestInProgress' && delay !== undefined) {
          await sleep(delay);
          continue;
        }
        error.value = caught;
        if (caught.outcome === 'unknown') {
          // 保留冻结 intent 供 confirm() 重发；无幂等键时需人工核对后 reset()
          state.value = 'unknown';
        } else {
          intent = null;
          state.value = 'failed';
        }
        return { ok: false, error: caught };
      }
    }
  }

  return { state: readonly(state), error: readonly(error), canConfirm, run, confirm, reset };
}

// 深拷贝剥离响应式代理，防表单改动污染重发载荷
function freeze<T>(input: T): T {
  return input === undefined ? input : (JSON.parse(JSON.stringify(input)) as T);
}
