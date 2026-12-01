import { createRouter, createWebHistory, type Router } from 'vue-router';
import type { RouteCatalog } from '@/platform/routing';
import type { useCurrentUserStore } from '@/platform/session/current-user';
import type { NavigationState } from '@/shell/navigation-state';
import type { useShellSettingsStore } from '@/shell/settings/shell-settings-store';
import type { Workspace } from '@/shell/workspace/workspace';

export interface RouterDeps {
  workspace: Workspace;
  navigation: NavigationState;
  currentUser: ReturnType<typeof useCurrentUserStore>;
  shellSettings: ReturnType<typeof useShellSettingsStore>;
  loginRestored: Promise<void>;
}

// 工作区页面由 ShellLayout 内的 TabContent 统一托管渲染，路由表仅负责路径匹配与参数解析，故使用空占位组件
const stub = { render: () => null };

export function createAppRouter(catalog: RouteCatalog): Router {
  return createRouter({
    history: createWebHistory(),
    routes: [
      {
        path: '/login',
        name: 'auth.login',
        component: () => import('@/shell/pages/LoginPage.vue'),
        meta: { layout: 'blank' },
      },
      {
        path: '/auth/change-password',
        name: 'auth.change-password',
        component: () => import('@/shell/pages/StandalonePasswordPage.vue'),
        meta: { layout: 'blank' },
      },
      {
        path: '/auth/select-role',
        name: 'auth.select-role',
        component: () => import('@/shell/pages/RoleSelectPage.vue'),
        meta: { layout: 'blank' },
      },
      {
        path: '/auth/startup-error',
        name: 'auth.startup-error',
        component: () => import('@/shell/pages/StartupErrorPage.vue'),
        meta: { layout: 'blank' },
      },
      ...catalog.entries.map((entry) => ({ path: entry.path, name: entry.name, component: stub })),
      { path: '/:pathMatch(.*)*', name: 'not-found', component: () => import('@/shell/pages/NotFoundPage.vue') },
    ],
  });
}

export function installNavigationGuards(router: Router, deps: RouterDeps): void {
  const { workspace, navigation, currentUser, shellSettings } = deps;
  let shellReadyFor: string | null = null;

  async function prepareShell(userId: string): Promise<void> {
    if (shellReadyFor === userId) {
      return;
    }
    await shellSettings.load();
    workspace.reset();
    workspace.restore();
    workspace.ensureHome();
    shellReadyFor = userId;
  }

  router.beforeEach(async (to) => {
    navigation.start();
    await deps.loginRestored;

    // 未就绪状态下仅允许停留在对应的认证引导页
    const forced: Partial<Record<typeof currentUser.status, string>> = {
      anonymous: 'auth.login',
      'password-change-required': 'auth.change-password',
      'role-unavailable': 'auth.select-role',
      failed: 'auth.startup-error',
    };
    const target = forced[currentUser.status];
    if (target !== undefined) {
      // 退出或未能进入系统时重置就绪标记，确保下次即使同一账号登录也重新加载偏好并重建工作区
      shellReadyFor = null;
      if (to.name === target) {
        return true;
      }
      // 仅记录业务页路径作为登录后回跳目标，跳过首页与独立认证页，避免登录后循环跳转
      const redirect = to.fullPath === '/' || to.meta['layout'] === 'blank' ? {} : { redirect: to.fullPath };
      return { name: target, query: currentUser.status === 'anonymous' ? redirect : {} };
    }

    if (to.meta['layout'] === 'blank') {
      return '/';
    }
    if (currentUser.me) {
      await prepareShell(currentUser.me.userId);
    }
    return workspace.beforeNavigate(to);
  });

  router.afterEach((to, _from, failure) => {
    navigation.finish();
    if (!failure && currentUser.status === 'ready' && to.meta['layout'] !== 'blank') {
      workspace.commit(to);
    }
  });

  router.onError(() => {
    navigation.finish();
  });
}
