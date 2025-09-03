<template>
    <div
      ref="el"
      :class="['context-menu', { 'context-menu--hide': !showContextMenu }, { 'context-menu--position-top': positionTop }]"
      :style="contextMenuStyle"
    >
      <slot></slot>
    </div>
  </template>
  
  <script setup name="ContextMenu">
  import { onMounted, onUnmounted, computed, watch, ref, nextTick } from 'vue'
  const el = ref(null)
  const x = ref(null)
  const y = ref(null)
  // 是否显示右键区域
  const showContextMenu = ref(false)
  // 右键菜单是否以选中点为左下的起点
  const positionTop = ref(false)
  const props = defineProps({
    contextMenuAxis: {
      type: Object,
      default: () => {
        return {
          x: null,
          y: null
        }
      }
    }
  })
  const contextMenuAxis = computed(() => props.contextMenuAxis)
  // 右键菜单实时位置
  const contextMenuStyle = computed(() => {
    const style = {}
    if (x.value !== null && y.value !== null) {
      style['left'] = `${x.value}px`
      style['top'] = `${y.value}px`
    }
    return style
  })
  
  const hideContextMenuHandle = () => {
    showContextMenu.value = false
  }
  
  onMounted(() => {
    watch(
      () => contextMenuAxis.value,
      async (newContextMenuAxis) => {
        const { x: _x, y: _y } = newContextMenuAxis
        if (_x !== null && _y !== null) {
          x.value = _x
          y.value = _y
          showContextMenu.value = true
  
          // 根据具体位置判断是否能显示全右键菜单组件
          await nextTick()
          if (y.value + el.value.clientHeight > window.innerHeight) {
            positionTop.value = true
          } else {
            positionTop.value = false
          }
        }
      },
      {
        deep: true
      }
    )
  
    window.addEventListener('click', hideContextMenuHandle)
  })
  
  onUnmounted(() => {
    window.removeEventListener('click', hideContextMenuHandle)
  })
  
  //暴露方法
  defineExpose({
    hideContextMenuHandle
  })
  </script>
  <style lang="scss">
  // 右键菜单组件
  .context-menu {
    position: fixed;
    font-size: 14px;
    background: #fff;
    padding: 10px;
    padding-bottom: 5px;
    box-shadow: 0px 0px 5px #ccc;
    border-radius: 5px;
    z-index: 200;
  }
  
  .context-menu--hide {
    display: none;
  }
  
  .context-menu--position-top {
    transform: translateY(-100%);
  }
  
  // 右键菜单自定义样式
  .context-menu-title {
    font-size: 14px;
    padding-left: 5px;
    padding-bottom: 5px;
    border-bottom: 1px solid #ccc;
    margin-bottom: 5px;
  }
  
  .context-menu-item {
    padding: 5px;
    cursor: pointer;
    border-radius: 5px;
    cursor: pointer;
  
    &:hover {
      background: #eee;
    }
  }
  </style>
  