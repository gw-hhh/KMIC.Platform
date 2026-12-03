<script setup lang="ts">
// 滚动容器：顶底渐显阴影提示可滚动，参考 Vben Admin（MIT）
import { ref } from 'vue';

const atTop = ref(true);
const atBottom = ref(false);

function onScroll(event: Event): void {
  const box = event.target as HTMLElement;
  atTop.value = box.scrollTop <= 0;
  // 留 1px 容差防 scrollTop 小数误差
  atBottom.value = box.scrollTop + box.clientHeight >= box.scrollHeight - 1;
}
</script>

<template>
  <div class="scroll-shadow">
    <div class="shadow is-top" :class="{ 'is-visible': !atTop }" />
    <div class="scroll-body" @scroll.passive="onScroll">
      <slot />
    </div>
    <div class="shadow is-bottom" :class="{ 'is-visible': !atTop && !atBottom }" />
  </div>
</template>

<style scoped lang="scss">
.scroll-shadow {
  position: relative;
  display: flex;
  flex-direction: column;
  min-height: 0;
}

.scroll-body {
  flex: 1;
  min-height: 0;
  overflow: hidden auto;
}

.shadow {
  position: absolute;
  right: 0;
  left: 0;
  z-index: 1;
  height: 48px;
  pointer-events: none;
  opacity: 0;
  transition: opacity var(--kmic-motion-slow) ease-in-out;

  &.is-visible {
    opacity: 1;
  }

  &.is-top {
    top: 0;
    background: linear-gradient(to bottom, var(--kmic-sidebar-background), transparent);

    &.is-visible {
      border-top: 1px solid var(--kmic-sidebar-border);
    }
  }

  &.is-bottom {
    bottom: 0;
    background: linear-gradient(to top, var(--kmic-sidebar-background), transparent);

    &.is-visible {
      border-bottom: 1px solid var(--kmic-sidebar-border);
    }
  }
}
</style>
