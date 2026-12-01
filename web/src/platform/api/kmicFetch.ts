import type { components } from '@/generated/api';
import type { Session } from '@/platform/session/session';
import { KmicError, type KmicOutcome } from './kmicError';

type AuthTokens = components['schemas']['AuthTokens'];

const readMethods = new Set(['GET', 'HEAD', 'OPTIONS']);

/** navigator.locks 的最小接口 */
export interface RefreshLocks {
  request<T>(name: string, callback: () => Promise<T>): Promise<T>;
}

export interface KmicFetchOptions {
  session: Session;
  fetch?: typeof fetch;
  origin?: string;
  refreshUrl?: string;
  /** 单次请求超时时间（毫秒），略长于后端 30 秒超时阈值 */
  timeoutMs?: number;
  /** 用于多标签页间互斥刷新令牌的锁实现 */
  locks?: RefreshLocks | null;
  newId?: () => string;
}

const authPaths = ['/auth/login', '/auth/refresh'];

/** 供 openapi-fetch 使用的请求包装器：负责注入令牌、401 自动刷新、幂等键透传、epoch 校验与错误归一化 */
export function createKmicFetch(options: KmicFetchOptions): (request: Request) => Promise<Response> {
  const session = options.session;
  const send = options.fetch ?? globalThis.fetch.bind(globalThis);
  const origin = options.origin ?? globalThis.location.origin;
  const refreshUrl = new URL(options.refreshUrl ?? '/api/v1/identity/auth/refresh', origin).href;
  const timeoutMs = options.timeoutMs ?? 35_000;
  const newId = options.newId ?? (() => crypto.randomUUID());
  const locks = options.locks === undefined ? defaultLocks() : options.locks;

  let refreshing: Promise<boolean> | null = null;

  return async (request) => {
    const isWrite = !readMethods.has(request.method.toUpperCase());
    const epoch = session.epoch;
    // 先克隆留底：fetch 消费请求体流后无法复发，401 刷新成功后需基于 pristine 原样重放
    const pristine = request.clone();
    // 写请求优先沿用调用方传入的幂等键，未传时在此兜底生成，防止 401 重放导致重复落库
    const idempotencyKey = isWrite ? (request.headers.get('Idempotency-Key') ?? newId()) : null;

    let expired = false;
    let response = await attempt(pristine, request);
    if (response.status === 401 && !isAuthRequest(request.url)) {
      if (await refresh()) {
        // 复用原幂等键重放请求，避免重复执行
        response = await attempt(pristine, request);
      } else {
        session.expire();
        expired = true;
      }
    }

    // 刷新失败调用 session.expire() 时 epoch 也会递增，该场景仍按原 401 报错，不改抛 aborted
    if (!expired && session.epoch !== epoch) {
      throw new KmicError({ kind: 'aborted', message: '身份已变化，请求结果已丢弃' });
    }

    if (!response.ok) {
      throw await toError(response, isWrite);
    }

    return response;

    async function attempt(source: Request, original: Request): Promise<Response> {
      const headers = new Headers(source.headers);
      if (session.token !== null && !isAuthRequest(source.url)) {
        headers.set('Authorization', `Bearer ${session.token}`);
      }

      if (idempotencyKey !== null) {
        headers.set('Idempotency-Key', idempotencyKey);
      }

      // 每次发送基于 pristine 重新构造 Request，并合并调用方取消信号与单次超时信号
      const outgoing = new Request(source.clone(), { headers, signal: signalOf(original.signal) });
      try {
        return await send(outgoing);
      } catch (error) {
        throw toTransportError(error, isWrite, original.signal);
      }
    }
  };

  function signalOf(caller: AbortSignal): AbortSignal {
    return AbortSignal.any([caller, AbortSignal.timeout(timeoutMs)]);
  }

  // 同标签页并发 401 复用同一次刷新；跨标签页通过互斥锁串行化，避免旋转刷新令牌并发失效
  function refresh(): Promise<boolean> {
    refreshing ??= (locks === null ? doRefresh() : locks.request('kmic-refresh', doRefresh)).finally(() => {
      refreshing = null;
    });
    return refreshing;
  }

  async function doRefresh(): Promise<boolean> {
    let response: Response;
    try {
      // 刷新接口依赖 Cookie 凭据，携带自定义请求头以通过后端 CSRF 校验，并设超时避免长时间占用跨页锁
      response = await send(
        new Request(refreshUrl, {
          method: 'POST',
          headers: { 'X-Requested-With': 'kmic' },
          signal: AbortSignal.timeout(timeoutMs),
        }),
      );
    } catch (error) {
      throw toTransportError(error, false, undefined);
    }

    if (!response.ok) {
      return false;
    }

    const tokens = (await response.json()) as AuthTokens;
    session.setToken(tokens.access_token);
    return true;
  }
}

// 非安全上下文（如非 HTTPS）下不提供 navigator.locks
function defaultLocks(): RefreshLocks | null {
  return 'locks' in globalThis.navigator ? globalThis.navigator.locks : null;
}

function isAuthRequest(url: string): boolean {
  const path = new URL(url, 'http://localhost').pathname;
  return authPaths.some((suffix) => path.endsWith(suffix));
}

function toTransportError(error: unknown, isWrite: boolean, caller: AbortSignal | undefined): KmicError {
  if (error instanceof KmicError) {
    return error;
  }

  // 写请求超时或断网时无法确认服务端是否已执行，标记为 unknown；调用方主动取消视为已放弃，不标 unknown
  const unknown: KmicOutcome | undefined = isWrite ? 'unknown' : undefined;
  if (caller?.aborted === true) {
    return new KmicError({ kind: 'aborted', message: '请求已取消', cause: error });
  }

  if (error instanceof DOMException && error.name === 'TimeoutError') {
    return new KmicError({
      kind: 'timeout',
      message: '请求超时',
      ...(unknown === undefined ? {} : { outcome: unknown }),
      cause: error,
    });
  }

  return new KmicError({
    kind: 'network',
    message: '网络连接失败，请检查网络',
    ...(unknown === undefined ? {} : { outcome: unknown }),
    cause: error,
  });
}

async function toError(response: Response, isWrite: boolean): Promise<KmicError> {
  const retryAfter = parseRetryAfter(response.headers.get('Retry-After'));
  const traceId = response.headers.get('X-Trace-Id') ?? undefined;
  const problem = await readProblem(response);
  const outcome = isWrite ? outcomeOf(response.status, problem?.code) : undefined;
  return problem === null
    ? KmicError.fromStatus(response.status, traceId, outcome)
    : KmicError.fromProblem(problem, retryAfter, outcome);
}

// 500 与标记为 Common.ResultUnknown 的 503 无法确认服务端是否已生效
function outcomeOf(status: number, code: string | undefined): KmicOutcome {
  return status === 500 || (status === 503 && code === 'Common.ResultUnknown') ? 'unknown' : 'failed';
}

async function readProblem(response: Response): Promise<components['schemas']['KmicProblem'] | null> {
  const type = response.headers.get('Content-Type') ?? '';
  if (!type.includes('json')) {
    return null;
  }

  try {
    const body = (await response.json()) as Partial<components['schemas']['KmicProblem']>;
    return typeof body.code === 'string' && typeof body.title === 'string'
      ? (body as components['schemas']['KmicProblem'])
      : null;
  } catch {
    return null;
  }
}

function parseRetryAfter(value: string | null): number | undefined {
  if (value === null) {
    return undefined;
  }

  const seconds = Number(value);
  return Number.isFinite(seconds) && seconds >= 0 ? seconds : undefined;
}
