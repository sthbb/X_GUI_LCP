import { toRef, computed } from "vue";
import { Expression } from "../utils/index.js";

export class WidgetVisible {
  static useVisible(props, scopedData) {
    const visible = toRef(props, "visible", true);
    const visibleOn = toRef(props, "visibleOn", "${true}");

    return computed(() => {
      return (
        visible.value &&
        Expression.evaluate(visibleOn.value, scopedData.value)
      );
    });
  }

  //_useVisible
  static _useVisible(props, scopedData) {
    const visible = toRef(props, "visible", false);
    //判断
    return computed(() => {
      if (typeof visible.value === "boolean") {
        return visible.value;
      } else {
        return Expression.evaluate(visible.value, scopedData.value);
      }
    });
  }
}
