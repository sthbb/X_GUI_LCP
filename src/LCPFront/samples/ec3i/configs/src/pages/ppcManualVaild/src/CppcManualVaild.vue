<template>
  <div class="ppc-container">
    <el-form :inline="true" v-model="searchForm">
      <el-form-item :label="t('tb_eqp_type_kind')" prop="EQP_TYPE">
        <el-input
          v-model="searchForm.EQP_TYPE"
          :placeholder="t('tg_placeholder')"
          clearable
          disabled
        >
        </el-input>
      </el-form-item>
      <el-form-item :label="t('tb_addeqp_modelid')" prop="MODEL_ID">
        <el-select
          v-model="searchForm.MODEL_ID"
          :placeholder="t('tg_placeholder')"
          clearable
        >
          <el-option
            v-for="(item, index) in eqpModelList"
            :key="index"
            :value="item.value"
            :label="item.label"
          >
          </el-option>
        </el-select>
      </el-form-item>
      <el-form-item
        :label="t('frm_item_recipe_download_prodType')"
        prop="EQP_TYPE"
      >
        <el-select
          v-model="searchForm.PROD_TYPE"
          :placeholder="t('tg_placeholder')"
          clearable
        >
          <el-option
            v-for="(item, index) in prodTypeList"
            :key="index"
            :value="item.value"
            :label="item.label"
          ></el-option>
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-button icon="search" status="primary" @click="searchEvent">{{
          t("btn_query")
        }}</el-button>
      </el-form-item>
    </el-form>

    <el-form
      ref="compareForm"
      :model="pkForm"
      :rules="vaildRules"
      style="padding-top: 1px"
    >
      <el-divider style="position: relative" content-position="left"
        >Golden Recipe</el-divider
      >
      <el-row>
        <el-form-item
          :label="t('tb_recipe_id')"
          class="pk-form-item"
          prop="RECIPE_ID_BASE"
        >
          <el-select
            v-model="pkForm.RECIPE_ID_BASE"
            :placeholder="t('tg_placeholder')"
            clearable
            :validate-event="false"
          >
            <el-option
              v-for="(item, index) in recipeIdList"
              :key="index"
              :value="item.value"
              :label="item.label"
            >
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item
          :label="t('tb_recipe_version')"
          class="pk-form-item"
          prop="RECIPE_VER_BASE"
        >
          <el-select
            v-model="pkForm.RECIPE_VER_BASE"
            :placeholder="t('tg_placeholder')"
            clearable
            :validate-event="false"
          >
            <el-option
              v-for="(item, index) in versionList.RECIPE_ID_BASE"
              :key="index"
              :value="item.value"
              :label="item.label"
            >
            </el-option>
          </el-select>
        </el-form-item>
      </el-row>
      <el-divider content-position="left">PK Recipe</el-divider>
      <el-row>
        <el-form-item
          :label="t('tb_recipe_id')"
          class="pk-form-item"
          prop="RECIPE_ID_PK_1"
        >
          <el-select
            v-model="pkForm.RECIPE_ID_PK_1"
            :placeholder="t('tg_placeholder')"
            clearable
            :validate-event="false"
          >
            <el-option
              v-for="(item, index) in recipeIdList"
              :key="index"
              :value="item.value"
              :label="item.label"
            >
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item
          :label="t('tb_recipe_version')"
          class="pk-form-item"
          prop="RECIPE_VER_PK_1"
        >
          <el-select
            v-model="pkForm.RECIPE_VER_PK_1"
            :placeholder="t('tg_placeholder')"
            clearable
            :validate-event="false"
          >
            <el-option
              v-for="(item, index) in versionList.RECIPE_ID_PK_1"
              :key="index"
              :value="item.value"
              :label="item.label"
            >
            </el-option>
          </el-select> </el-form-item
      ></el-row>
      <el-row>
        <el-form-item
          class="pk-form-item"
          :label="t('tb_recipe_id')"
          prop="RECIPE_ID_PK_2"
        >
          <el-select
            v-model="pkForm.RECIPE_ID_PK_2"
            :placeholder="t('tg_placeholder')"
            clearable
            :validate-event="false"
          >
            <el-option
              v-for="(item, index) in recipeIdList"
              :key="index"
              :value="item.value"
              :label="item.label"
            >
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item
          class="pk-form-item"
          :label="t('tb_recipe_version')"
          prop="RECIPE_VER_PK_2"
        >
          <el-select
            v-model="pkForm.RECIPE_VER_PK_2"
            :placeholder="t('tg_placeholder')"
            clearable
            :validate-event="false"
          >
            <el-option
              v-for="(item, index) in versionList.RECIPE_ID_PK_2"
              :key="index"
              :value="item.value"
              :label="item.label"
            >
            </el-option>
          </el-select> </el-form-item
      ></el-row>
      <el-row>
        <el-form-item
          class="pk-form-item"
          :label="t('tb_recipe_id')"
          prop="RECIPE_ID_PK_3"
        >
          <el-select
            v-model="pkForm.RECIPE_ID_PK_3"
            :placeholder="t('tg_placeholder')"
            clearable
            :validate-event="false"
          >
            <el-option
              v-for="(item, index) in recipeIdList"
              :key="index"
              :value="item.value"
              :label="item.label"
            >
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item
          class="pk-form-item"
          :label="t('tb_recipe_version')"
          prop="RECIPE_VER_PK_3"
        >
          <el-select
            v-model="pkForm.RECIPE_VER_PK_3"
            :placeholder="t('tg_placeholder')"
            clearable
            :validate-event="false"
          >
            <el-option
              v-for="(item, index) in versionList.RECIPE_ID_PK_3"
              :key="index"
              :value="item.value"
              :label="item.label"
            >
            </el-option>
          </el-select>
        </el-form-item>
      </el-row>
      <el-form-item style="margin-left: 200px">
        <el-button status="primary" @click="compareGoldenRecipe">{{
          t("btn_ppc_compare")
        }}</el-button>
      </el-form-item>
    </el-form>

    <el-dialog
      v-model="showModelEdit"
      :title="t('vxm_dialog_ppc_compare')"
      width="1500"
      height="700"
      destroy-on-close
      @close="xModalCloseEvent"
    >
      <el-radio-group v-model="selectTab" class="tab-group">
        <el-radio-button
          label="tab1"
          :content="t('ppc_tab_golden1')"
        ></el-radio-button>
        <el-radio-button
          label="tab2"
          :content="t('ppc_tab_golden2')"
        ></el-radio-button>
        <el-radio-button
          label="tab3"
          :content="t('ppc_tab_golden3')"
        ></el-radio-button>
      </el-radio-group>

      <div class="line"></div>

      <div v-show="selectTab === 'tab1'">
        <wbWire
          :isManual="true"
          :wireM="componentData[0].wireM"
          :rectM="componentData[0].rectM"
          :paraHistM="componentData[0].paraHistM"
        >
        </wbWire>
      </div>
      <div v-show="selectTab === 'tab2'">
        <wbWire
          :isManual="true"
          :wireM="componentData[1].wireM"
          :rectM="componentData[1].rectM"
          :paraHistM="componentData[1].paraHistM"
        >
        </wbWire>
      </div>
      <div v-show="selectTab === 'tab3'">
        <wbWire
          :isManual="true"
          :wireM="componentData[2].wireM"
          :rectM="componentData[2].rectM"
          :paraHistM="componentData[2].paraHistM"
        >
        </wbWire>
      </div>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, onMounted, watch, reactive } from "vue";
