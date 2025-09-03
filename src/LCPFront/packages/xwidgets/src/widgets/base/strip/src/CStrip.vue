<script setup>
import {
  ref,
  reactive,
  defineProps,
  toRef,
  watch,
  nextTick,
  defineEmits,
  defineExpose,
} from "vue";
import { Hooks } from "@lcp/xrenderer";
import { WidgetRegister } from "@/registers";
import { Definition } from "../Definition.js";
import { ElNotification, ElMessageBox } from "element-plus";

const { WidgetRenderMode } = Hooks;
//属性定义
const props = defineProps(Definition.propsDefinition);
//注册组件
const {
  dndkey,
  refClassName,
  t, //翻译方法
  refVisible,
  renderMode,
  scopedData,
  methods,
  events: {},
} = WidgetRegister.registCommon(Definition, props);

const emits = defineEmits([
  "HandleTrace",
  "HandleTraceAll",
  "RightClick",
  "handleMouseOver",
  "handleSaveStrip",
]);

const refId = toRef(props, "id");

const refWw = toRef(props, "ww");

const refGap = toRef(props, "gap");

const refIsShowLoacation = toRef(props, "isShowLoacation");

const refIsTile = toRef(props, "isTile");

const refHh = toRef(props, "hh");

const refIsShowStripDetail = toRef(props, "isShowStripDetail");

const refMinWidth = toRef(props, "minWidth");

const refIsShowGoldEdge = toRef(props, "isShowGoldEdge");

const refIsOffSetOne = toRef(props, "isOffSetOne");

const refIsCross = toRef(props, "isCross");

const refInteractive = toRef(props, "interactive");

const refIsFrameSelection = toRef(props, "isFrameSelection");

const refIsTrace = toRef(props, "isTrace");

const refIsMultiSelected = toRef(props, "isMultiSelected");

const refIsNew = toRef(props, "isNew");

//判断是新建的基板
const isCreate = ref(false);

const refViewCanvas = ref(null);
//canvas区域内 对应一次鼠标按下 一次弹起
const refIsClick = ref(false);

//基板数据
const refStripMapData = toRef(props, "stripMapData");

//canvas宽度
const canvasWidth = ref(0);
//canvas高度
const canvasHeight = ref(0);
//编码对应的颜色
const defectcodeColor = ref({});
//缩放
const scale = ref(1);
//已选择的图像位置集合
const selectedImgLocs = ref([]);
//上一次操作记录
const lastChangeColors = ref({});
//修改的图片位置编码
const imgLocUpdCodes = ref({});
//开始坐标X
const start_x = ref(0);
//开始坐标y
const start_y = ref(0);
//结束坐标x
const end_x = ref(0);
//结束坐标y
const end_y = ref(0);
//单元格对应的编码集合
const grades = ref([]);

//单元格对应的编码坐标
const cellGrades = ref("");
//基板编号
const stripId = ref("");
const eqpType = ref("");
const modelId = ref("");
const eventName = ref("");
const eventUser = ref("");
const eventTime = ref("");
//基板详情文字
const stripDetMsg = ref({});
//设备编号
const eqpId = ref("");
//行
const row = ref(0);
//列
const column = ref(0);
//块
const block = ref(0);
//定时器 双击的时候取消上一次的操作
const timeoutId = ref("");
//平铺时实际宽度
const realWidth = ref(refWw.value);
//平铺时的实际高度
const realHeight = ref(refHh.value);
//设备坐标、
const locations = ref([]);
//图像坐标
const imgLocations = ref([]);
//当前工序
const currentPass = ref(0);
//选中颜色
const selectedColor = ref("black");
//基板金边坐标
const goldEdge = reactive({ x1: 0, y1: 0, x2: 0, y2: 0 });
//canvas容器
const canvasContainer = ref("");
//拒料原因
const rejectRemark = ref([]);

