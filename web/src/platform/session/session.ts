/** 会话令牌（仅存内存）与 epoch 代际管理 */
export interface Session {
  readonly token: string | null;
  readonly epoch: number;
  setToken(token: string): void;
  changeIdentity(): void;
  expire(): void;
  onExpired(listener: () => void): () => void;
  onEpochChanged(listener: () => void): () => void;
}

export function createSession(): Session {
  let token: string | null = null;
  let epoch = 0;
  const expiredListeners = new Set<() => void>();
  const epochListeners = new Set<() => void>();

  function nextEpoch(): void {
    epoch++;
    // 快照遍历，防回调中增删订阅漏通知
    for (const listener of [...epochListeners]) {
      listener();
    }
  }

  return {
    get token() {
      return token;
    },
    get epoch() {
      return epoch;
    },
    setToken(value) {
      token = value;
    },
    changeIdentity() {
      nextEpoch();
    },
    expire() {
      // 先清令牌并递增 epoch，再通知失效监听者
      token = null;
      nextEpoch();
      for (const listener of [...expiredListeners]) {
        listener();
      }
    },
    onExpired(listener) {
      expiredListeners.add(listener);
      return () => expiredListeners.delete(listener);
    },
    onEpochChanged(listener) {
      epochListeners.add(listener);
      return () => epochListeners.delete(listener);
    },
  };
}
