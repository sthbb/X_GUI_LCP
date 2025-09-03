import { toRef, onMounted, watch, computed } from "vue";
import { WidgetRegister } from "@/registers";
import { isEqual, isEmpty, isNumber } from "lodash-es";
import { Hooks } from "@lcp/xrenderer";

const { ValidateRules, WidgetExpressionProp } = Hooks;

export class FormItemRegister {
  static registFormItem(definition, props) {
    //注册组件
    const { dndKey, dndProp, t, scopedData, ...rest } =
      WidgetRegister.registCommon(definition, props);

    //form自身的属性
    //name,label,readonly,rules
    const refName = toRef(props, "name");
    const _refLabel = toRef(props, "label");

    const refLabel = computed(() =>
      _refLabel.value?.startsWith("${")
        ? rest.Expr.evaluateScopedData(_refLabel.value)
        : _refLabel.value
    );
    const refLabelWidth = toRef(props, "labelWidth");
    const refWidth = toRef(props, "width");
    const refReadonly = toRef(props, "readonly");
    const refDisabled = toRef(props, "disabled");
    const refIsFormItem = toRef(props, "isFormItem");
    //验证规则
    const _refRules = toRef(props, "rules");
    const refRules = ValidateRules.useRules(_refRules, scopedData, t);
    const refDefaultValueExpr = toRef(props, "defaultValue");

    if (
      !isEmpty(refDefaultValueExpr.value) ||
      isNumber(refDefaultValueExpr.value)
    ) {
      //若存在默认值的定义则对默认值进行解析
      // if (!!refDefaultValueExpr.value) {
      //默认值表达式

      //默认值表达式求值
      const refDefaultValue = WidgetExpressionProp.useExpressionProp(
        refDefaultValueExpr,
        scopedData,
        true //是否深拷贝、可避免递归循环问题
      );
      //加载事件显示默认值
      onMounted(() => {
        if (
          !isNumber(scopedData.value[props.name]) ||
          isEmpty(scopedData.value[props.name])
        ) {
          scopedData.value[props.name] = refDefaultValue.value;
        }
      });

      watch(
        refDefaultValue,
        (newVal, oldVal) => {
          scopedData.value[props.name] = newVal;
        },
        {
          immediate: false,
          deep: true,
        }
      );
    }

    return {
      dndKey,
      dndProp,
      t,
      scopedData,
      ...rest,
      refName,
      refLabel,
      refRules,
      refReadonly,
      refLabelWidth,
      refWidth,
      refDisabled,
      refIsFormItem,
    };
  }
}
