import { createApp, inject } from "vue";
//内核注册器
import { XRegister, Utils } from "@lcp/xrenderer";
import CDialog from "@/widgets/base/dialog";
import PLUGINS from "@/index.js";

const { Identity } = Utils;
/**
 * Vue Component Creator
 */
export class ComponentCreator {
  static getProvides() {
    const _data = inject("data", () => undefined, true);
    const _DIALOG_UI = inject("DIALOG_UI", () => undefined, true);
    const _FORM_UI = inject("FORM_UI", () => undefined, true);
    const _NAME_SPACE_KEY = inject("NAME_SPACE_KEY", () => undefined, true);
    const _RENDER_MODE_KEY = inject("RENDER_MODE_KEY", () => undefined, true);

    const _I18N_API_KEY = inject("I18N_API_KEY", () => undefined, true);
    const _SWAGGER_API_KEY = inject("SWAGGER_API_KEY", () => undefined, true);

    const provides = {};
    provides["data"] = _data;
    provides["DIALOG_UI"] = _DIALOG_UI;
    provides["FORM_UI"] = _FORM_UI;
    provides["NAME_SPACE_KEY"] = _NAME_SPACE_KEY;
    provides["RENDER_MODE_KEY"] = _RENDER_MODE_KEY;

    provides["I18N_API_KEY"] = _I18N_API_KEY;
    provides["SWAGGER_API_KEY"] = _SWAGGER_API_KEY;

    return provides;
  }

  //获取注入的数据域
  static getScopedData(provides) {
    return provides["data"];
  }

  //创建组件
  static createComponent(component, props, instance, provides) {
    let newInstance = createApp(component, { ...props });
    //分配上下文
    Object.assign(newInstance._context, instance.appContext);
    //.use(PLUGINS);
    // //注册各种自定义的插件
    // XRegister.registPages(newInstance, XRegister.getPages());
    // XRegister.registWidgets(newInstance, XRegister.getWidgets());

    for (const key in provides) {
      if (Object.hasOwnProperty.call(provides, key)) {
        const p = provides[key];
        //newInstance = newInstance.provide(key, p);
        delete newInstance?._context?.provides?.[key];
        newInstance.provide(key, p);
      }
    }

    console.log(instance, "instance");
    console.log(newInstance, "newInstance");

    // //拷贝上下文
    // newInstance._context = instance.appContext;

    const mountNode = window.document.createElement("div");
    //导出的内部对象
    const exposed = newInstance.mount(mountNode);

    console.log(newInstance._component, "newInstance._component");
    window.document.body.appendChild(mountNode);

    //返回component
    //newInstance._component;
    //销毁实例
    const destroy = () => {
      newInstance.unmount();
      mountNode.remove();
    };
    return { newInstance, exposed, destroy };
  }

  //创建对话框
  static createDialog(props, instance, provides) {
    const { newInstance, exposed, destroy } = ComponentCreator.createComponent(
      CDialog,
      {
        id: Identity.newId(),
        zIndex: 1000,
        ...props, //若存在id属性则覆盖前面的id dialog:{id:xxx,title:xxx,body:xxx}
        onOpened: (_evt) => {
          //console.log(_evt, "onOpened..............");
          //打开对话框
        },
        onClosed: (_evt) => {
          //console.log(_evt, "onClosed..............");
          //卸载对话框
          destroy();
        },
      },
      instance,
      provides
    );
    //调用打开方法
    exposed.open(undefined);
    return { newInstance, exposed, destroy };
  }
}