//计算宽度
const calcWidth = () => {
  const totalColumn = column.value * block.value + block.value - 1;
  const rootDom = document.getElementById(refId.value + "-box");
  if (!rootDom) {
    return;
  }
  const containerWidth = rootDom.offsetWidth;
  const containerHeight = rootDom.offsetHeight;
  const hasScroll = totalColumn * refWw.value > containerWidth;
  const allWidth = containerWidth - (hasScroll ? 17 : 0);
  console.log("allWidth", allWidth);
  const dieWidth =
    +(
      allWidth /
      (totalColumn + 2 + (refIsShowLoacation.value ? 1 : 0))
    ).toFixed(3) - refGap.value;
  realWidth.value = refIsTile.value ? dieWidth : refWw.value;
  realHeight.value = refIsTile.value ? dieWidth : refHh.value;
  const calcWidth = (realWidth.value + refGap.value) * (totalColumn + 2);
  let appwidth =
    !refIsTile.value &&
    refIsShowStripDetail.value &&
    calcWidth < refMinWidth.value
      ? refMinWidth.value
      : calcWidth;
  let appheight = (realHeight.value + refGap.value) * (row.value + 2);

  //如果要显示坐标则高度和宽度要新增一个单元格
  appwidth = refIsShowLoacation.value ? appwidth + realWidth.value : appwidth;
  appheight = refIsShowLoacation.value
    ? appheight + realHeight.value
    : appheight;
  canvasWidth.value = appwidth;
  canvasHeight.value =
    appheight + (refIsShowGoldEdge.value ? realHeight.value : 0);
  rootDom.style.height =
    canvasWidth.value > containerWidth && canvasHeight.value < containerHeight
      ? canvasHeight.value + 20 + "px"
      : "100%";

  rootDom.style.width =
    canvasHeight.value > containerHeight &&
    canvasWidth.value < containerWidth &&
    !refIsTile.value
      ? "max-content"
      : "100%";
  locations.value = [];
  imgLocations.value = [];
};

//记录更改的编码
const recordUpdCode = (loc, code, color) => {
  //记录更改的编码
  if (
    !imgLocUpdCodes.value[loc] ||
    (imgLocUpdCodes.value[loc] && imgLocUpdCodes.value[loc] != code)
  ) {
    imgLocUpdCodes.value[loc] = code;
  }
  //新增 记录上一次修改的颜色
  lastChangeColors.value[loc] = color;
};

