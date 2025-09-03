import { toRef, computed } from "vue";
import { Expression, cloneDeep } from "../utils/index.js";

/**
 * @class WidgetExpressionProp
 */
export class WidgetExpressionProp {
  //useExpressionProp
  static useExpressionProp(refProp, scopedData, _cloneDeep = false) {
    //判断
    return computed(() => {
      if (_cloneDeep) {
        return cloneDeep(
          Expression.evaluate(refProp.value, scopedData.value)
        );
      } else {
        return Expression.evaluate(refProp.value, scopedData.value);
      }
    });
  }
}
