import { toRef, onMounted, watch, computed } from "vue";
import { WidgetRegister } from "@/registers";
import { Hooks } from "@lcp/xrenderer";

const { ValidateRules, WidgetExpressionProp, WidgetDisabled } = Hooks;

export class ButtonRegister {
  static registButton(definition, props) {
    //注册组件
    const { scopedData, ...rest } = WidgetRegister.registCommon(
      definition,
      props
    );
    const _refType = toRef(props, "type");

    const refType = computed(() =>
      _refType.value?.startsWith("${")
        ? rest.Expr.evaluateScopedData(_refType.value)
        : _refType.value
    );
    const refText = toRef(props, "text");
    const _refContent = toRef(props, "content");

    const refContent = computed(() =>
      _refContent.value?.startsWith("${")
        ? rest.Expr.evaluateScopedData(_refContent.value)
        : _refContent.value
    );
    const refConfirm = toRef(props, "confirm");
    const refPlain = toRef(props, "plain");
    const refRound = toRef(props, "round");
    const refCircle = toRef(props, "circle");
    const refLink = toRef(props, "link");
    const refTitle = toRef(props, "title");
    const refPlacement = toRef(props, "placement");
    const refTrigger = toRef(props, "trigger");
    const refEffect = toRef(props, "effect");
    const refIcon = toRef(props, "icon");
    const refDisabled = WidgetDisabled._useDisabled(props, scopedData);

    return {
      scopedData,
      refConfirm,
      refText,
      refType,
      refContent,
      refPlain,
      refRound,
      refCircle,
      refLink,
      refTitle,
      refPlacement,
      refTrigger,
      refEffect,
      refDisabled,
      refIcon,
      ...rest,
    };
  }
}