//初始化画布 typeObj.type 1表示框选 2表示单击 3表示双击 typeObj.loc表示当前操作的坐标
const initCanvas = (
  typeObj = {
    type: 1,
    loc: { start_x: 0, start_y: 0, end_x: 0, end_y: 0 },
  },
  color = "",
  code = "",
  isSelectAll = false,
  showLoc = ""
) => {
  typeObj = {
    ...typeObj,
    loc: {
      start_x: typeObj.loc.start_x / scale.value,
      start_y: typeObj.loc.start_y / scale.value,
      end_x: typeObj.loc.end_x / scale.value,
      end_y: typeObj.loc.end_y / scale.value,
    },
  };

  grades.value = cellGrades.value ? cellGrades.value?.split(",") : [];
  /**
   * return的项
   * 如果单元格对应的编码不存在
   * 如果分割的编码长度为0
   * 判断编码长度是否和基板总单元格数是否匹配
   */
  if (
    !cellGrades.value ||
    grades.value.length == 0 ||
    grades.value.length != column.value * row.value * block.value
  ) {
    return;
  }
  let totalColumn = column.value * block.value; //总列数 = 列数 * 块数

  clearTimeout(timeoutId.value);
  timeoutId.value = setTimeout(() => {
    calcWidth();
    nextTick(() => {
      if (!refViewCanvas.value) {
        return;
      }
      const canvasCtx = refViewCanvas.value.getContext("2d");
      canvasCtx.clearRect(0, 0, canvasWidth.value, canvasHeight.value); //清除画布
      canvasCtx.font = "italic normal normal 14px cursive";
      //在canvas中的实际位置
      const canvas_start_x =
        typeObj.loc.start_x -
        (refIsShowLoacation.value
          ? (3 / 2) * realWidth.value
          : realWidth.value);

      const canvas_start_y =
        typeObj.loc.start_y -
        (refIsShowLoacation.value
          ? (3 / 2) * realHeight.value
          : realHeight.value);
      const canvas_end_x =
        typeObj.loc.end_x -
        (refIsShowLoacation.value
          ? (3 / 2) * realWidth.value
          : realWidth.value);
      const canvas_end_y =
        typeObj.loc.end_y -
        (refIsShowLoacation.value
          ? (3 / 2) * realHeight.value
          : realHeight.value);
      const minX = Math.ceil(Math.min(canvas_start_x, canvas_end_x));
      const maxX = Math.floor(Math.max(canvas_start_x, canvas_end_x));
      const minY = Math.ceil(Math.min(canvas_start_y, canvas_end_y));
      const maxY = Math.floor(Math.max(canvas_start_y, canvas_end_y));
      const isClick = typeObj.type === 2;
      let lineX = 0;
      let lineY = 0;
      let isShowMutilLocation = ""; //回显多个组件的坐标
      //gap导致的坐标偏移量
      let offsetX = 0;
      let offsetY = 0;
      for (let y = 0; y < row.value; y++) {
        offsetY = y * refGap.value;
        //行
        //绘制每行坐标的数字
        canvasCtx.fillStyle = "#606266";
        canvasCtx.textAlign = "center";
        refIsShowLoacation.value &&
          canvasCtx.fillText(
            refIsOffSetOne.value ? y + 1 : y,
            realWidth.value - 4,
            (y + 2) * realHeight.value + 4 + offsetY
          );
        for (let x = 0; x < totalColumn; x++) {
          offsetX = x * refGap.value;
          //列
          //当前列所在位置之前的基板块数
          let blockGap = Math.floor(x / column.value);
          //绘制每列坐标的数字
          canvasCtx.fillStyle = "#606266";
          canvasCtx.textAlign = "center";
          refIsShowLoacation.value &&
            y == 0 &&
            canvasCtx.fillText(
              refIsOffSetOne.value ? x + 1 : x,
              (x + 2 + blockGap) * realWidth.value + offsetX,
              realHeight.value
            );
          //图片上的x轴坐标 为(列的位置 + 基板块间隔数) * 单元格宽度 + 间隔偏移量
          const currentX = (x + blockGap) * realWidth.value + offsetX;
          //图片上的Y轴坐标
          const currentY = y * realHeight.value + offsetY;
          //默认起点坐标Y轴为高度，X轴为宽度，为了留空白 如果要显示坐标 则要加上一个坐标的宽度
          const gradeX =
            currentX +
            realWidth.value +
            (refIsShowLoacation.value ? realWidth.value / 2 : 0);
          const gradeY =
            currentY +
            realHeight.value +
            (refIsShowLoacation.value ? realHeight.value / 2 : 0);
          //新增设备上的坐标
          locations.value.push(x + "," + y);
          //新增图像上的坐标
          imgLocations.value.push(gradeX + "," + gradeY);
          //获取单元格对应的位置
          let gradeIndex = y * totalColumn + x;
          //判断编码对应的颜色是否存在，存在则替换颜色
          const codeColor =
            defectcodeColor.value[grades.value[gradeIndex]] || "#0x000000";
          //框选的rect框改变背景颜色和边框颜色
          const isSame = isClick || typeObj.type === 3; //单击或双击
          // 是否是当前选中框中的选中元素
          const selectList =
            currentX + realWidth.value > minX &&
            currentX < maxX &&
            currentY < maxY &&
            currentY + realHeight.value > minY;
          const selectSignal =
            currentX < canvas_end_x &&
            currentY < canvas_end_y &&
            currentX + realWidth.value > canvas_end_x &&
            currentY + realHeight.value > canvas_end_y;
          const isCurrentSelects = isSame ? selectSignal : selectList;
          isClick && isCurrentSelects
            ? (isShowMutilLocation = x + "," + y)
            : "";
          const selectImgLoc = gradeX + "," + gradeY;
          //X-out 状态不允许被修改、Nodie在工序1之后也不允许被修改、任何状态也不允许被修改成X-out
          const isCanEdit =
            (+currentPass.value === 1
              ? grades.value[gradeIndex] != "9"
              : grades.value[gradeIndex] != "9" &&
                grades.value[gradeIndex] != "N") && code != "9";
          //选中rect的位置信息
          if (isCurrentSelects || showLoc) {
            if (
              typeObj.type === 3 &&
              selectedImgLocs.value.indexOf(selectImgLoc) > -1
            ) {
              let cancelSelIndex = selectedImgLocs.value.indexOf(selectImgLoc);
              selectedImgLocs.value.splice(cancelSelIndex, 1);
            } else if (
              typeObj.type !== 3 &&
              selectedImgLocs.value.indexOf(selectImgLoc) === -1
            ) {
              ((showLoc && showLoc === x + "," + y) || !showLoc) &&
                selectedImgLocs.value.push(selectImgLoc);
            }
            lineX =
              refIsCross.value && isClick && typeObj.type !== 3 ? gradeX : 0;
            lineY =
              refIsCross.value && isClick && typeObj.type !== 3 ? gradeY : 0;
          }
          const hasSelected =
            selectedImgLocs.value.length > 0 &&
            selectedImgLocs.value.indexOf(selectImgLoc) > -1;
          color &&
            code &&
            isCanEdit &&
            (isSelectAll || hasSelected) &&
            recordUpdCode(selectImgLoc, code, color);
          const isLastSelected = lastChangeColors.value[selectImgLoc];
          //清除rect图形
          canvasCtx.clearRect(
            gradeX,
            gradeY,
            realWidth.value - 2,
            realHeight.value - 2
          );

          canvasCtx.fillStyle =
            hasSelected && color && isCanEdit
              ? color
              : isLastSelected || codeColor; //"#00ff00";

          canvasCtx.fillRect(
            //绘制填充的矩形
            gradeX,
            gradeY,
            realWidth.value - 2,
            realHeight.value - 2
          );
          if (hasSelected && !color) {
            //绘制选中的矩形边框
            canvasCtx.strokeStyle = selectedColor.value;
            canvasCtx.lineWidth = refGap.value;
            canvasCtx.strokeRect(
              gradeX,
              gradeY,
              realWidth.value - 2,
              realHeight.value - 2
            );
          }
        }
      }
      //点击显示坐标
      isShowMutilLocation && emits("HandleTrace", isShowMutilLocation);
      isShowMutilLocation &&
        emits("HandleTraceAll", { curObj: refId, loc: isShowMutilLocation });
      lineX > 0 && lineY > 0 && initCross(canvasCtx, totalColumn, lineX, lineY); //单击并且选中  绘制十字线
      refIsShowGoldEdge.value && drawGoldEdge(canvasCtx); //绘制金边
      refIsShowStripDetail.value && drawStripDetail(canvasCtx); //基板详情信息
      color && code ? (selectedImgLocs.value = []) : ""; //修改颜色后 清除选中的框
    });
  }, 200);
};

