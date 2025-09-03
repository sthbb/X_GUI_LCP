import { Hooks } from "@lcp/xrenderer";
import { ElNotification, ElMessage, ElMessageBox } from "element-plus";

const { PaginationSettings } = Hooks;
const defaultPage = {
  pageCurrent: PaginationSettings.DEFAULT_CURRENT_PAGE,
  pageSize: PaginationSettings.DEFAULT_PAGE_SIZE,
  total: 0,
};
const paraCheckColumns = [
  {
    prop: "TIME_KEY",
    label: "time_keyword",
  },
  {
    prop: "RECIPE_ID",
    label: "tb_recipe_id",
  },
  {
    prop: "RECIPE_VER",
    label: "frm_item_recipeVer",
  },
  {
    prop: "EQP_ID",
    label: "tb_wafer_history_eqpId",
  },
  {
    prop: "MODEL_ID",
    label: "tb_type_id",
  },
  {
    prop: "PARA_TYPE",
    label: "frm_item_recipe_download_prodType",
  },
  {
    prop: "PARA_GROUP",
    label: "tb_menu_parametergroup",
  },
  {
    prop: "PARA_ID",
    label: "tb_menu_paraid",
  },
  {
    prop: "",
    label: "tb_menu_paraname",
  },
  {
    prop: "PARA_UNITS",
    label: "tb_menu_parameterunit",
  },
  {
    prop: "PARA_MODE",
    label: "tb_menu_paramode",
  },
  {
    prop: "TARGET",
    label: "tb_menu_target",
  },
  {
    prop: "LOWER_LIMIT",
    label: "tb_menu_lowerlimit",
  },
  {
    prop: "UPPER_LIMIT",
    label: "tb_menu_upperlimit",
  },
  {
    prop: "IS_RESULT",
    label: "IS_RESULT_Label",
  },
  {
    prop: "CURR_VAL",
    label: "CURR_VAL_Label",
  },
  {
    prop: "EVENT_TIME",
    label: "tb_event_time",
  },
];

const coordinateCheckColumns = [
  {
    prop: "TIME_KEY",
    label: "time_keyword",
  },
  {
    prop: "RECIPE_ID",
    label: "tb_recipe_id",
  },
  {
    prop: "RECIPE_VER",
    label: "frm_item_recipeVer",
  },
  {
    prop: "EQP_ID",
    label: "tb_wafer_history_eqpId",
  },
  {
    prop: "WIRE_ID",
    label: "WIRE_ID_Label",
  },
  {
    prop: "START_POINT_ATTRIBUTE",
    label: "START_POINT_ATTRIBUTE_Label",
  },
  {
    prop: "GOLDEN_START_POINT_X",
    label: "GOLDEN_START_POINT_X_Label",
  },
  {
    prop: "CURRENT_START_POINT_X",
    label: "CURRENT_START_POINT_X_Label",
  },
  {
    prop: "START_POINT_X_OVER",
    label: "START_POINT_X_OVER_Label",
  },
  {
    prop: "GOLDEN_START_POINT_Y",
    label: "GOLDEN_START_POINT_Y_Label",
  },
  {
    prop: "CURRENT_START_POINT",
    label: "CURRENT_START_POINT_Y_Label",
  },
  {
    prop: "START_POINT_Y_OVER",
    label: "START_POINT_Y_OVER_Label",
  },
  {
    prop: "END_POINT_ATTRIBUTE",
    label: "END_POINT_ATTRIBUTE_Label",
  },
  {
    prop: "GOLDEN_END_POINT_X",
    label: "GOLDEN_END_POINT_X_Label",
  },
  {
    prop: "CURRENT_END_POINT_X",
    label: "CURRENT_END_POINT_X_Label",
  },
  {
    prop: "END_POINT_X_OVER",
    label: "END_POINT_X_OVER_Label",
  },
  {
    prop: "GOLDEN_END_POINT_Y",
    label: "GOLDEN_END_POINT_Y_Label",
  },
  {
    prop: "CURRENT_END_POINT_Y",
    label: "CURRENT_END_POINT_Y_Label",
  },
  {
    prop: "END_POINT_Y_OVER",
    label: "END_POINT_Y_OVER_Label",
  },
  {
    prop: "IS_PASS",
    label: "IS_RESULT_Label",
  },
  {
    prop: "EVENT_TIME",
    label: "tb_wafer_history_eventTime",
  },
  {
    prop: "EVENT_NAME",
    label: "ACTION_NAME_Label",
  },
];

const recipeCompareDefaultData = [
  {
    id: "params",
    label: "para_check_result",
    columns: paraCheckColumns || [],
    page: defaultPage,
    data: [],
  },
  {
    id: "locations",
    label: "coordinate_check_result",
    columns: coordinateCheckColumns || [],
    page: defaultPage,
    data: [],
  },
];

const recipeLineData = [
  {
    id: "ORG",
    label: "ORG",
  },
  {
    id: "Golden Off",
    label: "Golden Off",
  },
  {
    id: "Target Off",
    label: "Target Off",
  },
  {
    id: "Wire Off",
    label: "Wire Off",
  },
  {
    id: "Wire On",
    label: "Wire On",
  },
  {
    id: "Scale Up",
    label: "Scale Up",
  },
  {
    id: "Scale Down",
    label: "Scale Down",
  },
];

