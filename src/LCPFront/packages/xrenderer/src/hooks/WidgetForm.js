import { provide, inject, watch } from "vue";
import { WidgetCenter } from "./WidgetCenter.js";
import { WidgetNameSpace } from "./WidgetNameSpace.js";
import {
  Expression,
  overrideScopedData,
  mergeScopedData,
} from "../utils/index.js";
import { Api } from "./api/Api.js";
import _ from "lodash-es";

const FROM_UI_KEY = "FORM_UI";
export class WidgetForm {
  static provideForm(formExposed) {
    provide(FROM_UI_KEY, formExposed);
  }
  static useForm() {
    return inject(FROM_UI_KEY, () => {
      //避免没有form时报错
      return {};
    },true);
  }

  static useInitApi(refInitApi, form) {
    //配置数据源
    const {
      data: initData,
      loading: initLoading,
      p,
      methods: { forceRefresh: initForceRefresh },
    } = Api.useApi(refInitApi, form, {
      defaultDefaultValue: {},
    });
    watch(
      initData,
      (newVal) => {
        form.value = mergeScopedData(form.value, newVal);
      },
      {
        deep: true,
      }
    );
    return {
      data: initData,
      loading: initLoading,
      p,
      methods: { forceRefresh: initForceRefresh },
    };
  }

  static useSubmitApi(refSubmitApi, form) {
    //配置数据源
    const {
      data: submitData,
      loading: submitLoading,
      p,
      methods: { forceRefresh: submitForceRefresh },
    } = Api.useApi(refSubmitApi, form, {
      defaultDefaultValue: {},
    });
    watch(
      submitData,
      () => {
        //暂不做任何处理
      },
      {
        deep: true,
      }
    );

    return {
      data: submitData,
      loading: submitLoading,
      p,
      methods: { forceRefresh: submitForceRefresh },
    };
  }

  static useSend2Target(_selfNamespace, target, formData) {
    if (!target) {
      return;
    }
    if (typeof target === "string") {
      const sendData = _.cloneDeep(formData);
      const _target = WidgetNameSpace.getNamespaceComponentId(
        target,
        _selfNamespace
      );
      WidgetCenter.execute(_target, "setValue", {
        dataMergeMode: "merge",
        data: sendData,
      });
    } else if (typeof target === "object") {
      const { id, srcData, dataMergeMode = "merge" } = target;
      if (!id) {
        return;
      }
      if (srcData) {
        const _target = WidgetNameSpace.getNamespaceComponentId(
          id,
          _selfNamespace
        );
        //srcData可以作为模板
        const sendData = Expression.dataMapping(
          _.cloneDeep(srcData, _.cloneDeep(formData))
        );
        WidgetCenter.execute(_target, "setValue", {
          dataMergeMode: dataMergeMode,
          data: sendData,
        });
      } else {
        const sendData = _.cloneDeep(formData);
        WidgetCenter.execute(_target, "setValue", {
          dataMergeMode: dataMergeMode,
          data: sendData,
        });
      }
    }
  }
}
