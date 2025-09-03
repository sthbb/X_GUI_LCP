import _ from "lodash-es";
import {
  evaluate,
  registerFunction,
  registerFilter,
} from "../libs/formula-interpreter/index.ts";
import { dataMapping as _dataMapping } from "../libs/formula-core/dataMapping.ts";
import { formulaExec as _formulaExec } from "../libs/formula-core/formula.ts";

//合并两个数据
registerFunction("MERGE", (baseData, supplyData) => {
  return { ...baseData, ...supplyData };
});


export class Expression {
  //映射
  static dataMapping(tplObject, sourceObject) {
    //模板是个字符串的情况需要单独处理
    if (tplObject && typeof tplObject === "string") {
      return Expression.evaluate(tplObject, sourceObject);
    }
    return _dataMapping(tplObject, sourceObject);
  }

  //求值
  static evaluate(expression, sourceData) {
    if (typeof expression === "string") {
      return _formulaExec(expression, sourceData);
    } else {
      return expression;
    }
  }

  //模板渲染
  static render(tpl, sourceData) {
    if (typeof tpl === "string") {
      return _formulaExec(tpl, sourceData, "tpl");
    } else {
      return tpl ?? "";
    }
  }

  /**
   * @test
   */
  static test_dataMapping(tplObject, sourceObject) {
    return Expression.dataMapping(tplObject, sourceObject);
  }
  /**
   * @test
   */
  static test_evaluate(expression, sourceData) {
    return Expression.evaluate(expression, sourceData);
  }
  /**
   * @test
   */
  static test_render(tpl, sourceData) {
    return Expression.render(tpl, sourceData);
  }
}
