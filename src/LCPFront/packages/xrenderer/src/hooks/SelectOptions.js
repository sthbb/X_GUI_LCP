import { ref, watch, onMounted } from "vue";
import { I18n } from "./I18n.js";

/**
 * @class SelectOptions
 */
export class SelectOptions {
  static checkOptionsAndValue(
    refName,
    refValueField,
    options,
    scopedData,
    refMultiple
  ) {
    //级联切换BUG问题修改-方案2(已知的最佳方案)
    const arr = (options.value ?? []).map((v) => v[refValueField.value]);
    if (refMultiple?.value) {
      //多选
      //已经被选择的数组
      const selectedArr = scopedData.value[refName.value];
      //校验
      if (selectedArr === undefined || selectedArr === undefined) {
        return;
      }
      //输入了string型不需要判断
      if (typeof selectedArr === "string") {
        return;
      }
      //非数组不符合多选条件
      if (!Array.isArray(selectedArr)) {
        return;
      }
      //仅数组时需要做校验
      //取得交集
      const intersection = arr.filter((origin) => selectedArr.includes(origin));
      scopedData.value[refName.value] = intersection;
    } else {
      //单选
      if (!arr.includes(scopedData.value[refName.value])) {
        scopedData.value[refName.value] = undefined;
      }
    }
  }

  //同步syncOptions
  static syncOptions(
    refLabelField,
    refValueField,
    options,
    curPropOptions,
    curData,
    refMultiple
  ) {
    //翻译方法
    //const { t } = I18n.useTranslate();
    if (curPropOptions !== null && curPropOptions !== undefined) {
      //避免重复的翻译影响效率
      options.value = curPropOptions;
      // options.value = curPropOptions.map((o) => {
      //   return {
      //     [refLabelField.value]: t(o[refLabelField.value]),
      //     [refValueField.value]: o[refValueField.value],
      //     ...o,
      //   };
      // }); //这样做主要为了翻译label中的文字
    } else {
      //适配新老接口
      const list = (Array.isArray(curData) ? curData : curData?.list) || [];
      options.value = list.every((item) => typeof item === "string")
        ? list.map((v) => {
            return { label: v, value: v };
          })
        : list;
    }
  }
  static useSelectOptions(
    refLabelField,
    refValueField,
    refPropOptions,
    data,
    scopedData,
    refName,
    refMultiple
  ) {
    //下拉框的最终选项
    const options = ref([]);

    //首次加载是否检查value是否存在options中
    onMounted(() => {
      SelectOptions.syncOptions(
        refLabelField,
        refValueField,
        options,
        refPropOptions.value,
        data.value,
        refMultiple
      );
      // SelectOptions.checkOptionsAndValue(
      //   refName,
      //   refValueField,
      //   options,
      //   scopedData
      // );
    });

    //观察并且合并复制(找准修改option时机)
    watch(
      [refPropOptions, data],
      ([curPropOptions, curData]) => {
        SelectOptions.syncOptions(
          refLabelField,
          refValueField,
          options,
          curPropOptions,
          curData,
          refMultiple
        );

        SelectOptions.checkOptionsAndValue(
          refName,
          refValueField,
          options,
          scopedData,
          refMultiple
        );
      },
      {
        // immediate: true,
        deep: true,
      }
    );
    return options;
  }
}
