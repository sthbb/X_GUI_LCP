/**
 * 通用的属性注册器
 * 自定义组件即对某些不同类型的属性做解析并显示在页面上的过程
 */
export class PropsRegister {
  /**
   * 注册一般的主要属性
   * 返回一系列在界面可以使用的响应式数据或者方法等,这是一个hooks路由分发方法
   * 尚未实现-此方法可以最后加工实现,其作用就是让自定义组件变得简单,重用自定义组件之中需要对组件通用属性进行通用分析的方法
   * 此方法可最后实现-现有组件代码重构-锦上添花的快捷组件开发方式
   */
  static registCommon(props, parentScopedData, ownCreatedScopedData) {
    //for props 遍历所有属性元数据,根据自定义的属性类型做功能的分发并返回

    //need auto regist 是否需要使用该函数对组件进行自动分析功能

    return {};
  }
}
