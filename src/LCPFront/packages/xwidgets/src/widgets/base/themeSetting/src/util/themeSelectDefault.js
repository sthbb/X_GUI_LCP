const themeList = {
  xnebula: "xnebula",
  light: "light",
  dark: "dark",
  old :"old",
  green :"green",
  "industry-green":"industryGreen",
  "industry-blue":"industryBlue"
};
export class ThemeSelectDefault {
  //主题背景下拉选项
  static themeBgs = Object.entries(themeList).map(([label, value]) => {
    return {
      value,
      label
    };
  });
  //element-plus变量
  static themeVariables = new Map([
    ["themeHeader", "--theme-header"],
    ["themeSiderbar", "--theme-siderbar"],
    ["themePrimary", "--el-color-primary"],
    ["themeTwoColumns", "--theme-two-columns"],
    ["themeSuccess", "--el-color-success"],
    ["themeInfo", "--el-color-info"],
    ["themeWarn", "--el-color-warning"],
    ["themeDanger", "--el-color-danger"],
    ["themeColor", "--el-text-color-regular"],
    ["themeBorder", "--el-border-color"],
    ["themeBgLayout", "--theme-bg-layout"],
    ["themeBgLight", "--el-fill-color-blank"],
    ["themeBgLighter", "--el-fill-color-light"],
    ["themeFormColor", "--theme-form-color"],
    ["themeTableHeaderBg", "--theme-table-header-bg"],
    ["themeTableHeaderColor", "--theme-table-header-color"],
    ["themeTableBodyBg", "--theme-table-body-bg"],
    ["tableRowPadding", "--table-row-padding"],
    ["tableColumnPadding", "--table-column-padding"],
  ]);
  static themeDataInit = [
    {
      label: "theme_themes",
      id: "themeBg",
      value: "",
      type: "select",
    },
    {
      label: "theme_header_bg",
      id: "themeHeader",
      value: "",
      type: "colorPicker",
    },
    {
      label: "theme_siderbar_bg",
      id: "themeSiderbar",
      value: "",
      type: "colorPicker",
    },
    {
      label: "theme_columns",
      id: "themeTwoColumns",
      value: "",
      type: "checkbox",
    },
    {
      label: "primary_color",
      id: "themePrimary",
      value: "",
      type: "colorPicker",
    },
    {
      label: "theme_success_color",
      id: "themeSuccess",
      value: "",
      type: "colorPicker",
    },
    {
      label: "theme_info_color",
      id: "themeInfo",
      value: "",
      type: "colorPicker",
    },
    {
      label: "theme_warn_color",
      id: "themeWarn",
      value: "",
      type: "colorPicker",
    },
    {
      label: "theme_danger_color",
      id: "themeDanger",
      value: "",
      type: "colorPicker",
    },
    {
      label: "text_color",
      id: "themeColor",
      value: "",
      type: "colorPicker",
    },
    {
      label: "theme_border_color",
      id: "themeBorder",
      value: "",
      type: "colorPicker",
    },
    {
      label: "theme_layout_bg",
      id: "themeBgLayout",
      value: "",
      type: "colorPicker",
    },
    {
      label: "theme_regular_bg",
      id: "themeBgLight",
      value: "",
      type: "colorPicker",
    },
    {
      label: "theme_light_bg",
      id: "themeBgLighter",
      value: "",
      type: "colorPicker",
    },
    {
      label: "theme_form_text_color",
      id: "themeFormColor",
      value: "",
      type: "colorPicker",
    },
    {
      label: "theme_table_header_bg",
      id: "themeTableHeaderBg",
      value: "",
      type: "colorPicker",
    },
    {
      label: "theme_table_header_color",
      id: "themeTableHeaderColor",
      value: "",
      type: "colorPicker",
    },
    {
      label: "theme_table_body_bg",
      id: "themeTableBodyBg",
      value: "",
      type: "colorPicker",
    },
    // {
    //   label: "列表内容文字",
    //   id: "themeTableBodyColor",
    //   value: "",
    //   type: "colorPicker",
    // },
    {
      label: "theme_table_row_padding",
      id: "tableRowPadding",
      value: "",
      type: "number",
    },
    {
      label: "theme_table_column_padding",
      id: "tableColumnPadding",
      value: "",
      type: "number",
    },
  ];
}