import { Hooks, Utils } from "@lcp/xrenderer";
import { ElNotification, ElMessageBox } from "element-plus";
import wbWire from "@/pages/ppc/recipeCompareDetail.vue";

const { I18n } = Hooks;
const { request } = Utils;
//转换时间格式
const Format = (fmt, date) => {
  let o = {
    "M+": date.getMonth() + 1, //月份
    "d+": date.getDate(), //日
    "h+": date.getHours(), //小时
    "m+": date.getMinutes(), //分
    "s+": date.getSeconds(), //秒
    "q+": Math.floor((date.getMonth() + 3) / 3), //季度
    S: date.getMilliseconds(), //毫秒
  };
  if (/(y+)/.test(fmt))
    fmt = fmt.replace(
      RegExp.$1,
      (date.getFullYear() + "").substr(4 - RegExp.$1.length)
    );
  for (let k in o)
    if (new RegExp("(" + k + ")").test(fmt))
      fmt = fmt.replace(
        RegExp.$1,
        RegExp.$1.length == 1 ? o[k] : ("00" + o[k]).substr(("" + o[k]).length)
      );
  return fmt;
};
const { t } = I18n.useTranslate();
const compareForm = ref();
const searchForm = ref({
  EQP_TYPE: "WireBond",
  MODEL_ID: "",
  PROD_TYPE: "",
  vRecipeList: [],
});
const eqpModelList = ref([]);
const prodTypeList = ref([]);
const pkForm = ref({
  RECIPE_ID_BASE: "",
  RECIPE_VER_BASE: "",
  RECIPE_ID_PK_1: "",
  RECIPE_VER_PK_1: "",
  RECIPE_ID_PK_2: "",
  RECIPE_VER_PK_2: "",
  RECIPE_ID_PK_3: "",
  RECIPE_VER_PK_3: "",
});
const versionList = ref([]);
const recipeIdList = ref([]);
const vRecipeList = ref([]);
const componentData = ref([
  {
    wireM: [],
    rectM: [],
    paraHistM: [],
  },
  {
    wireM: [],
    rectM: [],
    paraHistM: [],
  },
  {
    wireM: [],
    rectM: [],
    paraHistM: [],
  },
]);
const showModelEdit = ref(false);
const selectTab = ref("tab1");
const checkIsFullMeet = (data) => {
  if (
    pkForm.value[data.field] &&
    !checkIsFullMeetEvent(pkForm.value, data.field)
  ) {
    return new Error(`${data.field}关联项无值`);
  } else {
    return true;
  }
};
const checkSelIsRepeat = (data) => {
  if (
    pkForm.value[data.field] &&
    checkSelIsRepeatEvent(pkForm.value, data.field)
  ) {
    return new Error(`${data.field}存在重复比对项`);
  } else {
    return true;
  }
};
const checkIsFullMeetEvent = (vaildObj, objKey) => {
  let isFullMeet = false;
  let objMatchCode = objKey.includes("_ID_")
    ? objKey
    : objKey.replace("_VER_", "_ID_");
  let objMatchVersion = objKey.includes("_VER_")
    ? objKey
    : objKey.replace("_ID_", "_VER_");
  if (
    (!vaildObj[objMatchCode] && !vaildObj[objMatchVersion]) ||
    (!!vaildObj[objMatchCode] && !!vaildObj[objMatchVersion])
  ) {
    isFullMeet = true;
  }
  return isFullMeet;
};
const checkSelIsRepeatEvent = (vaildObj, objKey) => {
  let objMatchCode = objKey.includes("_ID_")
    ? objKey
    : objKey.replace("_VER_", "_ID_");
  let objMatchVersion = objKey.includes("_VER_")
    ? objKey
    : objKey.replace("_ID_", "_VER_");
  //重新组装校验对象
  //console.log("组装前的校验对象::"+ JSON.stringify(vaildObj))
  let vaildArr = Object.keys(vaildObj)
    //获取配方编码集合，排除当前关联配方编码
    .filter((item) => item.includes("_ID_") && item != objMatchCode)
    //[{ 配方编码: '', 配方版本: '' }]
    .map((itemCode) => {
      let itemVer = itemCode.replace("_ID_", "_VER_");
      return { code: vaildObj[itemCode], version: vaildObj[itemVer] };
    });
  //console.log("组装后的校验对象::"+ JSON.stringify(vaildArr))

  //判断数组中某个对象value值是否与另一个对象value值完全重复
  let isRepeat = vaildArr.reduce((prev, curV, curIndex, arr) => {
    if (
      curV["code"] == vaildObj[objMatchCode] &&
      curV["version"] == vaildObj[objMatchVersion]
    ) {
      prev = true;
    }
    return prev;
  }, false); //设置prev默认类型为bool值，并且初始值为false
  return isRepeat;
};
//验证规则
const vaildRules = {
  RECIPE_ID_BASE: [{ required: true, message: t("tb_validator_recipe_id") }],
  RECIPE_VER_BASE: [
    { required: true, message: t("tb_validator_recipe_version") },
  ],
  RECIPE_ID_PK_1: [
    { required: true, message: t("tb_validator_recipe_id"), trigger: "submit" },
    { validator: checkIsFullMeet },
    { validator: checkSelIsRepeat },
  ],
  RECIPE_VER_PK_1: [
    { required: true, message: t("tb_validator_recipe_version") },
    { validator: checkIsFullMeet },
    { validator: checkSelIsRepeat },
  ],
  RECIPE_ID_PK_2: [
    { validator: checkIsFullMeet },
    { validator: checkSelIsRepeat },
  ],
  RECIPE_VER_PK_2: [
    { validator: checkIsFullMeet },
    { validator: checkSelIsRepeat },
  ],
  RECIPE_ID_PK_3: [
    { validator: checkIsFullMeet },
    { validator: checkSelIsRepeat },
  ],
  RECIPE_VER_PK_3: [
    { validator: checkIsFullMeet },
    { validator: checkSelIsRepeat },
  ],
};
//初始化设备型号
const initComboEqpModel = () => {
  request({
    method: "get",
    url: "/api/EqpManagement/GetAllEqpModel",
    reqData: {
      eqpType: searchForm.value.EQP_TYPE,
    },
  }).then((res) => {
    // eqpModelList.value = res.map((m) => {
    eqpModelList.value = res.data.records.map((m) => {
      return {
        id: m.MODEL_ID,
        value: m.MODEL_ID,
        label: m.MODEL_ID,
      };
    });
  });
};

