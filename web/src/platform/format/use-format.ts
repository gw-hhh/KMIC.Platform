import { useCurrentUserStore } from '@/platform/session/current-user';
import { formatDateTime, timeZoneNote } from './date-time';

const browserTimeZone = (): string => Intl.DateTimeFormat().resolvedOptions().timeZone;

/** 按业务时区格式化时间 */
export function useFormat() {
  const currentUser = useCurrentUserStore();
  const zone = (): string => currentUser.me?.businessTimeZone ?? browserTimeZone();

  return {
    /** 精确至分钟；与浏览器时区不同时附加标注 */
    dateTime(value: string): string {
      const note = timeZoneNote(value, zone(), browserTimeZone());
      const text = formatDateTime(value, zone());
      return note === null ? text : `${text}（${note}）`;
    },
  };
}
