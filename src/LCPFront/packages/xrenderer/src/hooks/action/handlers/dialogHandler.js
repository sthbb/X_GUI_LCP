import { toRaw, isReactive } from "vue";
export default {
  options: null,
  handle(evt) {
    const {
      instance = {}, //组件实例
      schema = {},
    } = this.options;
    //显示对话框
    if (schema?.dialog) {
      const rawInstance = isReactive(instance) ? toRaw(instance) : instance;
      //打开窗口
      return rawInstance.exposed.openDialog(schema.dialog, evt);
    }
  },
};
