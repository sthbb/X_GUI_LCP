//事件属性编辑panel
import XAjaxActionPanel from "./XAjaxActionPanel.vue";
import XBroadcastActionPanel from "./XBroadcastActionPanel.vue";
import XCloseDialogActionPanel from "./XCloseDialogActionPanel.vue";
import XComponentActionPanel from "./XComponentActionPanel.vue";
import XDialogActionPanel from "./XDialogActionPanel.vue";
import XlinkActionPanel from "./XlinkActionPanel.vue";
import XResetActionPanel from "./XResetActionPanel.vue";
import XScriptActionPanel from "./XScriptActionPanel.vue";
import XSubmitActionPanel from "./XSubmitActionPanel.vue";
import XToastActionPanel from "./XToastActionPanel.vue";

export default {
  ajax: XAjaxActionPanel,
  broadcast: XBroadcastActionPanel,
  closeDialog: XCloseDialogActionPanel,
  component: XComponentActionPanel,
  dialog: XDialogActionPanel,
  link: XlinkActionPanel,
  reset: XResetActionPanel,
  script: XScriptActionPanel,
  submit: XSubmitActionPanel,
  toast: XToastActionPanel,
};
