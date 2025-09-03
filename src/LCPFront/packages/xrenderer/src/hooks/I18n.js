import { watch, nextTick, ref, inject } from "vue";
import { createI18n, useI18n } from "vue-i18n";
import { useStorage, createSharedComposable } from "@vueuse/core";
import { request } from "@/utils/index.js";
import {
  registerFunction,
  registerFilter,
} from "../libs/formula-interpreter/index.ts";

//引入vxe的多国语言
import vxe_zh_CN from "vxe-table/lib/locale/lang/zh-CN";
import vxe_en_US from "vxe-table/lib/locale/lang/en-US";

//element plus 的本地化
import ele_zh_CN from "element-plus/dist/locale/zh-cn.mjs";
import ele_zh_TW from "element-plus/dist/locale/zh-tw.mjs";
import ele_en_US from "element-plus/dist/locale/en.mjs";
import ele_ko_KR from "element-plus/dist/locale/ko.mjs";

//I18N_API_KEY
const I18N_API_KEY = "I18N_API_KEY";

/**@class  融合各类插件 I18n 多国语言的hooks */
export class I18n {
  static CURRENT_LANG = "CURRENT_LANG";

  static I18N_LIST = [
    {
      label: "简体中文",
      value: "zh_CN",
    },
    // {
    //   label: "繁體中文",
    //   value: "zh_TW",
    // },
    {
      label: "English",
      value: "en_US",
    },
    // {
    //   label: "한국인",
    //   value: "ko_KR",
    // },
  ];

  //默认的语言
  static DEFAULT_LANG = "zh_CN";

  //获得当前使用的语言
  static useInnerCurrentLang() {
    const current = useStorage(I18n.CURRENT_LANG, I18n.DEFAULT_LANG);
    return current;
  }
  //增加当前语言(相关组件)的切换性能
  static useCurrentLang = createSharedComposable(I18n.useInnerCurrentLang);

  //获得翻译方法
  static useInnerTranslate() {
    const _i18n = useI18n();
    return {
      ..._i18n,
      t: (p) => _i18n.t(p ?? ""),
    };
  }
  //增加翻译组件的切换性能
  static useTranslate = createSharedComposable(I18n.useInnerTranslate);

  //提供多国语言的翻译脚本
  static createI18nProvide(messages) {
    const i18n = createI18n({
      legacy: false,
      allowComposition: true,
      fallbackLocale: I18n.DEFAULT_LANG,
      locale: I18n.DEFAULT_LANG,
      messages: messages, //从window当中获取语言
    });

    //注册翻译方法到表达式
    //翻译方法
    const translate = (key) => {
      return i18n.global.t(key);
    };
    //让表达式支持翻译方法
    registerFunction("T", translate);
    registerFunction("t", translate);
    registerFilter("T", translate);
    registerFilter("t", translate);

    // //同步切换i18n插件的语言
    // const lang = I18n.useCurrentLang();
    // watch(
    //   lang,
    //   async (newVal, oldVal) => {
    //     if (newVal) {
    //       //i18n.global.locale.value = newVal;
    //       await I18n.loadLocaleMessages(i18n, newVal);
    //       I18n.setI18nLanguage(i18n, newVal);
    //     }
    //   },
    //   {
    //     immediate: true,
    //   }
    // );

    return i18n;
  }
  //Element Plus的多国语言提供者
  static createElementPlusI18nProvide() {
    const map = {
      zh_CN: ele_zh_CN,
      // zh_TW: ele_zh_TW,
      en_US: ele_en_US,
      // ko_KR: ele_ko_KR,
    };

    //本地化对象
    const locale = ref(map[I18n.DEFAULT_LANG]);

    //同步切换i18n插件的语言
    const lang = I18n.useCurrentLang();
    watch(
      lang,
      (newVal, oldVal) => {
        if (newVal) {
          locale.value = map[newVal];
        }
      },
      {
        immediate: true,
      }
    );

    return locale;
  }

  // //创建翻译用的Messages
  // static createMessages() {
  //   const { zh_CN = {}, en_US = {}, ...rest } = {};
  //   return {
  //     zh_CN: {
  //       ...zh_CN,
  //       ...vxe_zh_CN,
  //     },
  //     en_US: {
  //       ...en_US,
  //       ...vxe_en_US,
  //     },
  //     ...rest,
  //   };
  // }

  static DEFAULT_I18N_API = "/api/Auth/GetI18n";

  static setupI18n(userOptions = {}) {
    //默认选项
    const defaultOptions = {
      locale: I18n.DEFAULT_LANG,
      i18nApi: I18n.DEFAULT_I18N_API,
    };
    //合并后的选项
    const options = Object.assign(defaultOptions, userOptions);

    const i18n = I18n.createI18nProvide({});
    // I18n.loadLocaleMessages(i18n, options.locale);
    // I18n.setI18nLanguage(i18n, options.locale);

    //同步切换i18n插件的语言
    const lang = I18n.useCurrentLang();
    watch(
      lang,
      async (newVal, oldVal) => {
        if (newVal) {
          //i18n.global.locale.value = newVal;
          await I18n.loadLocaleMessages(i18n, newVal, options.i18nApi);
          I18n.setI18nLanguage(i18n, newVal);
        }
      },
      {
        immediate: true,
      }
    );

    return i18n;
  }

  static setI18nLanguage(i18n, locale) {
    if (i18n.mode === "legacy") {
      i18n.global.locale = locale;
    } else {
      i18n.global.locale.value = locale;
    }
    /**
     * NOTE:
     * If you need to specify the language setting for headers, such as the `fetch` API, set it here.
     * The following is an example for axios.
     *
     * axios.defaults.headers.common['Accept-Language'] = locale
     */
    document.querySelector("html").setAttribute("lang", locale);
  }

  static async loadLocaleMessages(i18n, locale, i18nApi) {
    // load locale messages with dynamic import
    const message = await request({
      url: i18nApi,
      reqData: {
        lang: locale,
      },
    });
    //add vxe 18n to this
    // const messages = await import(
    //   /* webpackChunkName: "locale-[request]" */ `./locales/${locale}.json`
    // );

    // set locale and locale message
    i18n.global.setLocaleMessage(locale, message);

    return nextTick();
  }

  //i18nApi
  static provideI18nApi(_app, i18nApi) {
    _app.provide(I18N_API_KEY, i18nApi);
  }

  static useI18nApi() {
    const i18nApi = inject(
      I18N_API_KEY,
      () => {
        return I18n.DEFAULT_I18N_API;
      },
      true
    ); //获得注入的api
    return i18nApi ?? I18n.DEFAULT_I18N_API;
  }
}