//初始化产品型号/配方型号
const initComboProdType = () => {
  request({
    method: "get",
    url: "/api/EqpManagement/GetProdTypeList",
    reqData: {},
  }).then((res) => {
    prodTypeList.value = res.data.list.map((item) => {
      // prodTypeList.value = res.map((item) => {
      return {
        id: item.ENUM_VAL,
        value: item.ENUM_VAL,
        label: item.ENUM_VAL,
      };
    });
  });
};

onMounted(() => {
  initComboEqpModel();
  initComboProdType();
  Object.keys(pkForm.value)
    .filter((_) =>
      [
        "RECIPE_ID_BASE",
        "RECIPE_ID_PK_1",
        "RECIPE_ID_PK_2",
        "RECIPE_ID_PK_3",
      ].includes(_)
    )
    .forEach((_) => {
      watch(
        () => pkForm.value[_],
        (newVal, oldVal) => {
          // RECIPE_ID值变化时，重置RECIPE_VER值
          const verKey = _.replace("_ID_", "_VER_");
          pkForm.value[verKey] = "";

          // 过滤出与选中RECIPE_ID相同的数组元素
          versionList.value[_] = vRecipeList.value
            .filter((item) => item.RECIPE_ID == newVal)
            .map((item) => item.RECIPE_VER)
            .filter((x, index, self) => self.indexOf(x) === index)
            .map((item) => ({ value: item, label: item }));
        },
        { deep: true }
      );
    });
});