const basicStripConfig = {
  topX: 35,
  topY: 20,
  offsetX: 0,
  offsetY: 0,
  golden: {
    color: "yellow", //Gold  颜色
    colorPoint: "yellow", //Gold  颜色
  },
  target: {
    color: "white", //target  颜色
    colorPoint: "white", //target  颜色
  },
  rectColorLeft: "pink", //矩形左上角顶点  颜色
  rectColorRight: "red", //矩形右下角顶点  颜色
  basicStripColorLeft: "white", //基板左上角顶点  颜色
  basicStripColorRight: "white", //基板右下角顶点  颜色
  width: 560, //默认宽度
  height: 530, //默认高度
  zoom: 100, //默认缩放比例
};

const getMax = (data) => {
  const maxX = [
    ...data.Golden_ds.WIRE.map((gl) => gl.START_X),
    ...data.Golden_ds.WIRE.map((gl) => gl.END_X),
    ...data.Golden_ds.PLATE_ALIGN_POINT.map((gr) => gr.ALIGN_X1),
    ...data.Golden_ds.PLATE_ALIGN_POINT.map((gr) => gr.ALIGN_X2),
    ...data.Current_ds.WIRE.map((tl) => tl.START_X),
    ...data.Current_ds.WIRE.map((tl) => tl.END_X),
    ...data.Current_ds.PLATE_ALIGN_POINT.map((tr) => tr.ALIGN_X1),
    ...data.Current_ds.PLATE_ALIGN_POINT.map((tr) => tr.ALIGN_X2),
  ];
  const maxY = [
    ...data.Golden_ds.WIRE.map((gl) => gl.START_Y),
    ...data.Golden_ds.WIRE.map((gl) => gl.END_Y),
    ...data.Golden_ds.PLATE_ALIGN_POINT.map((gr) => gr.ALIGN_Y1),
    ...data.Golden_ds.PLATE_ALIGN_POINT.map((gr) => gr.ALIGN_Y2),
    ...data.Current_ds.WIRE.map((tl) => tl.START_Y),
    ...data.Current_ds.WIRE.map((tl) => tl.END_Y),
    ...data.Current_ds.PLATE_ALIGN_POINT.map((tr) => tr.ALIGN_Y1),
    ...data.Current_ds.PLATE_ALIGN_POINT.map((tr) => tr.ALIGN_Y2),
  ];
  return {
    width: (maxX.length > 0 ? +Math.max(...maxX).toFixed(0) : 0) + 20,
    height: (maxY.length > 0 ? +Math.max(...maxY).toFixed(0) : 0) + 20,
  };
};

const lockRecipeParamsColumns = [
  {
    label: "tb_menu_index",
    type: "index",
  },
  {
    label: "tb_menu_paraname",
    prop: "PARA_NAME",
  },
  {
    label: "tb_menu_paramode",
    prop: "PARA_MODE",
  },
  {
    label: "param_card_para_target",
    prop: "TARGET",
  },
  {
    label: "tb_menu_upper",
    prop: "UPPER_LIMIT",
  },
  {
    label: "tb_menu_lower",
    prop: "LOWER_LIMIT",
  },
  {
    label: "Unit",
    prop: "PARA_UNITS",
  },
  {
    label: "tb_PARA_TYPE",
    prop: "PARA_TYPE",
  },
];

const recipeListData = {
  columns: lockRecipeParamsColumns || [],
  page: defaultPage,
  data: [],
};

const recipeUploadRules = {
  eqpType: [
    {
      required: true,
      message: "tb_validator_eqpType",
    },
  ],
  modelId: [
    {
      required: true,
      message: "tb_validator_model_id",
    },
  ],
  prodType: [
    {
      required: true,
      message: "tb_validator_prodType",
    },
  ],
  eqpId: [
    {
      required: true,
      message: "tb_validator_eqp_id",
    },
  ],
  forWb: [
    {
      required: true,
      message: "tb_validator_forWb",
    },
  ],
  recipeId: [
    {
      required: true,
      message: "tb_validator_recipe_id",
    },
  ],
  subOrSup: [
    {
      required: true,
      message: "tb_validator_subOrSup",
    },
  ],
};

const toast = (message = "", type = "warning", title = "") => {
  ElNotification({
    title,
    message,
    type,
  });
};

const confirm = async (
  tip,
  title,
  confirmButtonText,
  cancelButtonText,
  type = "warning"
) => {
  let result = "";
  await ElMessageBox.confirm(tip, title, {
    confirmButtonText,
    cancelButtonText,
    type,
  })
    .then((res) => {
      result = res;
    })
    .catch((action) => {
      if (action === "cancel") {
        result = action;
      }
    });
  return result;
};
export {
  recipeCompareDefaultData,
  recipeLineData,
  basicStripConfig,
  getMax,
  recipeListData,
  recipeUploadRules,
  toast,
  confirm,
};
