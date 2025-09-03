// import { useEventBus } from "@vueuse/core";

import { onMounted, onUnmounted, unref, watch, isReactive, toRaw } from "vue";

import { SPLIT } from "./WidgetNameSpace.js";
// const bus = useEventBus();

//命名空间拼接
class NamespaceCombiner {
  //是否包含命名空间
  static containsNamespace(_componentId) {
    return _componentId.includes(SPLIT); //简单实现
  }
  //增加命名空间
  static attachNamespace(_selfNamespace, _componentId) {
    return `${_selfNamespace}${SPLIT}${_componentId}`;
  }
  //**useComponentId */
  static getNamespaceComponentId(_componentId, _selfNamespace) {
    if (NamespaceCombiner.containsNamespace(_componentId)) {
      return _componentId;
    }
    return NamespaceCombiner.attachNamespace(_selfNamespace, _componentId);
  }
}

/**
 * @class WidgetCenter
 * 组件中心
 */
export class WidgetCenter {
  /**
   * 引用调用式
   */
  //componentList
  static componentList = new Map();
  //注册
  static useRegist(refId, component) {
    //挂载
    onMounted(() => {
      const id = unref(refId);
      if (id === null || id === undefined || id.trim() === "") {
        return;
      }
      WidgetCenter.setComponent(id, component);
    });

    //中途变化
    watch(refId, (newId, oldId) => {
      if (oldId !== null && oldId !== undefined && oldId.trim() !== "") {
        WidgetCenter.removeComponent(oldId);
      }

      if (newId !== null && newId !== undefined && newId.trim() !== "") {
        if (newId !== oldId) {
          WidgetCenter.setComponent(newId, component);
        }
      }
    });

    //卸载
    onUnmounted(() => {
      const id = unref(refId);
      if (id === null || id === undefined || id.trim() === "") {
        return;
      }
      WidgetCenter.removeComponent(id);
    });
  }
  //设置
  static setComponent(id, component) {
    WidgetCenter.componentList.set(id, component);
  }
  //删除
  static removeComponent(id) {
    WidgetCenter.componentList.delete(id);
  }
  //清空
  static clearAllComponents() {
    WidgetCenter.componentList.clear();
  }
  //执行
  static execute(id, method, params) {
    if (WidgetCenter.componentList.has(id)) {
      const { exposed = {} } = WidgetCenter.componentList.get(id);
      const plainExposed = isReactive(exposed) ? toRaw(exposed) : exposed;
      return plainExposed?.[method]?.(params); //params 包含 args data dataMergeMode outputVar
    }
    return undefined;
  }

  static executeWithNameSpace(id, _namespace, method, params) {
    const _target = NamespaceCombiner.getNamespaceComponentId(id, _namespace);
    return WidgetCenter.execute(_target, method, params);
  }
  /**
   * 消息中间件式
   */

  // static subscribe(listener) {
  //   const unsubscribe = bus.on(listener);
  //   return unsubscribe;
  // }

  // static send(message) {
  //   bus.emit(message);
  // }
}