//画十字线
const initCross = (canvasCtx, totalCloumn, gradeX, gradeY) => {
  const startX =
    realWidth.value + (refIsShowLoacation.value ? realWidth.value / 2 : 0);
  const startY =
    realHeight.value + (refIsShowLoacation.value ? realHeight.value / 2 : 0);
  canvasCtx.strokeStyle = "blue";
  canvasCtx.lineWidth = 2;
  const locs = [
    {
      startX: startX,
      startY: gradeY + (1 / 2) * realHeight.value,
      endX: gradeX,
      endY: gradeY + (1 / 2) * realHeight.value,
    },
    {
      startX: gradeX + realWidth.value - refGap.value,
      startY: gradeY + (1 / 2) * realHeight.value,
      endX: startX + totalCloumn * realWidth.value - refGap.value,
      endY: gradeY + (1 / 2) * realHeight.value,
    },
    {
      startX: gradeX + (1 / 2) * realWidth.value,
      startY: startY,
      endX: gradeX + (1 / 2) * realWidth.value,
      endY: gradeY,
    },
    {
      startX: gradeX + (1 / 2) * realWidth.value,
      startY: gradeY + realHeight.value - refGap.value,
      endX: gradeX + (1 / 2) * realWidth.value,
      endY: row.value * realHeight.value + startY - refGap.value,
    },
  ];
  locs.forEach((v) => {
    canvasCtx.beginPath();
    canvasCtx.moveTo(v.startX, v.startY);
    canvasCtx.lineTo(v.endX, v.endY);
    canvasCtx.stroke();
    canvasCtx.closePath();
  });
};

//画基板金边
const drawGoldEdge = (canvasCtx) => {
  goldEdge.x1 = realWidth.value * (refIsShowLoacation.value ? 1 : 1 / 2);
  goldEdge.x2 =
    goldEdge.x1 +
    realWidth.value * (column.value * block.value + block.value) +
    column.value * refGap.value;
  goldEdge.y1 =
    canvasHeight.value -
    (refIsShowGoldEdge ? (3 / 2) * realHeight.value : realHeight.value / 2);
  goldEdge.y2 = goldEdge.y1;
  canvasCtx.beginPath();
  canvasCtx.moveTo(goldEdge.x1, goldEdge.y1);
  canvasCtx.lineTo(goldEdge.x2, goldEdge.y2);
  canvasCtx.closePath();
  canvasCtx.strokeStyle = "#ffd700";
  canvasCtx.lineWidth = 5;
  canvasCtx.stroke();
};

