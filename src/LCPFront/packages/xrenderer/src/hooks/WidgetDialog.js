import { provide, inject } from "vue";

const DIALOG_UI_KEY = "DIALOG_UI";
export class WidgetDialog {
  static provideDialog(dialogExposed) {
    provide(DIALOG_UI_KEY, dialogExposed);
  }
  static useDialog() {
    return inject(DIALOG_UI_KEY, () => {
      //避免没有form时报错
      return {};
    },true);
  }
}
