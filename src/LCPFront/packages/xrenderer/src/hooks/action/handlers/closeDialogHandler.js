import { WidgetCenter } from "../../WidgetCenter.js";
import { toRaw, isReactive } from "vue";

export default {
  options: null,
  handle(evt) {
    const {
      instance = {}, //组件实例
      schema = {},
    } = this.options;
    const { componentId } = schema;
    if (componentId) {
      return WidgetCenter.execute(componentId, "closeDialog");
    } else {
      const rawInstance = isReactive(instance) ? toRaw(instance) : instance;
      return rawInstance.exposed.closeParentDialog();
    }
  },
};
