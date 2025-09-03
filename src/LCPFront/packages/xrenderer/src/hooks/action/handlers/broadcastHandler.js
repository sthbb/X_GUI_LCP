import { XBroadCast } from "../../eventbus/XBroadCast.js";
export default {
  options: null,
  handle(evt) {
    const { schema = {} } = this.options;
    const { eventName, srcData } = schema;
    console.log(schema, "测试broadcast-actionType");
    if (!eventName) {
      //未定义eventName时
      return;
    }
    XBroadCast.sendBroadCast({
      eventName,
      srcData,
    });
  },
};