//获取基板详情
const drawStripDetail = (canvasCtx) => {
  let detailContent = `STRIPID:${stripId.value} EQP:${eqpId.value} MODEL:${modelId.value} EQPTYPE:${eqpType.value} ROW:${row.value} COLUMN:${column.value} EVENT_USER:${eventUser.value} EVENT_NAME:${eventName.value} EVENT_TIME:${eventTime.value}`;
  stripDetMsg.value = {
    content: detailContent,
    x: realWidth.value * (refIsShowLoacation.value ? 2 : 1),
    y:
      canvasHeight.value -
      (refIsShowGoldEdge.value ? realHeight.value : realHeight.value / 2),
  };
  // 基板详情信息
  canvasCtx.textAlign = "left";
  canvasCtx.fillStyle = "rgb(96, 98, 102)";
  canvasCtx.fillText(
    stripDetMsg.value.content,
    stripDetMsg.value.x - realWidth.value / 2,
    stripDetMsg.value.y + realHeight.value / 2
  );
};

//还原
const configRestore = () => {
  scale.value = 1;
  selectedImgLocs.value = [];
  lastChangeColors.value = {};
  imgLocUpdCodes.value = {};
  start_x.value = 0;
  start_y.value = 0;
  end_x.value = 0;
  end_y.value = 0;
  initCanvas();
};

//修改
const ConfigUpdate = (args) => {
  const code = args.args.code;
  const updateObj = { locArr: [], indexArr: [] };
  //任何状态修改成坏品(Nodie,X-out,R) 都需要记录CELL_GRADES数组下标
  if (["N", "9", "R"].includes(code)) {
    selectedImgLocs.value.map((img) => {
      let gradeIndex = imgLocations.value.indexOf(img);
      updateObj.indexArr.push(gradeIndex);
      updateObj.locArr.push(locations.value[gradeIndex]);
    });
    //为兼容老版本，保留原先插入STRIP_ALARM_HIST的业务逻辑
    if (code == "R") {
      //OP手动坏品的时候插入报警数据
      //将Reject的基板块位置传给父组件
      emits("HandleManualAlarmList", updateObj.locArr);
    }
    //将坏品（NoDie,X-out,R）的CELL_GRADES数组下标传给父组件
    emits("HandleGradeIndexArr", updateObj.indexArr);
  }
  if (selectedImgLocs.value.length == 0) {
    //未选择基板块
    ElNotification({
      title: "Warning",
      message: t("alert_strip_view_multi_02"),
      type: "warning",
    });
  }
  // (await this.disabledEditTip(this.selectedImgLocs, code)) &&
  initCanvas(undefined, defectcodeColor.value[code], code);
};

//修改全部
const ConfigUpdateAll = (args) => {
  const code = args.args.code;
  imgLocUpdCodes.value = {};
  lastChangeColors.value = {};
  let updColor = defectcodeColor.value[code];
  // (await this.disabledEditTip([], code, true)) &&
  initCanvas(undefined, updColor, code, true);
};

//校验是否满足保存条件（newVal: 修改后的值， oldVal: 修改前的值， isNew: 是否新生成的基板）
const configSaveVaild = (newVal, oldVal, isNew) => {
  let validObj = { flag: true, msg: "" };
  return new Promise((resolve) => {
    if (isNew) {
      let p = new Promise((resolve) => {
        ElMessageBox.confirm(t("alert_strip_edit_x_001"), "Warning", {
          confirmButtonText: "确认",
          cancelButtonText: "取消",
          type: "warning",
        })
          .then(() => {
            validObj.flag = true;
            resolve(validObj);
          })
          .catch(() => {
            validObj.flag = false;
            validObj.msg = "已取消";
            resolve(validObj);
          });
      });
      resolve(p);
    } else {
      if (!newVal || newVal == oldVal) {
        validObj.flag = false;
        validObj.msg = "未做修改！";
      } else {
        validObj.flag = true;
      }
      resolve(validObj);
    }
  });
};

