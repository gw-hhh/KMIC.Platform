import type { ApiClient } from '@/platform/api';
import { KmicError } from '@/platform/api';
import type { useCurrentUserStore } from './current-user';
import type { Session } from './session';

type CurrentUser = ReturnType<typeof useCurrentUserStore>;

export interface AuthService {
  start(): Promise<void>;
  login(account: string, password: string): Promise<void>;
  logout(): Promise<void>;
  reload(): Promise<void>;
  changePassword(oldPassword: string | null, newPassword: string): Promise<void>;
  switchRole(roleId: string): Promise<void>;
}

export interface AuthServiceOptions {
  api: ApiClient;
  session: Session;
  currentUser: CurrentUser;
}

export function createAuthService({ api, session, currentUser }: AuthServiceOptions): AuthService {
  session.onExpired(() => {
    currentUser.setStatus('anonymous');
  });

  async function reload(): Promise<void> {
    try {
      const { data } = await api.GET('/api/v1/identity/me');
      if (data) {
        currentUser.setMe(data);
      }
    } catch (error) {
      if (!(error instanceof KmicError)) {
        throw error;
      }
      // 401 视为未登录，PasswordChangeRequired 引导至独立改密页，其余异常进入启动失败页供重试
      if (error.status === 401) {
        currentUser.setStatus('anonymous');
      } else if (error.code === 'Common.PasswordChangeRequired') {
        currentUser.setStatus('password-change-required');
      } else {
        currentUser.setStatus('failed', error);
      }
    }
  }

  return {
    async start() {
      currentUser.setStatus('starting');
      await reload();
    },

    async login(account, password) {
      const { data } = await api.POST('/api/v1/identity/auth/login', {
        body: { account, password, clientType: 'web' },
      });
      if (!data) {
        return;
      }
      // 先写入新令牌再递增 epoch 清空旧身份缓存，随后以新身份拉取 /me
      session.setToken(data.access_token);
      session.changeIdentity();
      await reload();
    },

    async logout() {
      try {
        await api.POST('/api/v1/identity/auth/logout');
      } finally {
        // 即使服务端注销请求失败，仍强制清理本地会话
        session.expire();
      }
    },

    reload,

    async changePassword(oldPassword, newPassword) {
      await api.POST('/api/v1/identity/auth/change-password', { body: { oldPassword, newPassword } });
      await reload();
    },

    async switchRole(roleId) {
      const { data } = await api.POST('/api/v1/identity/auth/switch-role', { body: { roleId } });
      if (data) {
        session.setToken(data.access_token);
      }
      // 先递增 epoch 清空旧角色缓存，再拉取新角色的权限与个人信息
      session.changeIdentity();
      await reload();
    },
  };
}
