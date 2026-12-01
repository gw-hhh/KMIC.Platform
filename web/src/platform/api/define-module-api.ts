import { queryOptions, type QueryKey } from '@tanstack/vue-query';
import type { FetchResponse, ParamsOption, RequestBodyOption } from 'openapi-fetch';
import type { paths } from '@/generated/api';
import { idempotentOperations } from '@/generated/operations';
import type { ApiClient } from './client';
import { apiOf } from './query-client';

type Method = 'get' | 'post' | 'put' | 'patch' | 'delete';
export type CommandMethod = 'POST' | 'PUT' | 'PATCH' | 'DELETE';

export type PathOf<M extends Method> = {
  [P in keyof paths]: [NonNullable<paths[P][M]>] extends [never] ? never : P;
}[keyof paths];

type Operation<M extends Method, P extends keyof paths> = NonNullable<paths[P][M]>;

type DataOf<Op> =
  Op extends Record<string | number, unknown>
    ? Extract<FetchResponse<Op, unknown, 'application/json'>, { error?: never }>['data'] extends infer Data
      ? [Data] extends [never]
        ? undefined
        : Data
      : never
    : never;

/** 无必填参数时允许省略入参 */
export type ArgsOf<Input> = object extends Input ? [input?: Input] : [input: Input];

export type QueryInput<P extends PathOf<'get'>> = ParamsOption<Operation<'get', P>>;
// 剔除 openapi-fetch GET 类型附带的 undefined
export type QueryData<P extends PathOf<'get'>> = Exclude<DataOf<Operation<'get', P>>, undefined>;

// 幂等键由 useCommand 统一生成，禁止调用方传入
type WithoutIdempotencyKey<Op> = Op extends { parameters: infer Params }
  ? Omit<Op, 'parameters'> & { parameters: Omit<Params, 'header'> & { header?: never } }
  : Op;

export type CommandInput<M extends CommandMethod, P extends PathOf<Lowercase<M>>> = ParamsOption<
  WithoutIdempotencyKey<Operation<Lowercase<M>, P>>
> &
  RequestBodyOption<Operation<Lowercase<M>, P>>;
export type CommandData<M extends CommandMethod, P extends PathOf<Lowercase<M>>> = DataOf<Operation<Lowercase<M>, P>>;

export interface CommandDef<Input, Data> {
  readonly module: string;
  readonly method: CommandMethod;
  readonly path: string;
  /** 来自 x-idempotent，重试/确认须复用同一幂等键 */
  readonly idempotent: boolean;
  send(api: ApiClient, input: Input, options?: { idempotencyKey?: string }): Promise<Data>;
}

// 泛型路径无法触发 openapi-fetch 字面量推断，由 defineModuleApi 约束类型
interface LooseClient {
  request(method: string, url: string, init: Record<string, unknown>): Promise<{ data?: unknown }>;
}

function loose(api: ApiClient): LooseClient {
  return api as unknown as LooseClient;
}

function createQuery<P extends PathOf<'get'>>(module: string, path: P) {
  // 以 ['kmic', module, path] 为前缀，便于 .all 批量失效缓存
  const all: QueryKey = ['kmic', module, path];
  const key = (...[input]: ArgsOf<QueryInput<P>>): QueryKey => [
    ...all,
    (input as { params?: unknown } | undefined)?.params ?? {},
  ];

  return {
    path,
    all,
    key,
    options: (...args: ArgsOf<QueryInput<P>>) =>
      queryOptions({
        queryKey: key(...args),
        queryFn: async ({ client, signal }) => {
          const init = (args[0] ?? {}) as Record<string, unknown>;
          const { data } = await loose(apiOf(client)).request('GET', path, { ...init, signal });
          return data as QueryData<P>;
        },
      }),
  };
}

function createCommand<M extends CommandMethod, P extends PathOf<Lowercase<M>>>(
  module: string,
  method: M,
  path: P,
): CommandDef<CommandInput<M, P>, CommandData<M, P>> {
  return {
    module,
    method,
    path,
    idempotent: idempotentOperations.has(`${method} ${path}`),
    async send(api, input, options) {
      const key = options?.idempotencyKey;
      const init = {
        ...(input as Record<string, unknown>),
        ...(key === undefined ? {} : { headers: { 'Idempotency-Key': key } }),
      };
      const { data } = await loose(api).request(method, path, init);
      return data as CommandData<M, P>;
    },
  };
}

export interface ModuleApiBuilder {
  query: <P extends PathOf<'get'>>(path: P) => ReturnType<typeof createQuery<P>>;
  command: <M extends CommandMethod, P extends PathOf<Lowercase<M>>>(
    method: M,
    path: P,
  ) => CommandDef<CommandInput<M, P>, CommandData<M, P>>;
}

export function defineModuleApi<T>(module: string, build: (builder: ModuleApiBuilder) => T): T {
  return build({
    query: (path) => createQuery(module, path),
    command: (method, path) => createCommand(module, method, path),
  });
}
