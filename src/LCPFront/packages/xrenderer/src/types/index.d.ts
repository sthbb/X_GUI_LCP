declare module "vue/types/options" {
  interface PropType<T = any> {}
  interface SelectOptions {
    /** 键 */
    label: string;
    /** 值 */
    value: any;
  }

  interface PropOptions<T = any> {
    /** 类型 */
    type?: PropType<T>;
    /** 必填 */
    required?: boolean;
    /** 默认值 */
    default?: T | null | undefined | (() => T | null | undefined);
    /** 标题 */
    label?: string;
    /** 值的可选项 */
    options?: SelectOptions[];
    /** 属性值禁止编辑，如 '{{type}} = dict' */
    disabled?: string | boolean;
    /** 显示条件表达式，如 '{{type}} = dict' */
    visible?: string | boolean;
    /** 指定属性编辑类 */
    clazz?: string | object;
    /** 指定数组元素编辑类 */
    itemClazz?: string;
    /** 指定对象值的编辑类 */
    valueClazz?: string;
    /** 是否支持表达式 */
    isExpression?: boolean;
    /** 是否显示到对象标题 */
    title?: boolean;
  }
}
