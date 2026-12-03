import { readonly, ref, type Ref } from 'vue';

export const unreadInterval = 30_000;

export interface UnreadLocks {
  request(name: string, options: { signal: AbortSignal }, callback: () => Promise<void>): Promise<unknown>;
}

export interface UnreadChannel {
  postMessage(message: unknown): void;
  addEventListener(type: 'message', listener: (event: MessageEvent) => void): void;
  close(): void;
}

export interface UnreadEnvironment {
  /** 跨页互斥锁，不可用时传 null 退化为各页独立轮询 */
  locks: UnreadLocks | null;
  openChannel: ((name: string) => UnreadChannel) | null;
  isVisible: () => boolean;
  onVisibilityChange: (listener: () => void) => () => void;
  now: () => number;
}

export interface UnreadCounter {
  readonly count: Readonly<Ref<number | null>>;
  refresh(): Promise<void>;
  set(count: number): void;
  stop(): void;
}

interface CountMessage {
  count: number;
  at: number;
}

function isCountMessage(data: unknown): data is CountMessage {
  return (
    typeof data === 'object' &&
    data !== null &&
    typeof (data as CountMessage).count === 'number' &&
    typeof (data as CountMessage).at === 'number'
  );
}

export function browserEnvironment(): UnreadEnvironment {
  return {
    locks: 'locks' in navigator ? navigator.locks : null,
    openChannel: typeof BroadcastChannel === 'undefined' ? null : (name) => new BroadcastChannel(name),
    isVisible: () => document.visibilityState === 'visible',
    onVisibilityChange(listener) {
      document.addEventListener('visibilitychange', listener);
      return () => {
        document.removeEventListener('visibilitychange', listener);
      };
    },
    now: () => Date.now(),
  };
}

/** 跨页单可见页轮询并广播未读数，不可见时让出 */
export function createUnreadCounter(options: {
  userId: string;
  fetchCount: () => Promise<number>;
  environment: UnreadEnvironment;
}): UnreadCounter {
  const { environment: env, fetchCount } = options;
  const name = `kmic-unread.${options.userId}`;
  const count = ref<number | null>(null);
  let lastAt = Number.NEGATIVE_INFINITY;
  // 版本号递增，丢弃过期响应
  let version = 0;
  let stopped = false;
  let leading: AbortController | null = null;
  let timer: ReturnType<typeof setTimeout> | undefined;
  let wake: (() => void) | null = null;

  const channel = env.openChannel?.(name) ?? null;
  channel?.addEventListener('message', (event) => {
    if (isCountMessage(event.data)) {
      apply(event.data);
    }
  });

  function apply(message: CountMessage): void {
    version++;
    count.value = message.count;
    lastAt = message.at;
    // 唤醒主循环重算等待间隔
    wake?.();
  }

  function publish(value: number): void {
    const message = { count: value, at: env.now() };
    apply(message);
    channel?.postMessage(message);
  }

  async function refresh(): Promise<void> {
    const started = version;
    try {
      const value = await fetchCount();
      if (version === started) {
        publish(value);
      }
    } catch {
      // 失败保留原计数，推进 lastAt 防立即空转重试
      lastAt = env.now();
    }
  }

  async function lead(signal: AbortSignal): Promise<void> {
    signal.addEventListener('abort', () => wake?.(), { once: true });
    while (!signal.aborted) {
      const wait = lastAt + unreadInterval - env.now();
      if (wait <= 0) {
        await refresh();
        continue;
      }
      await new Promise<void>((resolve) => {
        wake = resolve;
        timer = setTimeout(resolve, wait);
      });
      clearTimeout(timer);
      wake = null;
    }
  }

  // 仅可见时争抢主控锁；切后台立即 abort 让出主控权
  function update(): void {
    const shouldLead = !stopped && env.isVisible();
    if (shouldLead && leading === null) {
      const controller = new AbortController();
      leading = controller;
      const run = (): Promise<void> => lead(controller.signal);
      const started = env.locks === null ? run() : env.locks.request(name, { signal: controller.signal }, run);
      // 忽略等锁中止时的 AbortError
      void Promise.resolve(started).catch(() => undefined);
    } else if (!shouldLead && leading !== null) {
      leading.abort();
      leading = null;
    }
  }

  const stopWatching = env.onVisibilityChange(update);
  // 启动先查一次再争锁，免等首个轮询周期
  void refresh().finally(update);

  return {
    count: readonly(count),
    refresh,
    set: publish,
    stop() {
      stopped = true;
      update();
      stopWatching();
      channel?.close();
    },
  };
}
