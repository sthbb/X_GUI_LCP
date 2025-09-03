import { toRaw, isReactive } from "vue";
import { WidgetCenter } from "../../WidgetCenter.js";
import { TypeChecker } from "../../../utils/index.js";

export default {
  options: null,
  setOutputVar(result, schema, evt) {
    const { outputVar } = schema;
    if (TypeChecker.isPromise(result)) {
      return result.then((_d) => {
        if (outputVar) {
          evt.data[outputVar] = _d;
        }
        return _d;
      });
    } else {
      if (outputVar) {
        evt.data[outputVar] = result;
      }
      return result;
    }
  },
  handle(evt) {
    const {
      instance = {}, //组件实例
      schema = {},
    } = this.options;
    const { componentId } = schema;
    if (componentId) {
      const result = WidgetCenter.execute(componentId, "submit");
      return this.setOutputVar(result, schema, evt);
    } else {
      const rawInstance = isReactive(instance) ? toRaw(instance) : instance;
      const result = rawInstance.exposed.submitParentForm();
      return this.setOutputVar(result, schema, evt);
    }
  },
};
