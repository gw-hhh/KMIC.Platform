import { QueryClient, type QueryFunctionContext } from '@tanstack/vue-query';
import type { Session } from '@/platform/session/session';
import type { ApiClient } from './client';
import { KmicError } from './kmicError';

// 键类型取 query-core 基类，使子类 QueryClient 实例也能命中
type AnyQueryClient = QueryFunctionContext['client'];

const clients = new WeakMap<AnyQueryClient, ApiClient>();

export const maxQueryRetries = 2;

/** 身份变更时自动清缓存 */
export function createKmicQueryClient(options: { api: ApiClient; session: Session }): QueryClient {
  const client = new QueryClient({
    defaultOptions: {
      queries: {
        // 默认即时过期，低频数据需在各自查询单独配 staleTime
        staleTime: 0,
        // 切窗口不自动刷新，避免打断操作
        refetchOnWindowFocus: false,
        retry: (failureCount, error) => error instanceof KmicError && error.retryable && failureCount < maxQueryRetries,
      },
    },
  });
  clients.set(client, options.api);
  options.session.onEpochChanged(() => {
    client.clear();
  });
  return client;
}

export function apiOf(client: AnyQueryClient): ApiClient {
  const api = clients.get(client);
  if (api === undefined) {
    throw new Error('QueryClient 必须通过 createKmicQueryClient 创建');
  }
  return api;
}
