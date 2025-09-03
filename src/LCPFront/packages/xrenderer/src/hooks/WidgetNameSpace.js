import { ref, toRef, provide, inject, computed } from "vue";
/**
 * @class 组件的一些通用方法
 */

//PROP_KEY
const PROP_NAMESPACE_KEY = "namespace";
//PROVIDE_KEY
const NAMESPACE_KEY = "NAME_SPACE_KEY";
//ID_KEY
const ID_KEY = "id";
//GLOBAL_NAMESPACE
const GLOBAL_NAMESPACE = "@global";
//SPLIT
export const SPLIT = "@@";

//是否包含命名空间
const containsNamespace = (_componentId) => {
  return _componentId.includes(SPLIT); //简单实现
};

//增加命名空间
const attachNamespace = (_selfNamespace, _componentId) => {
  return `${_selfNamespace}${SPLIT}${_componentId}`;
};
export class WidgetNameSpace {
  static createGlobalNamespace() {
    const globalNamespace = ref(GLOBAL_NAMESPACE);
    provide(NAMESPACE_KEY, globalNamespace);
    return globalNamespace;
  }

  static createOwnNamespace(props) {
    const parentNamespace = WidgetNameSpace.useNamespace();
    const currentNamespace = toRef(props, PROP_NAMESPACE_KEY);
    const _namespace = computed(() => {
      return currentNamespace.value
        ? currentNamespace.value
        : parentNamespace.value;
    });
    provide(NAMESPACE_KEY, _namespace);
    return _namespace;
  }

  static useNamespace() {
    return inject(NAMESPACE_KEY);
  }

  static useId(props) {
    const currentNamespace = WidgetNameSpace.useNamespace();
    return computed(
      () => `${currentNamespace.value}${SPLIT}${toRef(props, ID_KEY).value}`
    );
  }

  //**useComponentId */
  static getNamespaceComponentId(_componentId, _selfNamespace) {
    if (containsNamespace(_componentId)) {
      return _componentId;
    }
    return attachNamespace(_selfNamespace, _componentId);
  }
}
