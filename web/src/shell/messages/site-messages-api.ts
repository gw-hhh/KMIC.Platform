import type { components } from '@/generated/api';
import { defineModuleApi } from '@/platform/api';

export type SiteMessage = components['schemas']['SiteMessageItem'];

export const siteMessagesApi = defineModuleApi('notifications', ({ query, command }) => ({
  list: query('/api/v1/notifications/site-messages'),
  unreadCount: query('/api/v1/notifications/site-messages/unread-count'),
  markRead: command('POST', '/api/v1/notifications/site-messages/{id}/read'),
  markAllRead: command('POST', '/api/v1/notifications/site-messages/read-all'),
}));

export function isInternalLink(link: string): boolean {
  return link.startsWith('/') && !link.startsWith('//') && !link.startsWith('/\\');
}
