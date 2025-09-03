import _ from "lodash-es";
import { isReactive, toRaw } from "vue";
import { Expression } from "@/utils/index.js";
import { WidgetCenter } from "@/hooks/WidgetCenter.js";
import { WidgetNameSpace } from "@/hooks/WidgetNameSpace.js";

/**
 * @class 方法执行器
 */
export class MethodExecutor {
  static exec(
    instance,
    componentId,
    selfNamespace,
    methodName,
    args,
    data,
    dataMergeMode,
    outputVar
  ) {
    //若schema中未曾设置componentId属性
    if (
      componentId === null ||
      componentId === undefined ||
      componentId.trim() === ""
    ) {
      //若未曾设置componentId属性则执行自身组件的相关方法
      const rawInstance = isReactive(instance) ? toRaw(instance) : instance;
      const result = rawInstance.exposed?.[methodName]?.({
        args,
        data,
        dataMergeMode,
        outputVar,
      });
      return result;
    } else {
      //执行对应组件实例的相关方法
      const namespaceTarget = WidgetNameSpace.getNamespaceComponentId(
        componentId,
        selfNamespace
      );
      const result = WidgetCenter.execute(namespaceTarget, methodName, {
        args,
        data,
        dataMergeMode,
        outputVar,
      });
      return result;
    }
  }
  //dataMapping
  static dataMapping(data, scopedData, evt) {
    //源数据
    const _scopedData = _.cloneDeep(scopedData.value ?? {});
    const sourceData = {
      ..._scopedData,
      __rendererData: _scopedData,
      evt: evt, //?event 关键字?
    };
    //模板data
    const templateData = _.cloneDeep(data);
    //结果data
    const destData = Expression.dataMapping(templateData, sourceData);

    return destData;
  }
  //evaluate
  static evaluate(expr, scopedData, evt) {
    //源数据
    const _scopedData = _.cloneDeep(scopedData.value ?? {});
    const sourceData = {
      ..._scopedData,
      __rendererData: _scopedData,
      evt: evt, //?event 关键字?
    };
    //求值expr
    const _expr = _.cloneDeep(expr);
    //结果值
    const destValue = Expression.evaluate(_expr, sourceData);

    return destValue;
  }
  //render
  static render(templateStr, scopedData, evt) {
    //源数据
    const _scopedData = _.cloneDeep(scopedData.value ?? {});
    const sourceData = {
      ..._scopedData,
      __rendererData: _scopedData,
      evt: evt, //?event 关键字?
    };
    //代入templateStr
    const _templateStr = _.cloneDeep(templateStr);
    //结果值
    const destStr = Expression.render(_templateStr, sourceData);

    return destStr;
  }
}
