import { inject } from "vue";
const DEFAULT_SWAGGER_API = "/api/PageDesign/apiInfos";
const SWAGGER_API_KEY = "SWAGGER_API_KEY";

export class WidgetSwaggerApi {
  static DEFAULT_SWAGGER_API = DEFAULT_SWAGGER_API;
  static provideSwaggerApi(_app, swaggerApi) {
    _app.provide(SWAGGER_API_KEY, swaggerApi);
  }

  static useSwaggerApi() {
    const swaggerApi = inject(
      SWAGGER_API_KEY,
      () => {
        return DEFAULT_SWAGGER_API;
      },
      true
    ); //获得注入的api
    return swaggerApi ?? DEFAULT_SWAGGER_API;
  }
}
