const htmlTags = ['div','p','h1','h2','h3','h4','h5','h6','article','aside','code','footer','header','section']
const positionTypes = ['x_position_static','x_position_relative','x_position_fixed','x_position_absolute','x_position_sticky']
const displayTypes = ['x_display_block','x_display_inlineBlock','x_display_inline','x_display_flex']
const paddingClass = ['x_c_gap_base','x_c_gap_xs','x_c_gap_sm','x_c_gap_md','x_c_gap_lg','x_c_gap_none']
const flexWraps = ['x_flex_wrap_nowrap','x_flex_wrap_wrap','x_flex_wrap_wrapReverse']
const units = ['px','%','em','vh','vw']
const overflows = ['x_overflow_visible','x_overflow_hidden','x_overflow_scroll','x_overflow_auto']
const wOrHSetting = [
    {label:'x_w_or_h_fixed',value:'300px'},
    {label:'x_w_or_h_fit',value:undefined},
]
const stickyLocs = [
    {label:'x_sticky_top',value:'0px auto auto'},
    {label:'x_sticky_bottom',value:'auto auto 0px'},
    {label:'x_sticky_auto',value:'0px auto'},
]
const internalAlignment = [
    {icon:'fa fa-align-left',value:'left',title:'left'},
    {icon:'fa fa-align-center',value:'center',title:'center'},
    {icon:'fa fa-align-right',value:'right',title:'right'},
    {icon:'fa fa-align-justify',value:'justify',title:'justify'},
]
const gridGaps = ['x_grid_gap_none','x_grid_gap_xs','x_grid_gap_sm','x_grid_gap_base','x_grid_gap_md','x_grid_gap_lg']
const gridAligns = ['x_grid_align_left','x_grid_align_center','x_grid_align_right','x_grid_align_between']
const gridVAligns = ['x_grid_v_align_top','x_grid_v_align_middle','x_grid_v_align_bottom','x_grid_v_align_baseline']
const grid2DAligns = ['x_grid_align_left','x_grid_align_center','x_grid_align_right','x_grid_v_align_auto']
const grid2DVAligns = ['x_grid_v_align_top','x_grid_v_align_middle','x_grid_v_align_bottom','x_grid_v_align_auto']
const grids = [1,2,3,4,5,6,7,8,9,10,11,12]
const marginClass = ['x_margin_left','x_margin_center','x_margin_right']
const tabsMode=['x_tab_line','x_tab_card','x_tab_radio','x_tab_vertical','x_tab_chrome','x_tab_simple','x_tab_strong','x_tab_tiled','x_tab_sidebar']
const borderSizes = [
    {label:"border_none",value:"0px !important"},
    {label:"border_normal",value:"1px !important"},
    {label:"border_middle",value:"2px !important"},
    {label:"border_weight",value:"4px !important"},
]
const borderStyles=[
    {label:"border_style_none",value:"none !important"},
    {label:"border_style_solid",value:'solid !important'},
    {label:"border_style_dashed",value:'dashed !important'},
    {label:"border_style_dottled",value:'dotted !important'}
]
const borderRadius=[
    {label:"border_radius_none",value:'0px'},
    {label:"border_radius_2",value:"2px"},
    {label:"border_radius_4",value:"4px"},
    {label:"border_radius_6",value:"6px"},
    {label:"border_radius_8",value:"8px"},
    {label:"border_radius_10",value:"10px"},
    {label:"border_radius_50",value:"50%"}
]
const marginList = [
    {label:"margin_none",value:'0px'},
    {label:"margin_auto",value:"auto"},
    {label:"margin_es",value:"2px"},
    {label:"margin_xs",value:"4px"},
    {label:"margin_sm",value:"6px"},
    {label:"margin_normal",value:"8px"},
    {label:"margin_middle",value:"10px"},
    {label:"margin_large",value:"12px"},
    {label:"margin_max",value:"14px"},
    {label:"margin_extra",value:"16px"},
    // {label:"margin_size_1",value:"2px"},
    // {label:"margin_size_2",value:"4px"},
    // {label:"margin_size_3",value:"6px"},
    // {label:"margin_size_4",value:"8px"},
    // {label:"margin_size_5",value:"10px"},
    // {label:"margin_size_6",value:"12px"},
    // {label:"margin_size_7",value:"14px"},
    // {label:"margin_size_8",value:"16px"},
    {label:"margin_size_9",value:"18px"},
    {label:"margin_size_10",value:"20px"},
    {label:"margin_size_11",value:"22px"},
    {label:"margin_size_12",value:"24px"},
    {label:"margin_size_13",value:"26px"},
    {label:"margin_size_14",value:"28px"},
    {label:"margin_size_15",value:"30px"},
    {label:"margin_size_16",value:"32px"},
    {label:"margin_size_17",value:"34px"},
    {label:"margin_size_18",value:"36px"},
    {label:"margin_size_19",value:"38px"},
    {label:"margin_size_20",value:"40px"},
    {label:"margin_size_21",value:"42px"},
    {label:"margin_size_22",value:"44px"},
    {label:"margin_size_23",value:"46px"},
    {label:"margin_size_24",value:"48px"},
    {label:"margin_size_25",value:"50px"},
    {label:"margin_size_26",value:"52px"},
    {label:"margin_size_27",value:"54px"},
    {label:"margin_size_28",value:"56px"},
    {label:"margin_size_29",value:"58px"},
    {label:"margin_size_30",value:"60px"},
    {label:"margin_size_31",value:"62px"},
    {label:"margin_size_32",value:"64px"},
    {label:"margin_size_33",value:"66px"},
    {label:"margin_size_34",value:"68px"},
    {label:"margin_size_35",value:"70px"},
    {label:"margin_size_36",value:"72px"},
    {label:"margin_size_37",value:"74px"},
    {label:"margin_size_38",value:"76px"},
    {label:"margin_size_39",value:"78px"},
    {label:"margin_size_40",value:"80px"},
    {label:"margin_size_41",value:"82px"},
    {label:"margin_size_42",value:"84px"},
    {label:"margin_size_43",value:"86px"},
    {label:"margin_size_44",value:"88px"},
    {label:"margin_size_45",value:"90px"},
    {label:"margin_size_46",value:"92px"},
    {label:"margin_size_47",value:"94px"},
    {label:"margin_size_48",value:"96px"},
    {label:"margin_size_49",value:"98px"},
    {label:"margin_size_50",value:"100px"}
]
const shadowList = [
    {label:"shadow_none",value:"0px 0px 0px 0px transparent"},
    {label:"shadow_sm",value:"0px 1px 2px 0px rgba(0,0,0,.05)"},
    {label:"shadow_normal",value:"0px 1px 3px 0px rgba(0,0,0,.1),0px 1px 2px 0px rgba(0,0,0,.06)"},
    {label:"shadow_md",value:"0px 4px 1px 0px rgba(0,0,0,.1),0px 2px 4px -1px rgba(0,0,0,.06)"},
    {label:"shadow_lg",value:"0px 10px 15px -3px rgba(0,0,0,.1),0px 4px 6px -2px rgba(0,0,0,.05)"},
    {label:"shadow_xl",value:"0px 20px 25px -5px rgba(0,0,0,.1),0px 10px 10px -5px rgba(0,0,0,.04)"},
    {label:"shadow_2xl",value:"0px 25px 50px -12px rgba(0,0,0,.25)"},
]
export {
    htmlTags,
    positionTypes,
    displayTypes,
    paddingClass,
    flexWraps,
    units,
    overflows,
    wOrHSetting,
    stickyLocs,
    internalAlignment,
    gridGaps,
    gridAligns,
    gridVAligns,
    grids,
    grid2DAligns,
    grid2DVAligns,
    marginClass,
    tabsMode,
    borderSizes,
    borderStyles,
    borderRadius,
    marginList,
    shadowList
}