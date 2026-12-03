import { computed, type ComputedRef } from 'vue';
import type { PermissionCode } from '@/generated/permissions';
import { useCurrentUserStore } from '@/platform/session/current-user';

export function useCan(permission: PermissionCode): ComputedRef<boolean> {
  const currentUser = useCurrentUserStore();
  return computed(() => currentUser.has(permission));
}
