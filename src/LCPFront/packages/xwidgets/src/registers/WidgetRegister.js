import { getCurrentInstance, ref, toRef, defineExpose } from "vue";
import { useRoute, useRouter } from "vue-router";
import { Hooks, Utils, Common } from "@lcp/xrenderer";
import { ComponentCreator } from "@/registers/ComponentCreator.js";

const {
  WidgetCenter,
  XBroadCast,
  ScopedData,
  WidgetNameSpace,
  XEvent,
  I18n,
  WidgetVisible,
  WidgetDisabled,
  WidgetMethods,
  WidgetDialog,
  WidgetForm,
  WidgetExpressionProp,
  SignalR,
  WidgetRenderMode,
} = Hooks;
const { cloneUnwrap, mergeScopedData, Expression, request: _request } = Utils;
const { jsonToCssInsertDom, getStyleDom } = Common;

export class WidgetRegister {
  //registActionMethods
  static registActionMethods(instance, provides, refNamespace) {
    //注入父级_parentDialog
    const _parentDialog = WidgetDialog.useDialog();
    const closeParentDialog = () => {
      return _parentDialog?.exposed?.close?.();
    };

    //注入父级_parentForm
    //重置父级Form的信息
    const _parentForm = WidgetForm.useForm();
    const resetParentForm = () => {
      return _parentForm?.exposed?.reset?.();
    };

    //清除父级Form的验证信息
    const clearParentFormValidate = () => {
      return _parentForm?.exposed?.clearValidate?.();
    };

    //提交父组件表单
    const submitParentForm = () => {
      return _parentForm?.exposed?.submit?.();
    };

    //打开对话框
    const openDialog = (_dialog, evt) => {
      //向弹出框数据域注入事件上下文参数
      const _dialogScopedData = ComponentCreator.getScopedData(provides);
      _dialogScopedData.value = mergeScopedData(_dialogScopedData.value, {
        evt: evt,
      });
      console.log(_dialogScopedData.value, "弹出框的数据域");
      //重构代码
      const { newInstance, destroy } = ComponentCreator.createDialog(
        {
          //opened: true,
          ..._dialog,
        },
        instance,
        provides
      );
      return { newInstance, destroy };
    };

    //执行特定小部件的方法
    const executeWidgetMethod = (
      id,
      method,
      params,
      _namespace = undefined //可选默认为当前
    ) => {
      const target = WidgetNameSpace.getNamespaceComponentId(
        id,
        _namespace ?? refNamespace.value
      );
      return WidgetCenter.execute(target, method, params);
    };

    //返回这些action
    return {
      openDialog,
      closeParentDialog,
      resetParentForm,
      clearParentFormValidate,
      submitParentForm,
      executeWidgetMethod,
    };
  }