const searchEvent = () => {
  let eqpType = searchForm.value.EQP_TYPE ?? "";
  let modelId = searchForm.value.MODEL_ID ?? "";
  let prodType = searchForm.value.PROD_TYPE ?? "";
  if (!modelId) {
    ElNotification({
      title: "warning",
      message: t("tb_validator_model_id"),
      type: "warning",
    });
  } else if (!prodType) {
    ElNotification({
      title: "warning",
      message: t("tb_validator_prod_type"),
      type: "warning",
    });
  } else {
    request({
      method: "get",
      url: "/api/GoldenRecipeCompare/GetGoldenRecipeList",
      reqData: {
        eqpType: eqpType,
        modelId: modelId,
        prodType: prodType,
      },
    }).then((res) => {
      vRecipeList.value = res.data.List;
    });
  }
};
const compareGoldenRecipe = async () => {
  await compareForm.value.validate((valid) => {
    if (!valid) {
    } else {
      let prodType = searchForm.value.PROD_TYPE ?? "";
      if (!prodType) {
        ElNotification({
          title: "warning",
          message: t("tb_validator_prod_type"),
          type: "warning",
        });
      } else {
        //组装成EAP需要的数据格式
        let recipeList = Object.keys(pkForm.value)
          .filter((item) => item.includes("_ID_") && !!pkForm.value[item])
          .map((key) => {
            let version = key.replace("_ID_", "_VER_");
            let isGolden = key == "RECIPE_ID_BASE" ? "Y" : "N";
            return {
              RECIPE_ID: pkForm.value[key],
              VERSION: pkForm.value[version],
              PROD_TYPE: prodType,
              IS_GOLDEN: isGolden,
            };
          });
        request({
          method: "post",
          url: "/api/GoldenRecipeCompare/execGoldenRecipeCompare",
          reqData: {
            MODEL_ID: searchForm.value.MODEL_ID,
            RECIPES: recipeList,
          },
        })
          .then((res) => {
            if (!res.data.IsOk) {
              ElNotification({
                title: "warning",
                message: res.data.Msg,
                type: "warning",
              });
            } else {
              //msg_compare_success 比对成功
              ElNotification({
                title: "success",
                message: t("msg_compare_success"),
                type: "success",
              });
              let nowP = new Date();
              let timeKey = Format("yyyyMMddhhmmssS", nowP);
              let eventTime = Format("yyyy-MM-dd hh:mm:ss", nowP);
              recipeList
                .filter((item) => item.IS_GOLDEN == "N")
                .map((item, index) => {
                  //转化EAP返回的_Witer数据格式，以适应WB打线图组件代码
                  let wireMList = res.data.Dict[
                    item.RECIPE_ID + "_Witer" + "_" + item.VERSION
                  ].map((wireMItem, wireMIndex) => {
                    return {
                      TIME_KEY: timeKey,
                      RECIPE_ID: item.RECIPE_ID,
                      RECIPE_VER: item.VERSION,
                      EQP_ID: "ALL",
                      WIRE_ID: wireMItem["WIREID"],
                      START_POINT_ATTRIBUTE: wireMItem["STARTPOINTATTRIBUTE"],
                      GOLDEN_START_POINT_X: wireMItem["GOLDENSTARTPOINTX"],
                      CURRENT_START_POINT_X: wireMItem["CURRENTSTARTPOINTX"],
                      START_POINT_X_OVER: wireMItem["STARTPOINTXOVER"],
                      GOLDEN_START_POINT_Y: wireMItem["GOLDENSTARTPOINTY"],
                      CURRENT_START_POINT_Y: wireMItem["CURRENTSTARTPOINTY"],
                      START_POINT_Y_OVER: wireMItem["STARTPOINTYOVER"],
                      END_POINT_ATTRIBUTE: wireMItem["ENDPOINTATTRIBUTE"],
                      GOLDEN_END_POINT_X: wireMItem["GOLDENENDPOINTX"],
                      CURRENT_END_POINT_X: wireMItem["CURRENTENDPOINTX"],
                      END_POINT_X_OVER: wireMItem["ENDPOINTXOVER"],
                      GOLDEN_END_POINT_Y: wireMItem["GOLDENENDPOINTY"],
                      CURRENT_END_POINT_Y: wireMItem["CURRENTENDPOINTY"],
                      END_POINT_Y_OVER: wireMItem["ENDPOINTYOVER"],
                      IS_PASS: wireMItem["ISPASS"],
                      EVENT_TIME: eventTime,
                      EVENT_NAME: "ParaCheck",
                    };
                  });
                  //转化EAP返回的_Para_Compare数据格式，以适应WB打线图组件代码
                  let paraHistList = res.data.Dict[
                    item.RECIPE_ID + "_Para_Compare" + "_" + item.VERSION
                  ].map((paraHistItem, paraHistIndex) => {
                    return {
                      TIME_KEY: timeKey,
                      RECIPE_ID: item.RECIPE_ID,
                      RECIPE_VER: item.VERSION,
                      EQP_ID: "ALL",
                      MODEL_ID: searchForm.value.MODEL_ID,
                      PARA_GROUP: paraHistItem["PARAMETERGROUPNAME"],
                      PARA_TYPE: paraHistItem["PARAMETERTYPE"],
                      PARA_NAME: paraHistItem["PARAMETERNAME"],
                      PARA_UNITS: paraHistItem["PARAMETERUNITS"],
                      PARA_MODE: paraHistItem["COMPAREMODE"],
                      LOWER_LIMIT: paraHistItem["LOWERLIMIT"],
                      UPPER_LIMIT: paraHistItem["UPPERLIMIT"],
                      //"SPECVALUE": paraHistItem['SPECVALUE'],
                      CURR_VAL: paraHistItem["CURRENTVALUE"],
                      IS_RESULT: paraHistItem["ISPASS"],
                      TARGET: paraHistItem["GOLDENVALUE"],
                      EVENT_TIME: eventTime,
                    };
                  });
                  //设置WB打线图组件值
                  componentData.value[index] = {
                    wireM: wireMList,
                    rectM:
                      res.data.Dict[
                        item.RECIPE_ID + "_Plate" + "_" + item.VERSION
                      ],
                    paraHistM: paraHistList,
                  };
                });
              //显示弹窗
              showModelEdit.value = true;
            }
          })
          .catch((e) => {
            //msg_compare_fail 比对失败
            ElNotification({
              title: "warning",
              message: t("msg_compare_fail"),
              type: "warning",
            });
          });
      }
    }
  });
};
const xModalCloseEvent = () => {
  componentData.value = [
    {
      wireM: [],
      rectM: [],
      paraHistM: [],
    },
    {
      wireM: [],
      rectM: [],
      paraHistM: [],
    },
    {
      wireM: [],
      rectM: [],
      paraHistM: [],
    },
  ];
};
watch(
  vRecipeList,
  (newVal) => {
    //获取RECIPE_ID集合
    recipeIdList.value = newVal
      .map((item) => item.RECIPE_ID)
      //数组元素去重
      .filter((x, index, self) => self.indexOf(x) === index)
      //数组重新组装
      .map((item) => {
        return { value: item, label: item };
      });
  },
  {
    deep: true,
    immediate: true,
  }
);
</script>

<style lang="scss" scoped>
.xnebula .ppc-container {
  height: 100%;
  padding: calc(16px - var(--theme-two-columns))
    calc(16px - var(--theme-two-columns)) 0;
}
div.line {
  border: 1px solid #dcdfe6;
  margin: -1px 0 0.6em 0;
}
.el-header,
.el-footer {
  padding: 0;
  height: max-content !important;
}
.el-main {
  padding: 0;
  height: 100% !important;
}
.el-form-item {
  margin-left: 1em;
}
::v-deep.pk-form-item .el-form-item__label:before {
  content: "*";
  color: transparent;
  margin-right: 0.3em;
  font-family: Verdana, Arial, Tahoma;
  font-weight: 400;
}
</style>
