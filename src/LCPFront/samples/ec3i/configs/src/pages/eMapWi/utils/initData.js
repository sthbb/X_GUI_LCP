const columns = [
  {
    type: "index",
    label: "tb_menu_index",
    width: 60,
  },
  {
    prop: "FAC_ID",
    label: "tb_eqplv_facid",
  },
  {
    prop: "EQP_TYPE",
    label: "frm_item_recipe_download_eqpType",
  },
  {
    prop: "EWI_ID",
    label: "tb_mapping_wi_name",
  },
  {
    prop: "EWI_STATE",
    label: "tb_ewi_status",
  },
  {
    prop: "EWI_VER",
    label: "tb_ewi_ver",
  },
  {
    prop: "VENDER_ID",
    label: "frm_item_strip_dieTrace_custId",
  },
  {
    prop: "WAFER_TYPE",
    label: "tb_wafermap_type",
  },
  {
    prop: "DIE_TYPE",
    label: "tb_die_type",
  },
  {
    prop: "ROWCT",
    label: "frm_item_strip_trace_row",
  },
  {
    prop: "COLCT",
    label: "frm_item_strip_trace_column",
  },
  {
    prop: "FNLOC",
    label: "tb_fnloc",
  },
  {
    prop: "REFP_INFO",
    label: "tb_refp_info",
  },
  {
    prop: "REFP1_Y",
    label: "tb_refp1_y",
  },
  {
    prop: "REFP1_X",
    label: "tb_refp1_x",
  },
  {
    prop: "REFP2_Y",
    label: "tb_refp2_y",
  },
  {
    prop: "REFP2_X",
    label: "tb_refp2_x",
  },
  {
    prop: "REFP3_Y",
    label: "tb_refp3_y",
  },
  {
    prop: "REFP3_X",
    label: "tb_refp3_x",
  },
  {
    prop: "REFP4_Y",
    label: "tb_refp4_y",
  },
  {
    prop: "REFP4_X",
    label: "tb_refp4_x",
  },
  {
    prop: "FILE_ROT",
    label: "tb_file_angle",
  },
  {
    prop: "FILE_NO",
    label: "tb_file_nu",
  },
  {
    prop: "FILE_VER",
    label: "tb_file_ver",
  },
  {
    prop: "CREATE_USER",
    label: "colorset_Creator",
  },
  {
    prop: "CREATE_TIME",
    label: "tb_create_time",
  },
  {
    prop: "CHECK_USER",
    label: "tb_check_user",
  },
  {
    prop: "CHECK_TIME",
    label: "tb_check_time",
  },
  {
    prop: "CONFIRM_USER",
    label: "tb_confirmator",
  },
  {
    prop: "CONFIRM_TIME",
    label: "tb_confirm_time",
  },
  {
    prop: "REMARK",
    label: "frm_item_recipe_download_remark",
  },
  {
    prop: "EVENT_USER",
    label: "tb_wafer_history_eventUser",
  },
  {
    prop: "EVENT_TIME",
    label: "frm_item_wafer_lotLinkWafer_eventTime",
  },
  {
    prop: "BPM_PROC_ID",
    label: "process_instance",
  },
  {
    prop: "Operation",
    label: "a_action",
    slotName: "action",
    fixed: "right",
    minWidth: 260,
  },
];
const waferTypeList = ["WM", "BB"];
const ewiStateList = ["A", "O1", "Y", "N"];
const angleList = [
  { value: "DOWN", label: "Down(0°)" },
  { value: "LEFT", label: "Left(90°)" },
  { value: "UP", label: "Up(180°)" },
  { value: "RIGHT", label: "Right(270°)" },
];
const rules = {
  facId: [
    {
      required: true,
      message: "rms_tip_factory_type",
      trigger: ["bulr", "change"],
    },
  ],
  eqpType: [
    {
      required: true,
      message: "rms_tip_equipment_station",
      trigger: ["bulr", "change"],
    },
  ],
};
const editRules = {
  VENDER_ID: [
    { required: true, message: "tb_vender_id", trigger: ["bulr", "change"] },
  ],
  WAFER_TYPE: [
    {
      required: true,
      message: "tb_select_waferMap",
      trigger: ["bulr", "change"],
    },
  ],
  DIE_TYPE: [
    {
      required: true,
      message: "tb_select_die_type",
      trigger: ["bulr", "change"],
    },
  ],
  ROWCT: [
    { required: true, message: "tb_enter_rows", trigger: ["bulr", "change"] },
  ],
  COLCT: [
    {
      required: true,
      message: "tb_entering_cols",
      trigger: ["bulr", "change"],
    },
  ],
  FNLOC: [
    { required: true, message: "tb_select_fnloc", trigger: ["bulr", "change"] },
  ],
  FILE_NO: [
    {
      required: true,
      message: "tb_enter_file_no",
      trigger: ["bulr", "change"],
    },
  ],
  FILE_VER: [
    {
      required: true,
      message: "tb_enter_file_version",
      trigger: ["bulr", "change"],
    },
  ],
  RealMapPic: [
    {
      required: true,
      message: "tb_upload_realwaferpic",
      trigger: ["bulr", "change"],
    },
  ],
  RealRefpPic: [
    {
      required: true,
      message: "tb_upload_reafrefwaferpic",
      trigger: ["bulr", "change"],
    },
  ],
  MapPic: [
    {
      required: true,
      message: "tb_upload_mapfullpic",
      trigger: ["bulr", "change"],
    },
  ],
  MapRefpPic: [
    {
      required: true,
      message: "tb_upload_maprefpic",
      trigger: ["bulr", "change"],
    },
  ],
};
export { columns, waferTypeList, ewiStateList, angleList, rules, editRules };