  /**
   *注册表达式对象
   * @returns registExpr
   */
  static registExpr(scopedData) {
    return {
      //底层方法
      evaluate: (...p) => Expression.evaluate(...p),
      render: (...p) => Expression.render(...p),
      dataMapping: (...p) => Expression.dataMapping(...p),
      //封装数据域方法
      evaluateScopedData: (expr) => Expression.evaluate(expr, scopedData.value),
      renderScopedData: (tpl) => Expression.render(tpl, scopedData.value),
      dataMappingScopedData: (tplData) =>
        Expression.dataMapping(tplData, scopedData.value),
      //可观察属性
      useExpressionProp: (...p) => WidgetExpressionProp.useExpressionProp(...p),
      useExpressionPropScopedData: (refProp, _cloneDeep = false) => {
        return WidgetExpressionProp.useExpressionProp(
          refProp,
          scopedData,
          _cloneDeep
        );
      },
    };
  }
  static registCommon(definition, props) {
    //拖拽相关设定
    const dndKey = toRef(props, "dndKey");
    const styleKey = toRef(props, "styleKey");
    const refClassName = toRef(props, "className");
    const dndProp = (_dndProp) => {
      return `{"dndKey":"${dndKey.value}","dndProp":"${_dndProp}"}`;
    };

    //增加翻译方法
    const { t } = I18n.useTranslate();

    //统一数据域处理
    let scopedData = null;
    //是否创建自身数据域
    if (definition.scopedMode === "create") {
      //数据域链提供者
      const propData = ScopedData.getPropData(props);
      //是否禁用数据域链配置,默认不禁用
      const canAccessSuperData = ScopedData.getCanAccessSuperData(props);
      //特殊容器
      const { ownScope: _scopedData } = ScopedData.createOwnScope(
        propData,
        canAccessSuperData
      );
      scopedData = _scopedData;
    } else if (definition.scopedMode === "dialog") {
      //数据域链提供者
      const propData = ScopedData.getPropData(props);
      //dialog不会禁用数据域链
      const canAccessSuperData = ref(true);
      //是否合并父级数据域的数据到propData映射后的dataMap
      //和amis的设定相同并修复其BUG
      const mergeSuper2DataMap = false;
      //特殊容器
      const { ownScope: _scopedData } = ScopedData.createOwnScope(
        propData,
        canAccessSuperData,
        mergeSuper2DataMap
      );
      scopedData = _scopedData;
    } else if (definition.scopedMode === "chart") {
      //图表数据域
      //增加trackExpression支持
      //只跟踪需要跟踪的数据域,可以进一步减少合并的对象大小,即对父级数据域的数据做过滤,从而增加性能
      //尚未实现 createOwnScopeWithTrackExpression
      //issue:https://aisuda.bce.baidu.com/amis/zh-CN/components/chart#%E5%9F%BA%E6%9C%AC%E7%94%A8%E6%B3%95
      //暂时等同于create的实现
      const propData = ScopedData.getPropData(props);
      //是否禁用数据域链配置,默认不禁用
      const canAccessSuperData = ScopedData.getCanAccessSuperData(props);
      //特殊容器
      const { ownScope: _scopedData } = ScopedData.createOwnScope(
        propData,
        canAccessSuperData
      );
      scopedData = _scopedData;
    } else {
      //获取数据域链
      const _scopedData = ScopedData.useScopedData();
      scopedData = _scopedData;
    }

    //当前程序的路由对象
    const router = useRouter();
    //当前页面的路由
    const route = useRoute();

    //@refId 注册组件
    const instance = getCurrentInstance();
    const refId = WidgetNameSpace.useId(props);
    WidgetCenter.useRegist(refId, instance);

    //注册是否可用
    const refDisabled = WidgetDisabled._useDisabled(props, scopedData);
    //注册是否可见
    const refVisible = WidgetVisible._useVisible(props, scopedData);

    //注册广播接收器
    XBroadCast.registBroadCastReceiver(instance, props, scopedData);

    //注册signalr信道对象
    const signalRChannel = SignalR.useSignalR();

    //当前所在的名字空间
    const refNamespace = WidgetNameSpace.useNamespace();

    //RenderMode
    const renderMode = WidgetRenderMode.useMode(); // run | design

    //得到所有事件
    const eventsDefinition = definition?.eventsDefinition ?? {};
    const supports = eventsDefinition?.supports ?? [];
    //事件
    const events = {};
    //将所有的事件解析为对应的触发方法
    for (const supportEvent of supports) {
      //点击事件执行器
      const eventHandler = XEvent.useEventHandler(props, supportEvent.name, {
        refSelfNamespace: refNamespace,
        scopedData,
        instance: instance,
        router: router,
        renderMode, //渲染器运行模式 设计模式情况下应该禁用事件
      });
      events[supportEvent.name] = eventHandler;
    }

    //注册通用方法-每个组件都应该有的方法

    //外部方法-可被配置(在Definition.js中有定义)
    const outMethods = {};
    outMethods["setValue"] = function ({ data, dataMergeMode }) {
      WidgetMethods.useSetValue(data, dataMergeMode, scopedData);
    };
    outMethods["getValue"] = function () {
      return cloneUnwrap(scopedData);
    };

    //内部方法-不可配置(在Definition.js中无定义)
    //这些methods是在action调用的时候会用到
    //provides
    const provides = ComponentCreator.getProvides();
    const actionMethods = WidgetRegister.registActionMethods(
      instance,
      provides,
      refNamespace
    );

    //表达式解析对象
    const Expr = WidgetRegister.registExpr(scopedData);
    const innerMethods = { ...actionMethods };

    //方法
    const methods = { ...outMethods, ...innerMethods };

    //包装后的request
    const request = (...p) => {
      //这里可以对 index  _request原生方法做拦截
      //因为返回值的问题暂时没想好如何处理,所以此处暂未完全实现
      //设计器暂时不支持自定义组件,所以自定义组件如何处理暂未考虑
      //这里设计器很有可能会入侵到自定义组件的请求代码中但对逻辑更改不大(特别注意)
      console.log(_request, "_request");
    };

    // 导入自定义样式和自定义表达式
    getStyleDom(props,scopedData.value)

    //返回需要的参数
    return {
      //拖拽相关属性
      dndKey,
      styleKey,
      dndProp,
      //其他属性
      renderMode, //渲染模式 run | design
      t,
      scopedData,
      Expr, //表达式解析对象
      router,
      route,
      refId,
      instance,
      refDisabled,
      refVisible,
      refNamespace,
      refClassName,
      signalRChannel, //signalR信道对象
      events,
      methods,
    };
  }
}
