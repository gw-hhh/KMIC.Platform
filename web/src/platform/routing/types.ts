import type { Component } from 'vue';
import type { PermissionCode } from '@/generated/permissions';
import type { IconName } from '@/platform/ui/icons';

export type RouteParams = Readonly<Record<string, string>>;

export type TabMode =
  | { readonly mode: 'singleton' }
  | { readonly mode: 'byParams'; readonly params: readonly string[] }
  | { readonly mode: 'multiple' };

export interface MenuGroup {
  key: string;
  title: string;
  icon: IconName;
  order: number;
  parent?: string;
}

export interface MenuPlacement {
  group: string;
  order: number;
}

export type PageLoader = () => Promise<{ default: Component }>;

export interface RouteEntry {
  /** 路由名称，格式为 `模块.页面` */
  name: string;
  path: string;
  title: string;
  icon?: IconName;
  /** 省略则不进侧栏菜单 */
  menu?: MenuPlacement;
  /** 所需权限（全部满足），无限制传空数组 */
  requires: readonly PermissionCode[];
  tab: TabMode;
  parent?: string;
  component: PageLoader;
}

export interface MenuNode {
  key: string;
  title: string;
  icon?: IconName;
  routeName?: string;
  children: readonly MenuNode[];
}

export interface Crumb {
  title: string;
  key?: string;
  icon?: IconName;
  routeName?: string;
}
