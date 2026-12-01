import { enumLabels, type EnumName } from '@/generated/enum-labels';

/** 取枚举显示名，未匹配时回退原编码 */
export function enumLabel(name: EnumName, code: string): string {
  const members: readonly { code: string; name: string }[] = enumLabels[name];
  return members.find((member) => member.code === code)?.name ?? code;
}