//保存
const ConfigSave = () => {
  let modifiedCodes = [];
  let modifiedGradeStr = undefined;
  //循环图像位置重新组合cellgrades字符串并返回父组件
  for (let i = 0; i < imgLocations.value.length; i++) {
    let loc = imgLocations.value[i];
    let updCode = imgLocUpdCodes.value[loc];
    modifiedCodes.push(updCode || grades.value[i]);
  }
  modifiedGradeStr = modifiedCodes.join(",");
  configSaveVaild(modifiedGradeStr, cellGrades.value, isCreate.value).then(
    (res) => {
      if (!res.flag) {
        ElNotification({
          title: "Warning",
          message: res.msg,
          type: "warning",
        });
        return;
      }
      console.log("需要保存的数据", modifiedGradeStr);
      emits("handleSaveStrip", modifiedGradeStr);
    }
  );
  return modifiedGradeStr;
};

//鼠标右键点击取消单元格选中状态
const rightClick = () => {
  if (!refInteractive) {
    return;
  }
  configRestore();
  emits("RightClick");
};

//获取dom位置
const getDomRect = (id) => {
  return document.getElementById(id).getBoundingClientRect();
};

//双击 当前选中的元素进行取消操作
const dblClick = (event) => {
  if (!refInteractive) return;
  const canvas = getDomRect(refId.value);
  end_x.value = event.clientX - canvas.left;
  end_y.value = event.clientY - canvas.top;
  initCanvas({
    type: 3,
    loc: {
      start_x: end_x.value,
      start_y: end_y.value,
      end_x: end_x.value,
      end_y: end_y.value,
    },
  });
};
//鼠标左键按下
const handlemouseDown = (event) => {
  if (!refInteractive.value) return;
  if (renderMode.value == WidgetRenderMode.mode.design) {
    return;
  }
  refIsClick.value = true;
  const canvas = getDomRect(refId.value);
  canvasContainer.value = document.getElementById(refId.value + "-container"); //这里绑定事件不能是canvas canvas是动态的 一直在渲染
  start_x.value = event.clientX - canvas.left;
  start_y.value = event.clientY - canvas.top;
  canvasContainer.value.onmousemove = (event) => {
    if (!refIsFrameSelection.value) {
      return;
    }
    let end_x = event.clientX - canvas.left;
    let end_y = event.clientY - canvas.top;
    const width = Math.abs(start_x.value / scale.value - end_x / scale.value);
    const height = Math.abs(start_y.value / scale.value - end_y / scale.value);
    let divElement = document.getElementById("rectangularStrip");

    divElement.style.display = "block";
    divElement.className = "rectangularStrip";
    divElement.style.width = width + "px";
    divElement.style.height = height + "px";
    divElement.style.left = Math.min(start_x.value, end_x) / scale.value + "px";
    divElement.style.top = Math.min(start_y.value, end_y) / scale.value + "px";
  };
  document.onmouseup = (event) => {
    if (!refIsClick.value) {
      // 是为了防止从canvas区域外按下鼠标移入到区域内 从而触发键盘弹起事件 从而会选中部分区域的问题
      return;
    }
    refIsClick.value = false;

    canvasContainer.value ? (canvasContainer.value.onmousemove = null) : ""; //禁用鼠标移动时间
    let divElement = document.getElementById("rectangularStrip"); //移动样式清空
    divElement.style.display = "none";
    const isCanvasParent =
      event.target.id === refId.value + "-container" ||
      event.target.parentNode.id === refId.value + "-container";
    if (!isCanvasParent) {
      return;
    }
    if (event.button === 2) {
      // 点击了右键
      rightClick();
      return;
    }
    end_x.value = event.clientX - canvas.left;
    end_y.value = event.clientY - canvas.top;
    const isClick =
      Math.abs(start_x.value - end_x.value) <= 5 &&
      Math.abs(start_y.value - end_y.value) < 5;
    const loc = isClick
      ? {
          start_x: end_x.value,
          start_y: end_y.value,
          end_x: end_x.value,
          end_y: end_y.value,
        }
      : {
          start_x: start_x.value,
          start_y: start_y.value,
          end_x: end_x.value,
          end_y: end_y.value,
        };
    if (
      (isClick && !refIsTrace.value) ||
      (!isClick && !refIsFrameSelection.value)
    ) {
      //点击时候  不支持框选 就return
      return;
    }
    if (isClick && !refIsMultiSelected.value) {
      selectedImgLocs.value = [];
      lastChangeColors.value = {};
      imgLocUpdCodes.value = {};
    }
    initCanvas({ type: isClick ? 2 : 1, loc });
  };
};
//新的鼠标移上去
const mousemove = (event) => {
  if (!refInteractive.value) {
    return;
  }
  const x =
    event.offsetX -
    (refIsShowLoacation.value ? (3 / 2) * realWidth.value : realWidth.value);
  const y =
    event.offsetY -
    (refIsShowLoacation.value ? (3 / 2) * realHeight.value : realHeight.value);
  const cloumn = column.value * block.value + block.value - 1;
  const rejectDom = document.getElementById("reject-reason");
  const block_x_arr = []; // 当有多列的时候  要排除移动到block的位置
  const currentX = Math.floor(x / (realWidth.value + refGap.value));
  // 计算出X轴的坐标减去this.block之后 实际的有多个纵坐标的标识
  const currentBlock = Math.floor(currentX / column.value);
  const currentY = Math.floor(y / (realHeight.value + refGap.value));
  for (let i = 1; i < block.value; i++) {
    block_x_arr.push((column.value + 1) * i - 1);
  }

  if (
    x < 0 ||
    y < 0 ||
    y > row.value * (realHeight.value + refGap.value) ||
    x > cloumn * (realWidth.value + refGap.value) ||
    block_x_arr.includes(currentX)
  ) {
    // 鼠标的位置在canvas之外
    rejectDom.style.display = "none";
    return;
  }
  const real_x = `${
    currentX >= column.value * currentBlock ? currentX - currentBlock : currentX
  }`;
  const rejectObj =
    rejectRemark.value.find((v) => v.loc === `${real_x},${currentY}`) || {};
  const index = locations.value.indexOf(`${real_x},${currentY}`);
  // 拒料原因的展示，只有'R','N','9'这3种状态才展示
  if (
    imgLocUpdCodes.value.hasOwnProperty(imgLocations.value[index]) &&
    !["R", "N", "9"].includes(imgLocations.value[index])
  ) {
    return;
  }
  rejectDom.style.left = event.offsetX + 5 + "px";
  rejectDom.style.top = event.offsetY + 5 + "px";
  const isShowRejectReason =
    rejectObj.ITEM_TYPE === "DefectCode" && rejectObj.ITEM_REMARK;
  rejectDom.innerHTML = isShowRejectReason ? rejectObj.ITEM_REMARK : "";
  rejectDom.style.display = isShowRejectReason ? "block" : "none";
  emits("handleMouseOver", `${real_x},${currentY}`);
};

