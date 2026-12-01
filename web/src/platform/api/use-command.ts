import { useQueryClient, type QueryKey } from '@tanstack/vue-query';
import { injectPage } from '@/platform/page';
import { createCommandRunner, type CommandHandle } from './command-runner';
import type { CommandDef } from './define-module-api';
import { isJobAccepted, jobsApi } from './jobs';
import { useApi } from './use-api';

export interface UseCommandOptions<Data> {
  invalidates?: readonly QueryKey[] | ((data: Data) => readonly QueryKey[]);
}

/** 执行命令并把 saving/unknown 状态同步至当前页面 */
export function useCommand<Input, Data>(
  def: CommandDef<Input, Data>,
  options: UseCommandOptions<Data> = {},
): CommandHandle<Input, Data> {
  const queryClient = useQueryClient();
  const handle = createCommandRunner({
    def,
    api: useApi(),
    onSucceeded(data) {
      const keys = typeof options.invalidates === 'function' ? options.invalidates(data) : (options.invalidates ?? []);
      // 提交后台作业后立即失效作业列表缓存
      const all = isJobAccepted(data) ? [...keys, jobsApi.myJobs.all] : keys;
      for (const queryKey of all) {
        void queryClient.invalidateQueries({ queryKey });
      }
    },
  });

  const page = injectPage();
  page?.trackSaving(() => handle.state.value === 'saving');
  page?.trackUnknown(() => handle.state.value === 'unknown');
  return handle;
}
