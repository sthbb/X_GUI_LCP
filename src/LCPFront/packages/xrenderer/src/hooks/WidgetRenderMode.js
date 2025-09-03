import { inject, provide } from "vue";

const _RENDER_MODE_KEY = "RENDER_MODE_KEY";
export class WidgetRenderMode {
  static get mode() {
    return {
      design: "design",
      run: "run",
    };
  }

  static provideMode(refMode) {
    provide(_RENDER_MODE_KEY, refMode); // run | design
  }

  static useMode() {
    return inject(_RENDER_MODE_KEY, () => undefined, true);
  }
}
