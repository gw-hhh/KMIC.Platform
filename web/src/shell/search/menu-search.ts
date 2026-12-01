import type { MenuNode } from '@/platform/routing';
import type { IconName } from '@/platform/ui/icons';

export interface SearchEntry {
  routeName: string;
  title: string;
  icon?: IconName;
  folders: readonly string[];
}

export interface SearchHit {
  entry: SearchEntry;
  /** 标题命中字符索引 */
  indices: readonly number[];
}

export type Matcher = (text: string, keyword: string) => readonly number[] | null;

export function toSearchEntries(nodes: readonly MenuNode[], folders: readonly string[] = []): SearchEntry[] {
  return nodes.flatMap((node) =>
    node.routeName === undefined
      ? toSearchEntries(node.children, [...folders, node.title])
      : [{ routeName: node.routeName, title: node.title, ...(node.icon ? { icon: node.icon } : {}), folders }],
  );
}

/** 忽略大小写的子序列匹配 */
export const matchInOrder: Matcher = (text, keyword) => {
  const source = text.toLowerCase();
  const indices: number[] = [];
  let from = 0;
  for (const char of keyword.toLowerCase()) {
    const index = source.indexOf(char, from);
    if (index < 0) {
      return null;
    }
    indices.push(index);
    from = index + char.length;
  }
  return indices;
};

const isContiguous = (indices: readonly number[]): boolean =>
  indices.every((index, i) => i === 0 || index === (indices[i - 1] ?? 0) + 1);

/** 搜索菜单，连续命中优先 */
export function searchMenu(entries: readonly SearchEntry[], keyword: string, match: Matcher): SearchHit[] {
  const text = keyword.replaceAll(/\s+/g, '');
  if (text === '') {
    return [];
  }
  const hits = entries.flatMap((entry) => {
    const indices = match(entry.title, text);
    return indices === null ? [] : [{ entry, indices }];
  });
  const rank = (hit: SearchHit): number => (isContiguous(hit.indices) ? 0 : 1);
  return hits.sort((a, b) => rank(a) - rank(b));
}

/** 懒加载拼音匹配器，支持全拼、首字母及原字符匹配 */
export async function loadPinyinMatcher(): Promise<Matcher> {
  const { match } = await import('pinyin-pro');
  return (text, keyword) => match(text, keyword) ?? matchInOrder(text, keyword);
}