//根据index的位置计算出对应的坐标或是根据宽度计算出每个点对应的坐标
const calcLoc = (equation = "", realWidth = "") => {
  let x, y;
  let locs = {};
  for (let i = 0; i < row.value; i++) {
    for (let j = 0; j < column.value; j++) {
      if (realWidth) {
        const blockGap = Math.floor(j / column.value);
        const currentX = (j + blockGap) * realWidth;
        const currentY = i * realWidth;
        const gradeX =
          currentX + realWidth + (refIsShowLoacation.value ? realWidth / 2 : 0);
        const gradeY =
          currentY + realWidth + (refIsShowLoacation.value ? realWidth / 2 : 0);
        locs[j + "," + i] = gradeX + "," + gradeY;
      } else if (i * column.value * block.value + j === equation) {
        x = j;
        y = i;
        break;
      }
    }
  }
  return realWidth ? locs : [x, y];
};

//设置已选择的单元格
const ShowBin = (val) => {
  initCanvas(undefined, "", "", false, val);
};

//滚动事件
const wheelEvent = (event) => {
  const step = event.deltaY > 0 ? -0.1 : 0.1;
  if (event.ctrlKey && scale.value + step >= 0.1 && scale.value + step <= 10) {
    event.preventDefault();
    //ctrl+滚轮缩放
    scale.value += step;
    realWidth.value = realWidth.value * scale.value;
    realHeight.value = realHeight.value * scale.value;
  }
};

