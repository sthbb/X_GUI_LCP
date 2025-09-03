import { computed } from "vue";
import { Expression } from "../utils/index.js";

/**
 * @class ValidateRules
 */
export class ValidateRules {
  static useRules(refRules, scopedData, t) {
    return computed(() => {
      return (
        (refRules?.value ?? [])
          .filter(
            (r) =>
              !Expression.evaluate(r.disabled ?? "${false}", scopedData.value)
          )
          //增加翻译
          .map((r) => {
            return {
              ...r,
              ...(r.pattern && { pattern: new RegExp(r.pattern) }),
              message:
                r.isExprMessage ?? false
                  ? Expression.render(r.message, scopedData.value)
                  : t(r.message),
            };
          })
      );
    });
  }
}
