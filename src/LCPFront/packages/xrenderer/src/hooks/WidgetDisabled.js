import { toRef, computed } from "vue";
import { Expression } from "../utils/index.js";

export class WidgetDisabled {
  static useDisabled(props, scopedData) {
    const disabled = toRef(props, "disabled", false);
    const disabledOn = toRef(props, "disabledOn", "${false}");

    //一真则真这里的逻辑
    return computed(() => {
      return (
        disabled.value ||
        Expression.evaluate(disabledOn.value, scopedData.value)
      );
    });
  }

  //_useDisabled
  static _useDisabled(props, scopedData) {
    const disabled = toRef(props, "disabled", false);
    //判断
    return computed(() => {
      if (typeof disabled.value === "boolean") {
        return disabled.value;
      } else {
        return Expression.evaluate(disabled.value, scopedData.value);
      }
    });
  }
}
