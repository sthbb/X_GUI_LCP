import { baseButtonDefinition } from "@/registers/definitions";
export const Definition = {
  name: "CAction",
  label: "行为按钮", //程序的显示名称
  description: "Action 行为按钮",
  containerMode: "none", //是否是容器组件 none | container | form | app
  scopedMode: "use", //是否创建自身数据域 use | create
  //属性的定义
  propsDefinition: {
    ...baseButtonDefinition.propsDefinition,
    /**
     * action配置
     */
    actionType: {},
    /**
     * 组件Id
     */
    componentId: {},
    /**
     * 执行条件表达式
     */
    expression: {},
    /**
     * 方法名
     */
    methodName: {},
    /**
     * 目标组件reload用,可多个,支持字符串拼接
     */
    target: {},
    args: {},
    data: {},
    /**
     * 当配置了 data 的时候，可以控制数据追加方式
     * @values 'merge'|'override'
     */
    dataMergeMode: {},
    /**
     * 请求响应结果缓存在${evt.data.responseResult}或${evt.data.{outputVar}}
     */
    outputVar: {},
    /**
     * dialog专用
     */
    dialog: {},
    /**
     * action执行结束后的配置
     */
    feedback: {},
    /**
     * 返回消息提示框
     */
    message: {},
    reload: {},
    close: {},
    api: {},
    /**
     * 执行表达式
     */
    expression: {},
    /**
     * 不执行表达式
     */
    stopExpression: {},
    /**
     * 该表达式后的动作都不执行
     */
    stopAfterExpression: {},
  },
  //方法的定义
  methodsDefinition: {
    //支持的方法列表
    supports: [...baseButtonDefinition.methodsDefinition.supports],
  },
  //事件的定义
  eventsDefinition: {
    //支持的事件列表
    supports: [
      ...baseButtonDefinition.eventsDefinition.supports,
      {
        name: "doClick",
      },
    ],
  },
};