//后续需要优化 监听scopeData数据的变化 (拼json页面时会用到)
watch(
  () => scopedData.value.stripMapData,
  (newVal) => {
    if (!newVal?.cellGrades || newVal?.row === 0 || newVal?.column === 0) {
      // 避免重新渲染时候 不需要重新加载canvas时候  要清掉原来的canvas
      refViewCanvas.value ? (canvasWidth.value = 0) : "";
      return;
    }
    for (let key in newVal) {
      switch (key) {
        case "stripid":
          stripId.value = newVal[key];
          break;
        case "eqpType":
          eqpType.value = newVal[key];
          break;
        case "modelId":
          modelId.value = newVal[key];
          break;
        case "eqpId":
          eqpId.value = newVal[key];
          break;
        case "cellGrades":
          cellGrades.value = newVal[key];
          break;
        case "row":
          row.value = newVal[key];
          break;
        case "column":
          column.value = newVal[key];
          break;
        case "block":
          block.value = newVal[key];
          break;
        case "eventName":
          eventName.value = newVal[key];
          break;
        case "eventUser":
          eventUser.value = newVal[key];
          break;
        case "eventTime":
          eventTime.value = newVal[key];
          break;
        case "colormapping":
          for (let childKey in newVal[key]) {
            defectcodeColor.value[childKey] =
              "#" + newVal?.colormapping[childKey];
          }
          break;
      }
    }
    rejectRemark.value = (newVal.rejectRemark || []).map((m) => {
      return { ...m, loc: calcLoc(m.ITEM_INDEX).join(",") };
    });
    configRestore();
  },
  { deep: true }
);

//监听基板数据变化
watch(
  refStripMapData,
  (newVal) => {
    if (!newVal?.cellGrades || newVal?.row === 0 || newVal?.column === 0) {
      // 避免重新渲染时候 不需要重新加载canvas时候  要清掉原来的canvas
      refViewCanvas.value ? (canvasWidth.value = 0) : "";
      return;
    }
    for (let key in newVal) {
      switch (key) {
        case "stripid":
          stripId.value = newVal[key];
          break;
        case "eqpType":
          eqpType.value = newVal[key];
          break;
        case "modelId":
          modelId.value = newVal[key];
          break;
        case "eqpId":
          eqpId.value = newVal[key];
          break;
        case "cellGrades":
          cellGrades.value = newVal[key];
          break;
        case "row":
          row.value = newVal[key];
          break;
        case "column":
          column.value = newVal[key];
          break;
        case "block":
          block.value = newVal[key];
          break;
        case "eventName":
          eventName.value = newVal[key];
          break;
        case "eventUser":
          eventUser.value = newVal[key];
          break;
        case "eventTime":
          eventTime.value = newVal[key];
          break;
        case "colormapping":
          for (let childKey in newVal[key]) {
            defectcodeColor.value[childKey] =
              "#" + newVal?.colormapping[childKey];
          }
          break;
      }
    }
    rejectRemark.value = (newVal.rejectRemark || []).map((m) => {
      return { ...m, loc: calcLoc(m.ITEM_INDEX).join(",") };
    });
    configRestore();
  },
  {
    deep: true,
    immediate: true,
  }
);
watch(refIsTile, () => {
  configRestore();
});
//监听是否是新基板 数据变化
watch(
  () => scopedData.value.isNew,
  (newval) => {
    isCreate.value = newval || refIsNew.value;
  },
  { deep: true }
);

defineExpose({
  ...methods,
  /**
   * 修改基本块
   */
  ConfigUpdate,
  /**
   * 还原功能
   */
  configRestore,
  /**
   * 修改全部
   */
  ConfigUpdateAll,
  /**
   * 保存
   */
  ConfigSave,
  /**
   * 设置已选择的单元格
   */
  ShowBin,
});
</script>

<template>
  <div
    :class="['c-strip-box', 'dnd-widget', 'dnd-common', refClassName]"
    :id="refId + '-box'"
    @wheel="wheelEvent"
    :data-dnd-key="dndKey"
    :data-style-key="dndKey"
    v-show="refVisible"
  >
    <div
      :id="refId + '-container'"
      :key="refId"
      class="strip-container"
      :style="{ transform: `scale(${scale})` }"
    >
      <canvas
        ref="refViewCanvas"
        :id="refId"
        :key="refId"
        :width="canvasWidth"
        :height="canvasHeight"
        @contextmenu.prevent
        @click.right="rightClick"
        @dblclick="dblClick"
        @mousedown="handlemouseDown"
        @mousemove="mousemove"
        style="background-color: rgb(204, 204, 204)"
      ></canvas>
      <div id="rectangularStrip"></div>
      <div id="reject-reason" class="reject-reason"></div>
    </div>
  </div>
</template>
