<script>
import { Hooks } from "@lcp/xrenderer";
const { WidgetRenderMode } = Hooks;
export default {};
</script>
<script setup>
import { toRef, ref, defineEmits, watch, defineExpose, nextTick } from "vue";
import { cloneDeep, isString } from "lodash-es";

// import { Hooks } from "@lcp/xrenderer";
// import { WidgetRegister } from "@/registers";
// import { Definition } from "../Definition.js";
import CrossPoint from "./widgets/CrossPoint";
import Multipoint from "./widgets/Multipoint";
import Util from "./widgets/Util";
import Die from "./widgets/Die";
import Ruler from "./widgets/Ruler";

//const { Api } = Hooks;

//单元格宽高和边框
const DIE_WIDTH = ref(10);
const DIE_HEIGHT = ref(10);
const DIE_BORDER_WIDTH = ref(1);
const DIE_GOOD_COLOR = ref("#00cc00");
const DIE_BAD_COLOR = ref("#ff0000");
const DIE_MARK_COLOR = ref("#ffff00");
const calculateWaferData = ref([]);
//属性定义
const props = defineProps({
  renderMode: {
    type: String,
    required: false,
    default: () => WidgetRenderMode.mode.run, // run | design _ WidgetRenderMode.mode.design | WidgetRenderMode.mode.run
  },
  id: {
    type: String,
    default: "waferMap",
  },
  isTrace: Boolean, //是否显示Die白块
  isCross: Boolean, //是否显示十字架
  isEdit: Boolean, //是否启用编辑功能
  isMultiple: Boolean, //是否启用多选
  waferMapData: {
    type: Object,
    default: {},
  },
  isNotch: {
    type: Boolean,
    default: () => true,
  }, //是否显示wafer缺口
  waferAngle: {
    type: Number,
    default: 0,
  },// wafer旋转角度
  isShowRuler:{
    type: Boolean,
    default: true
  },// 是否展示标尺
  rulerIsRotate: {
    type: Boolean,
    default: false,
  },// 标尺是否跟着wafer图旋转
  orignalPointIsRotate: {
    type: Boolean,
    default: false,
  },// 起始点(0,0)是否跟着wafer图旋转  
  isMove: Boolean, // 当前闪烁的die是否需要展示在可视化区域内
  orignalAngel: {
    type: Number,
    default: 2,
  }, // die作业的起始角度  1左上角  2 左下脚  3 右上角 4 右下角  0 圆的圆心
  isFrameSelection: Boolean, //是否框选
  selectDies: {
    // 多选时候，选中的die
    type: Array,
    default: () => [],
  },
});
// //注册组件
// const {
//   dndKey,
//   t, //翻译方法
//   refDisabled,
//   refVisible,
//   scopedData,
//   refName,
//   refLabel,
//   refRules,
//   refReadonly,
//   methods,
//   events: { change: changeHandler },
// } = WidgetRegister.registCommon(Definition, props);

const emits = defineEmits([
  "dieclick",
  "rightClick",
  "dbClick",
  "frameSelect",
  "handleRotateOutShow",
]);

// //数据源
// const refDataSource = toRef(props, "dataSource");
// //配置数据源(获取被选中的节点数据)
// const {
//   data,
//   loading,
//   methods: { forceRefresh },
// } = Api.useApi(refDataSource, scopedData, {
//   defaultDefaultValue: {},
// });
//组件中的ref对象
const refWafer = ref(null);
const refInteractive = ref(null);
const refRuler = ref(null);
const refNotchTriangle = ref(null);

const refId = toRef(props, "id");

const refIsShowRuler = toRef(props, "isShowRuler");

const refIsNotch = toRef(props, "isNotch");

const refRulerIsRotate = toRef(props, "rulerIsRotate");

const refOrignalPointIsRotate = toRef(props, "orignalPointIsRotate");

const refIsTrace = toRef(props, "isTrace");

const refIsCross = toRef(props, "isCross");

const refOrignalAngel = toRef(props, "orignalAngel");

const refIsMultiple = toRef(props, "isMultiple");

const refIsEdit = toRef(props, "isEdit");

const refIsFrameSelection = toRef(props, "isFrameSelection");

const refWaferMapData = toRef(props, "waferMapData");

const refIsMove = toRef(props, "isMove");

const refWaferAngle = toRef(props, "waferAngle");

const renderMode = toRef(props, "renderMode");

//xy轴正方向所在象限（标尺固定位置：1左下角 2右下角 3右上角 4左上角）
const rulerQuadrant = ref(null);

//canvas宽高
const CVS_WIDTH = ref(0);
const CVS_HEIGHT = ref(0);

//CVS父级盒子宽度高度
const CVS_PARENT_WIDTH = ref(0);
const CVS_PARENT_HEIGHT = ref(0);
//角度
const ROTATE = ref(0);
// ruler标尺超出占的格数 4格是标尺格数 2格是空白格子,
const ruler_range = 6;

//wafer的实际宽高
const WAFER_WIDTH = ref(0);
const WAFER_HEIGHT = ref(0);

//判断是不是框选中 用来标记mouseup事件和点击事件
const isFrameMoving = ref(false);

//wafer列数
const column = ref(0);
//wafer行数
const row = ref(0);
//缺口默认值
const fnloc = ref(0);
//多选的点十字中心集合,
const multipleDiesPos = ref([]);
//提示框
const TIP_X = ref(0); //提示框的横坐标
const TIP_Y = ref(0); //提示框的纵坐标
const TIP_TEXT = ref(""); //提示的文本内容
const TIP_VISIABLE = ref(false); //默认提示框的显示状态

//
const sourceText = ref("");
//
const goodBin = ref();
//
const markBin = ref();
//
const nullBin = ref(["."]);
//缩放比例
const scale = ref(1);

//偏移量
const translate = ref(0);

//判断DIE是否为wafer缺口所在位置
const isNotchOption = (ctx, rw, co) => {
  const realNotchPoint = { isNotch: false, notchX: null, notchY: null };
  const notchPointX = ctx.canvas.width / 2 / DIE_WIDTH.value;
  const notchPointY = ctx.canvas.height / 2 / DIE_HEIGHT.value;
  switch (fnloc.value) {
    case 0:
      realNotchPoint.isNotch =
        co === parseInt(notchPointX) && rw === row.value - 1;
      realNotchPoint.notchX = notchPointX * DIE_WIDTH.value;
      realNotchPoint.notchY = (row.value - 1) * DIE_HEIGHT.value;
      break;
    case 90:
      realNotchPoint.isNotch = co === 0 && rw === parseInt(notchPointY);
      realNotchPoint.notchX = 0;
      realNotchPoint.notchY = notchPointY * DIE_HEIGHT.value;
      break;
    case 180:
      realNotchPoint.isNotch = co === parseInt(notchPointX) && rw === 0;
      realNotchPoint.notchX = notchPointX * DIE_WIDTH.value;
      realNotchPoint.notchY = 0;
      break;
    case 270:
      realNotchPoint.isNotch =
        co === column.value - 1 && rw === parseInt(notchPointY);
      realNotchPoint.notchX = (column.value - 1) * DIE_WIDTH.value;
      realNotchPoint.notchY = notchPointY * DIE_HEIGHT.value;
      break;
  }
  return realNotchPoint;
}

//绘制wafer的缺口
const drawNotchTriangle = (ctx, x, y, width, height) => {
  //获取Wafer缺口画布
  const startNotchPoint = { notchX: 0, notchY: 0 };
  const cvsNotchTriangle = refNotchTriangle.value;
  const ctxNotchTriangle = cvsNotchTriangle.getContext("2d");

  cvsNotchTriangle.width = width;
  cvsNotchTriangle.height = height;
  ctxNotchTriangle.beginPath();

  //绘制三角形
  switch (fnloc.value) {
    case 0:
      ctxNotchTriangle.moveTo(
        startNotchPoint.notchX + width / 2,
        startNotchPoint.notchY
      ); // 起点坐标
      ctxNotchTriangle.lineTo(
        startNotchPoint.notchX,
        startNotchPoint.notchY + height
      ); // 第一个点坐标
      ctxNotchTriangle.lineTo(
        startNotchPoint.notchX + width,
        startNotchPoint.notchY + height
      ); // 第二个点坐标
      break;
    case 90:
      ctxNotchTriangle.moveTo(
        startNotchPoint.notchX + width,
        startNotchPoint.notchY + height / 2
      ); // 起点坐标
      ctxNotchTriangle.lineTo(
        startNotchPoint.notchX,
        startNotchPoint.notchY
      ); // 第一个点坐标
      ctxNotchTriangle.lineTo(
        startNotchPoint.notchX,
        startNotchPoint.notchY + height
      ); // 第二个点坐标
      break;
    case 180:
      ctxNotchTriangle.moveTo(
        startNotchPoint.notchX + width / 2,
        startNotchPoint.notchY + height
      ); // 起点坐标
      ctxNotchTriangle.lineTo(
        startNotchPoint.notchX + width,
        startNotchPoint.notchY
      ); // 第一个点坐标
      ctxNotchTriangle.lineTo(
        startNotchPoint.notchX,
        startNotchPoint.notchY
      ); // 第二个点坐标
      break;
    case 270:
      ctxNotchTriangle.moveTo(
        startNotchPoint.notchX,
        startNotchPoint.notchY + height / 2
      ); // 起点坐标
      ctxNotchTriangle.lineTo(
        startNotchPoint.notchX + width,
        startNotchPoint.notchY
      ); // 第一个点坐标
      ctxNotchTriangle.lineTo(
        startNotchPoint.notchX + width,
        startNotchPoint.notchY + height
      ); // 第二个点坐标
      break;
  }

  ctxNotchTriangle.closePath(); // 连接起点和最后一个点

  ctxNotchTriangle.fillStyle = "red";
  ctxNotchTriangle.fill(); // 填充颜色

  ctxNotchTriangle.strokeStyle = "black";
  ctxNotchTriangle.lineWidth = 1;
  ctxNotchTriangle.stroke(); // 绘制边框

  // 将图像绘制到新的HTMLImageElement对象中
  const image = new Image();
  image.src = ctxNotchTriangle.canvas.toDataURL(); // 使用toDataURL获取图像源

  // 将绘制的图像源绘制到原始画布上
  switch (fnloc.value) {
    case 0:
      ctx.drawImage(cvsNotchTriangle, x - width / 2, y);
      break;
    case 90:
      ctx.drawImage(cvsNotchTriangle, x, y);
      break;
    case 180:
      ctx.drawImage(cvsNotchTriangle, x - width / 2, y);
      break;
    case 270:
      ctx.drawImage(cvsNotchTriangle, x, y);
      break;
  }

  // 清除矩形
  ctxNotchTriangle.clearRect(0, 0, width, height);
}

//判断是否点击越界
const isOutOfWaferArea = (pointPos) => {
  return pointPos.x >= WAFER_WIDTH.value || pointPos.y >= WAFER_HEIGHT.value;
};

//转换坐标轴的坐标
const transformLoc = (dieLoc) => {
  //direction 0 原点 1左上 2 左下 3 右上 4 右下
  const directionArr = [1,2,4,3]
  const target = refIsShowRuler.value? refOrignalAngel.value : 1
  const nextCount = ROTATE.value/90>4?ROTATE.value%360/90:ROTATE.value/90
  const next = Ruler.getNextItem(directionArr,target,nextCount)
  const directionHandled = (refRulerIsRotate.value || refOrignalPointIsRotate.value)?target:next      

  let x = +dieLoc.split(",")[0];
  let y = +dieLoc.split(",")[1];
  const center_x = Math.floor(column.value / 2);
  const center_y = Math.floor(row.value / 2);
  const calcLoc = new Map([
    [0, `${center_x - x},${center_y - y}`],
    [1, `${x},${y}`],
    [2, `${x},${row.value - 1 - y}`],
    [3, `${column.value - 1 - x},${y}`],
    [4, `${column.value - 1 - x},${row.value - 1 - y}`],
  ])
  const loc = calcLoc.get(directionHandled)
  return (( 
            next === Ruler.getNextItem(directionArr,target,1) ||
            next === Ruler.getNextItem(directionArr,target,3)
          ) && next != target
          )?`${+loc.split(",")[1]},${+loc.split(",")[0]}`: loc;
};

//单击某个单元格时
const handleDieClick = (evt) => {
  //阻止默认事件
  evt.preventDefault();
  //阻止交互
  if ((!refIsTrace.value && !refIsCross.value) || isFrameMoving.value) {
    isFrameMoving.value = false; //标记重置
    return;
  }
  //获取在canvas上点击的坐标
  const clickPointPos = Util.getCursorPosition(refInteractive.value, evt);

  //点击越界直接不显示
  if (isOutOfWaferArea(clickPointPos)) {
    resetCrossPoint();
    return;
  }

  //点击的坐标转换为die的坐标
  const dieOriginPos = Die.getDieOriginPos(
    clickPointPos,
    DIE_WIDTH.value,
    DIE_HEIGHT.value
  );
  const relativeOriginDie = {
    dieX: +transformLoc(`${dieOriginPos.dieX},${dieOriginPos.dieY}`).split(
      ","
    )[0],
    dieY: +transformLoc(`${dieOriginPos.dieX},${dieOriginPos.dieY}`).split(
      ","
    )[1],
  };
  //die的笛卡尔坐标系
  const dieOriginCasPos = Die.translateDieOriginPos2DieOriginCasPos(
    dieOriginPos,
    row.value,
    column.value
  );
  console.log(
    `笛卡尔坐标系转换后的结果x:${dieOriginCasPos.dieX},y:${dieOriginCasPos.dieY}`
  );

  // if (refIsEdit.value) {
  //   let index = dieOriginPos.dieY * 1 * this.column + dieOriginPos.dieX * 1;
  //   let picDiePos = {
  //     dieX: dieOriginPos.dieX * 1,
  //     dieY: dieOriginPos.dieY * 1,
  //     dieOriginX: dieOriginCasPos.dieX,
  //     dieOriginY: dieOriginCasPos.dieY,
  //     relativeOriginDieX: relativeOriginDie.dieX,
  //     relativeOriginDieY: relativeOriginDie.dieY,
  //     index: index,
  //     targetCode: null,
  //   };
  //   emits("dieclick", picDiePos);
  // }

  console.log(`原始行:${dieOriginPos.dieX},列:${dieOriginPos.dieY}`);

  //获取die的中心点坐标
  const dieCenterPointPos = Die.getDieCenterPointPos(
    dieOriginPos,
    DIE_WIDTH.value,
    DIE_HEIGHT.value
  );
  if (refIsMultiple.value) {
    multipleDiesPos.value.push(dieCenterPointPos);
    for (let m = 0; m < multipleDiesPos.value.length; m++) {
      //在对应坐标显示白块
      Multipoint.setMultipoint(
        refInteractive.value.getContext("2d"),
        dieCenterPointPos,
        DIE_WIDTH.value,
        DIE_HEIGHT.value
      );
    }
  } else {
    //在对应坐标显示十字线
    CrossPoint.setCrossPoint(
      refInteractive.value,
      CVS_WIDTH.value,
      CVS_HEIGHT.value,
      dieCenterPointPos,
      DIE_WIDTH.value,
      DIE_HEIGHT.value,
      refIsTrace.value,
      refIsCross.value
    );
  }

  //原坐标位置
  const revertDieOriginPos = Die.revertDieOriginCasPos2DieOriginPos(
    dieOriginCasPos,
    row.value,
    column.value
  );
  console.log(
    `逆算回原坐标后的结果x:${revertDieOriginPos.dieX},y:${revertDieOriginPos.dieY}`
  );

  //配合角度算显示出的坐标
  const dieFixedAxisCasPos = Die.translateDieOriginCasPos2DieFixedAxisCasPos(
    dieOriginCasPos,
    ROTATE.value
  );
  console.log(
    `轴固定根据角度旋转笛卡尔坐标系转换后的结果x:${dieFixedAxisCasPos.dieX},y:${dieFixedAxisCasPos.dieY}`
  );

  //反向还原回的笛卡尔坐标系角度
  const revertDieOriginCasPos = Die.revertDieFixedAxisCasPos2DieOriginCasPos(
    dieFixedAxisCasPos,
    ROTATE.value
  );
  console.log(
    `反向还原回的笛卡尔坐标系角度的结果x:${revertDieOriginCasPos.dieX},y:${revertDieOriginCasPos.dieY}`
  );

  //显示TIPS
  TIP_VISIABLE.value = refIsTrace.value;
  TIP_TEXT.value = `X:${
    refIsShowRuler.value ? dieOriginPos.dieX : dieFixedAxisCasPos.dieX
  },Y:${
    refIsShowRuler.value
      ? row.value - 1 - dieOriginPos.dieY
      : dieFixedAxisCasPos.dieY
  }`;
  TIP_X.value = dieCenterPointPos.x;
  TIP_Y.value = dieCenterPointPos.y;
  const angle = ROTATE.value % 360;
  let r = null;
  let c = null;
  if (angle === 90 || angle === 270) {
    r = column.value;
    c = row.value;
  } else {
    r = row.value;
    c = column.value;
  }

  //追溯
  const dieTracePos = Die.revertDieOriginCasPos2DieOriginPos(
    dieFixedAxisCasPos,
    r,
    c
  );
  console.log(`追溯需要的行列:${dieTracePos.dieX},y:${dieTracePos.dieY}`);
  let index = dieOriginPos.dieY * 1 * column.value + dieOriginPos.dieX * 1;
  //返回选择的坐标
  emits("dieclick", {
    dieOriginPos: dieOriginPos,
    dieOriginCasPos: dieOriginCasPos,
    dieFixedAxisCasPos: dieFixedAxisCasPos,
    dieTracePos: dieTracePos, //追溯页面用
    relativeOriginDie,
    index,
    test: Die.revertDieOriginCasPos2DieOriginPos(dieFixedAxisCasPos, r, c),
  });
};

//右击
const clearSelectDies = (evt) => {
  const cvs = refInteractive.value;
  const ctx = cvs.getContext("2d");
  Multipoint.resetMultipoint(ctx, CVS_WIDTH.value, CVS_HEIGHT.value);
  TIP_VISIABLE.value = false;
  multipleDiesPos.value = [];
  emits("rightClick");
};

//双击某个单元格时
const dbDieClick = (evt) => {
  //阻止默认事件
  evt.preventDefault();
  //阻止交互
  if (!refIsTrace.value && !refIsCross.value) return;

  //获取在canvas上点击的坐标
  const clickPointPos = Util.getCursorPosition(refInteractive.value, evt);

  //点击越界直接不显示
  if (isOutOfWaferArea(clickPointPos)) {
    resetCrossPoint()
    return;
  }

  //点击的坐标转换为die的坐标
  const dieOriginPos = Die.getDieOriginPos(
    clickPointPos,
    DIE_WIDTH.value,
    DIE_HEIGHT.value
  );

  if (refIsEdit.value) {
    let index = dieOriginPos.dieY * 1 * column.value + dieOriginPos.dieX * 1;
    let picDiePos = {
      dieX: dieOriginPos.dieX * 1,
      dieY: dieOriginPos.dieY * 1,
      index: index,
      targetCode: null,
    };
    emits("dbClick", picDiePos);
  }
};

// 根据坐标轴范围计算出所有的die
const calcDieByLocRange = (minX, maxX, minY, maxY) => {
  function getCoordinates(X = minX, Y = minY, coordinates = []) {
    if (X > maxX || Y > maxY) {
      return coordinates;
    }
    const waferIndex = Y * column.value + X;
    // !that.nullBin.has(that.sourceText[waferIndex]) && coordinates.push({ X, Y }); // 这边排除空白的die
    coordinates.push({ dieX: X, dieY: Y, index: waferIndex });
    return Y < maxY
      ? getCoordinates(X, Y + 1, coordinates)
      : getCoordinates(X + 1, minY, coordinates);
  }
  return getCoordinates();
};

//框选die
const handlemouseDown = (event) => {
  if (!refIsFrameSelection.value) {
    return;
  }
  if (renderMode.value == WidgetRenderMode.mode.design) {
    return;
  }
  const canvasDom = document.getElementById(refId.value);
  const canvas = canvasDom.getBoundingClientRect();
  const scrollTop = canvasDom.scrollTop;
  const scrollLeft = canvasDom.scrollLeft;
  const canvasContain = refInteractive;
  const start_x = event.clientX - canvas.left + scrollLeft;
  const start_y = event.clientY - canvas.top + scrollTop;

  canvasContain.value.onmousemove = (event) => {
    const end_x = event.clientX - canvas.left + scrollLeft;
    const end_y = event.clientY - canvas.top + scrollTop;
    isFrameMoving.value =
      Math.abs(end_x - start_x) > 0 || Math.abs(end_y - start_y) > 0;
    const width = Math.abs(start_x / scale.value - end_x / scale.value);
    const height = Math.abs(start_y / scale.value - end_y / scale.value);
    let divElement = document.getElementById("rectangular");
    divElement.style.display = "block";
    divElement.style.width = width + "px";
    divElement.style.height = height + "px";
    divElement.style.left =
      Math.min(start_x / scale.value, end_x / scale.value) + "px";
    divElement.style.top =
      Math.min(start_y / scale.value, end_y / scale.value) + "px";
  };
  document.onmouseup = (event) => {
    canvasContain.value.onmousemove = null;
    const end_x = event.clientX - canvas.left + scrollLeft;
    const end_y = event.clientY - canvas.top + scrollTop;
    const ids = ["wafer", "interactive", "rectangular"];
    const isCanvasContainer = ids.includes(event.target.id);
    const divElement = document.getElementById("rectangular"); //移动样式清空
    if (divElement == null) {
      return;
    }
    divElement.style.display = "none";
    if (
      !isCanvasContainer ||
      event.button === 2 ||
      !refIsFrameSelection.value ||
      !isFrameMoving.value
    ) {
      // 点击了右键
      return;
    }
    const xMin =
      Math.floor(Math.min(start_x, end_x) / (DIE_WIDTH.value * scale.value)) -
      (refIsShowRuler.value ? ruler_range : 0);
    const xMax =
      Math.floor(Math.max(start_x, end_x) / (DIE_WIDTH.value * scale.value)) -
      (refIsShowRuler.value ? ruler_range : 0);
    const yMin =
      Math.floor(Math.min(start_y, end_y) / (DIE_HEIGHT.value * scale.value)) -
      (refIsShowRuler.value ? ruler_range : 0);
    const yMax =
      Math.floor(Math.max(start_y, end_y) / (DIE_HEIGHT.value * scale.value)) -
      (refIsShowRuler.value ? ruler_range : 0);
    const frameDie = calcDieByLocRange(xMin, xMax, yMin, yMax);
    emits("frameSelect", frameDie);
  };
};
  
//绘制标尺
const loadRules = () => {
  const cvs = refRuler.value;
  const ctx = cvs?.getContext("2d");
  if (!ctx || !row.value || !column.value || !refIsShowRuler.value) {
    return;
  }

  const rotate = [90, 270].includes(ROTATE.value)?90:0; 
  const disX = (rotate===0?DIE_WIDTH.value:DIE_HEIGHT.value) * ruler_range;
  const disY = (rotate===0?DIE_HEIGHT.value:DIE_WIDTH.value) * ruler_range;
  //根据xy轴正方向所在象限，计算出必要三点坐标 
  const pointsR = getRulerPoints(ctx, disX, disY, rulerQuadrant.value)      
  //绘制标尺
  Ruler.loadRules(ctx,
      pointsR[0].x,
      pointsR[0].y,
      pointsR[1].x,
      pointsR[1].y,
      pointsR[2].x,
      pointsR[2].y,
      rotate===0?DIE_WIDTH.value:DIE_HEIGHT.value,
      rotate===0?DIE_HEIGHT.value:DIE_WIDTH.value,
      ruler_range)
};

const getRulerPoints = (ctx, disX, disY, rulerQuadrant) => {
  const points = []
  const boxW = ctx.canvas.width
  const boxH = ctx.canvas.height

  //获取旋转后的象限
  const realQuadrant = !refRulerIsRotate.value?rulerQuadrant:Ruler.getQuadrantRotate(rulerQuadrant,ROTATE.value)
  switch(realQuadrant){
      case 4:
          points.push({x: disX, y: disY})
          points.push({x: disX, y: boxH})
          points.push({x: boxW, y: disY})
          break;
      case 3:
          if(ROTATE.value === 0 || ROTATE.value === 180){
              points.push({x: CVS_WIDTH.value + disX, y: disY})
              points.push({x: CVS_WIDTH.value + disX, y: boxH})
              points.push({x: 0, y: disY})
          }else if(ROTATE.value === 90 || ROTATE.value === 270){
              points.push({x: boxW - disX, y: disY})
              points.push({x: boxW - disX, y: boxH})
              points.push({x: 0, y: disY})
          }
          break;
      case 2:
          if(ROTATE.value === 0 || ROTATE.value === 180){
              points.push({x: CVS_WIDTH.value + disX, y: CVS_HEIGHT.value + disY})
              points.push({x: CVS_WIDTH.value + disX, y: 0})
              points.push({x: 0, y: CVS_HEIGHT.value + disY})
          }else if(ROTATE.value === 90 || ROTATE.value === 270){
              points.push({x: boxW - disX, y: CVS_WIDTH.value + disY})
              points.push({x: boxW - disX, y: 0})
              points.push({x: 0, y: CVS_WIDTH.value + disY})
          }                
          break;
      default:
          if(ROTATE.value === 0 || ROTATE.value === 180){
              points.push({x: disX, y: CVS_HEIGHT.value + disY})
              points.push({x: disX, y: 0})
              points.push({x: boxW, y: CVS_HEIGHT.value + disY})
          }else if(ROTATE.value === 90 || ROTATE.value === 270){
              points.push({x: boxW - disX - CVS_HEIGHT.value, y: CVS_WIDTH.value + disY})
              points.push({x: boxW - disX - CVS_HEIGHT.value, y: 0})
              points.push({x: boxW, y: CVS_WIDTH.value + disY})
          }
          break;
  }
  return points
}

//得到单元格的状态
const getCellStatus = (rawText) => {
  if (nullBin.value.has(rawText)) {
    return "#ffffff";
  } else if (goodBin.value.has(rawText)) {
    return DIE_GOOD_COLOR.value;
  } else if (markBin.value.has(rawText)) {
    return DIE_MARK_COLOR.value;
  } else {
    return DIE_BAD_COLOR.value;
  }
};

//加载wafer
const loadWafer = () => {
  // 初始化旋转方向
  // ROTATE.value = 0;
  // this.translate = 0;
  //准备画布的初始大小
  const w = DIE_WIDTH.value * column.value;
  const h = DIE_HEIGHT.value * row.value;
  // const SIZE = w > h ? w : h;
  // this.CVS_WIDTH = SIZE;
  // this.CVS_HEIGHT = SIZE;
  // 宽高按实际的来算
  CVS_WIDTH.value = w;
  CVS_HEIGHT.value = h;

  CVS_PARENT_WIDTH.value =
    refIsShowRuler.value && CVS_WIDTH.value
      ? CVS_WIDTH.value + DIE_WIDTH.value * 2 * ruler_range
      : CVS_WIDTH.value;
  CVS_PARENT_HEIGHT.value =
    refIsShowRuler.value && CVS_HEIGHT.value
      ? CVS_HEIGHT.value + DIE_HEIGHT.value * 2 * ruler_range
      : CVS_HEIGHT.value;

  //设置wafer的宽高
  WAFER_WIDTH.value = w;
  WAFER_HEIGHT.value = h;

  if (refWafer.value == null || refWafer.value == undefined) return;
  //获取wafer层的画布
  const cvs = refWafer.value;
  const ctx = cvs.getContext("2d");
  //获取wafer层的画布
  const cvsi = refInteractive.value;
  const ctxi = cvsi.getContext("2d");
  ctxi.clearRect(0, 0, CVS_PARENT_WIDTH.value, CVS_PARENT_WIDTH.value);
  window.setTimeout(() => {
    //清除画布
    ctx.clearRect(0, 0, CVS_PARENT_WIDTH.value, CVS_PARENT_WIDTH.value);
    loadRules();
    // //准备waferData
    //行
    for (let rw = 0; rw < row.value; rw++) {
      //列
      for (let co = 0; co < column.value; co++) {
        //在sourceText中的序号
        const waferIndex = rw * column.value + co;
        //单元格坐标
        const x = co * DIE_WIDTH.value;
        const y = rw * DIE_HEIGHT.value;

        //渲染每个die
        Die.renderDie(
          ctx,
          x,
          y,
          DIE_WIDTH.value,
          DIE_HEIGHT.value,
          DIE_BORDER_WIDTH.value,
          getCellStatus(sourceText.value[waferIndex])
        );

        //绘制wafer缺口
        if (!!refIsNotch.value) {
          const realNotchPoint = isNotchOption(ctx, rw, co);
          realNotchPoint.isNotch &&
            drawNotchTriangle(
              ctx,
              realNotchPoint.notchX,
              realNotchPoint.notchY,
              DIE_WIDTH.value,
              DIE_HEIGHT.value
            );
        }
      }
    }
  }, 0);
};

// 初始化页面数据
const initData = (data) => {
  //设置新的数据
  DIE_BORDER_WIDTH.value = data?.borderWidth ?? DIE_BORDER_WIDTH.value;
  DIE_GOOD_COLOR.value = data?.goodColor ?? DIE_GOOD_COLOR.value;
  DIE_BAD_COLOR.value = data?.badColor ?? DIE_BAD_COLOR.value;
  DIE_MARK_COLOR.value = data?.markColor ?? DIE_MARK_COLOR.value;

  //this.sourceText = data.sourceText;
  if (data?.sourceText == "" || isString(data) || Object.keys(data).length == 0)
    return;

  const newDataSource = data?.sourceText.replaceAll("\r", "");
  // 有制表符 有多位数表示code就用\t分隔
  sourceText.value = newDataSource.includes("\t")
    ? newDataSource.split("\t")
    : newDataSource.split("");
  row.value = +data.row;
  column.value = +data.column;

  // this.sourceText = data;
  // row.value = row;
  // this.column = column;

  goodBin.value = new Set([...(data?.goodBin ?? [])]);
  markBin.value = new Set([...(data?.markBin ?? [])]);
  nullBin.value = new Set([...(data?.nullBin ?? ["."])]);

  TIP_VISIABLE.value = false;
  if (row.value !== column.value) {
    row.value > column.value
      ? (DIE_WIDTH.value = Math.round(
          DIE_HEIGHT.value * (row.value / column.value)
        ))
      : (DIE_HEIGHT.value = Math.round(
          DIE_WIDTH.value * (column.value / row.value)
        ));
  }
  nextTick(() => {
    loadWafer();
  });
};

const computedData = (data) => {
  if (data?.sourceText == "" || isString(data) || Object.keys(data).length == 0)
    return;
  calculateWaferData.value = [];

  console.log(data);
  let count = row.value * column.value;
  calculateWaferData.value.push({
    label: "total",
    value: "total:" + count,
  });
  let goodBinQuantity = 0;
  for (const item of goodBin.value) {
    if (item != "") {
      let regx = new RegExp(item, "g");
      console.log(data.sourceText.match(regx));
      goodBinQuantity += data.sourceText.match(regx)?.length ?? 0;
    }
  }
  calculateWaferData.value.push({
    label: "good",
    value: goodBinQuantity,
    color: DIE_GOOD_COLOR.value,
  });
  let nullBinQuantity = 0;
  for (const item of nullBin.value) {
    let regx = new RegExp(item, "g");
    if (item == ".") {
      regx = /\./g;
    }
    nullBinQuantity += data.sourceText.match(regx)?.length ?? 0;
  }
  let marKBinQuantity = 0;
  for (const item of markBin.value) {
    let regx = new RegExp(item, "g");
    marKBinQuantity += data.sourceText.match(regx)?.length ?? 0;
  }
  let badBinQuantity =
    row.value * column.value -
    goodBinQuantity -
    nullBinQuantity -
    marKBinQuantity;
  calculateWaferData.value.push({
    label: "bad",
    value: badBinQuantity,
    color: DIE_BAD_COLOR.value,
  });
  calculateWaferData.value.push({
    label: "null",
    value: nullBinQuantity,
    color: "#ffffff",
  });

  calculateWaferData.value.push({
    label: "mark",
    value: marKBinQuantity,
    color: DIE_MARK_COLOR.value,
  });
};
// dom滚动条重新计算 每次旋转之后,需要重新计算
const resetDom = () => {
  const dom = document.getElementById(refId.value);
  if (!dom) {
    return;
  }
  dom.scrollLeft = 0;
  dom.scrollTop = 0;
};

//滚动事件
const wheelEvent = (event) => {
  const step = event.deltaY > 0 ? -0.1 : 0.1;
  if (scale.value + step >= 0.1 && event.ctrlKey) {
    event.preventDefault();
    //ctrl+滚轮缩放
    scale.value += step;
    refIsMove.value && resetDom();
  } else {
    //滚轮滚动wafer图
    // const dom = document.getElementById(this.id);
    // dom.scrollBy({
    //   top: 1000 * step,
    //   behavior: "smooth",
    // });
  }
};

// //监听数据源数据变化
// watch(
//   data,
//   (newVal) => {
//     debugger;
//     if (newVal.waferid != "") {
//       initData(newVal);
//     }
//   },
//   { deep: true }
// );

// //监听refWaferMapData数据变化
// watch(
//   refWaferMapData,
//   (newVal) => {
//     initData(newVal);
//   },
//   { deep: true, immediate: true }
// );

//监听数据域中的变化 (拼json页面 后续需要优化掉)
watch(
  () => props.waferMapData,
  (newVal) => {
    initData(newVal);
    computedData(newVal);
  },
  { deep: true, immediate: true }
);

//监听die作业的起始角度
watch(
  () => props.orignalAngel,
  (newVal) => {
    switch(newVal){
      case 2:
        rulerQuadrant.value = 1
        break;
      case 3:
        rulerQuadrant.value = 3
        break;
      case 4:
        rulerQuadrant.value = 2
        break;
      default:
        rulerQuadrant.value = 4
        break;
    }
  },
  { immediate: true }
);

//监听wafer角度变化
watch(
  () => props.waferAngle,
  (newVal,oldVal) => { 
    ROTATE.value = +newVal;
    resetDom();
    const value = (CVS_PARENT_WIDTH.value - CVS_PARENT_HEIGHT.value) / 2; 
 
    switch(ROTATE.value){
      case 90:
        translate.value = value
        break;
      case 270:
        translate.value = -value
        break;
      default:
        translate.value = 0
        break;
    }
     
    nextTick(()=>{
      //改变画布的宽度和高度会清空画布，所以重绘画布一定要在nextTick之后
      loadRules()

      //清空十字选择线及文本
      resetCrossPoint()
    })
  }
);  

//重置
const resetWafer = () => {
  //缩放比例
  scale.value = 1;

  //wafer的二维表
  row.value = 0;
  column.value = 0;

  //canvas宽高
  CVS_WIDTH.value = 0;
  CVS_HEIGHT.value = 0;

  //Die宽高
  DIE_WIDTH.value = 10;
  DIE_HEIGHT.value = 10;

  //wafer的实际宽高
  WAFER_WIDTH.value = 0;
  WAFER_HEIGHT.value = 0;

  DIE_BORDER_WIDTH.value = 1;

  CVS_PARENT_HEIGHT.value = 0;
  CVS_PARENT_WIDTH.value = 0;

  // 照搬之前的逻辑
  sourceText.value = "";
  goodBin.value = new Set();
  markBin.value = new Set();
  nullBin.value = new Set();
  calculateWaferData.value = [];
  
  //角度
  ROTATE.value = 0;

  //清空十字选择线及文本
  resetCrossPoint();
};
const resetCrossPoint = () => {
  //清空十字选择线,必须要重新选择,因为坐标体系有变化
  CrossPoint.resetCrossPoint(
    refInteractive.value,
    CVS_WIDTH.value,
    CVS_HEIGHT.value,
  );      
  TIP_X.value = 0; //提示框的横坐标
  TIP_Y.value = 0; //提示框的纵坐标
  TIP_TEXT.value = ""; //提示的文本内容
  TIP_VISIABLE.value = false; //默认提示框的显示状态
}

//旋转
const handleRotate = (newVal) => {
  props.waferAngle = Number(newVal) ?? 0;
};

//多点追溯的预览
const setMultipointShow = (dieOriginPos) => {
  //模拟数据
  // let dieOriginPos = [
  //   { dieX: 32, dieY: 89 },
  //   { dieX: 40, dieY: 89 },
  //   { dieX: 32, dieY: 82 },
  // ];
  const cvs = refInteractive.value;
  const ctx = cvs.getContext("2d");
  Multipoint.resetMultipoint(ctx, CVS_WIDTH.value, CVS_HEIGHT.value);
  let rows = row.value;
  let col = column.value;
  if (ROTATE.value === 90 || ROTATE.value === 270) {
    rows = column.value;
    col = row.value;
  }

  for (let l = 0; l < dieOriginPos.length; l++) {
    //获取原笛卡尔坐标
    const dieOriginCasPos = Die.translateDieOriginPos2DieOriginCasPos(
      dieOriginPos[l], //行列数据（从0开始）
      row.value,
      column.value
    );
    //转角度之后的笛卡尔坐标
    const dieFixedAxisCasPos = Die.translateDieOriginCasPos2DieFixedAxisCasPos(
      dieOriginCasPos,
      ROTATE.value
    );
    //新坐标行列
    const revertDieOriginPos = Die.revertDieOriginCasPos2DieOriginPos(
      dieFixedAxisCasPos,
      rows,
      col
    );
    //获取die的中心点坐标
    const dieCenterPointPos = Die.getDieCenterPointPos(
      revertDieOriginPos, //行列数据（从0开始）
      DIE_WIDTH.value,
      DIE_HEIGHT.value
    );

    //在对应坐标显示白块
    Multipoint.setMultipoint(
      ctx,
      dieCenterPointPos,
      DIE_WIDTH.value,
      DIE_HEIGHT.value,
      l + 1
    );
  }
};

//行列预览
const setPrePositionShow = (dieOriginPos, showTip = false) => {
  //获取die的中心点坐标
  const dieCenterPointPos = Die.getDieCenterPointPos(
    dieOriginPos, //行列数据（从0开始）
    DIE_WIDTH.value,
    DIE_HEIGHT.value
  );
  const transfer = transformLoc(`${dieOriginPos.dieX},${dieOriginPos.dieY}`);
  const transferX = transfer.split(",")[0];
  const transferY = transfer.split(",")[1];
  TIP_VISIABLE.value = showTip;
  if (TIP_VISIABLE.value) {
    TIP_TEXT.value = `X:${transferX},Y:${transferY}`;
    TIP_X.value = dieCenterPointPos.x;
    TIP_Y.value = dieCenterPointPos.y;
  }
  //在对应坐标显示十字线
  CrossPoint.setCrossPoint(
    refInteractive.value,
    CVS_WIDTH.value,
    CVS_HEIGHT.value,
    dieCenterPointPos,
    DIE_WIDTH.value,
    DIE_HEIGHT.value,
    refIsTrace.value,
    refIsCross.value
  );
};

//笛卡尔坐标预览
const setDiePositionShow = (dieLoc, showTip) => {
  const loc = transformLoc(dieLoc); //将笛卡尔坐标转换为左上角为原点的坐标
  const dieOriginPos = {
    dieX: +loc.split(",")[0],
    dieY: +loc.split(",")[1],
  };
  setPrePositionShow(dieOriginPos, showTip);
};

// 根据坐标计算旋转之后的坐标
const transformRotateLoc = (x, y, width, height, angle) => {
  // 计算正方向的中心点坐标
  const centerX = width / 2;
  const centerY = height / 2;
  // 平移坐标系，使正方向中心对应新的原点
  const translatedX = x - centerX;
  const translatedY = y - centerY;
  // 将角度转换为弧度
  const radianAngle = angle * (Math.PI / 180);
  // 计算旋转后的坐标
  const rotatedX =
    translatedX * Math.cos(radianAngle) - translatedY * Math.sin(radianAngle);
  const rotatedY =
    translatedX * Math.sin(radianAngle) + translatedY * Math.cos(radianAngle);
  // 将坐标平移回正方向左上角为原点的坐标系
  let newX = rotatedX + centerX;
  let newY = rotatedY + centerY;
  // 由于旋转的是正方向,默认以左上角进行计算坐标,所以需要讲坐标都换算成左上角的
  newX = [90, 180].includes(ROTATE.value) ? newX - DIE_WIDTH.value : newX;
  newY = [180, 270].includes(ROTATE.value) ? newY - DIE_HEIGHT.value : newY;
  return { x: newX, y: newY };
};

// 当前展示的die显示在可视区区域内
const showDieInSight = (loc = "0,0") => {
  const dom = document.getElementById(refId.value);
  if (!refIsMove.value || !dom) {
    return;
  }
  const domWidth = dom.offsetWidth - 20;
  const domHeight = dom.offsetHeight - 20;
  const x0 = +loc.split(",")[0];
  const y0 = +loc.split(",")[1];
  const newDieWidth = DIE_WIDTH.value * scale.value;
  const newDieHeight = DIE_HEIGHT.value * scale.value;
  let { x: curDieWidth, y: curDieHeight } = transformRotateLoc(
    x0 * newDieWidth,
    y0 * newDieHeight,
    CVS_WIDTH.value * scale.value,
    CVS_HEIGHT.value * scale.value,
    ROTATE.value
  );
  curDieWidth =
    curDieWidth + (refIsShowRuler.value ? ruler_range : 0) * newDieWidth;
  curDieHeight =
    curDieHeight + (refIsShowRuler.value ? ruler_range : 0) * newDieHeight;
  // 可视区中心点的坐标 加上滚动区域 减去标尺占用的距离
  const centerDieWidth =
    (domWidth - (refIsShowRuler.value ? ruler_range * newDieWidth : 0)) / 2;
  const centerDieHeight =
    (domHeight - (refIsShowRuler.value ? ruler_range * newDieHeight : 0)) / 2;
  // 临界坐标  最后一个完整点往前移boundaryDie个坐标 超过这个坐标表示需要移动的坐标
  const boundaryDie = 6;
  const boundaryDieWidth = boundaryDie * newDieWidth;
  const boundaryDieHeight = boundaryDie * newDieHeight;
  const boundary_width = domWidth + dom.scrollLeft - boundaryDieWidth;
  const boundary_height = domHeight + dom.scrollTop - boundaryDieHeight;
  // 第一个判断条件是超过右边的距离  第二个判读条件是超过左边的距离
  if (
    curDieWidth >= boundary_width ||
    curDieWidth - dom.scrollLeft <= boundaryDieWidth
  ) {
    dom.scrollTo({
      left: curDieWidth - centerDieWidth,
      behavior: dom.scrollLeft ? "smooth" : "auto",
    });
  }
  if (
    curDieHeight >= boundary_height ||
    curDieHeight - dom.scrollTop <= boundaryDieHeight
  ) {
    dom.scrollTo({
      top: curDieHeight - centerDieHeight,
      behavior: dom.scrollTop ? "smooth" : "auto",
    });
  }
};
// 高亮die并且die在可视区之内
const highDie = (dieLoc = "0,0") => {
  lightUpDie(dieLoc);
  showDieInSight(dieLoc);
};
//点亮die
const lightUpDie = (loc = "0,0", color = "#ffff00") => {
  const cvs = refInteractive.value;
  const ctx = cvs.getContext("2d");
  if (!cvs || !isDieRight(loc)) {
    return;
  }
  const x = +loc.split(",")[0] * DIE_WIDTH.value;
  const y = +loc.split(",")[1] * DIE_HEIGHT.value;

  ctx.clearRect(x, y, DIE_WIDTH.value, DIE_HEIGHT.value);
  Die.renderDie(
    ctx,
    x,
    y,
    DIE_WIDTH.value,
    DIE_HEIGHT.value,
    DIE_BORDER_WIDTH.value,
    color
  );
};
// 高亮pick的die
const highPickDie = (dies = []) => {
  dies.forEach((v) => {
    lightUpDie(v, "#999");
  });
};
// 高亮ink的die
const InkDie = (dies = []) => {
  dies.forEach((v) => {
    lightUpDie(`${v[1]},${v[0]}`, "#0000ff");
  });
};
//判断当前点是否是wafer中的die
const isDieRight = (die) => {
  const x = +die.split(",")[0];
  const y = +die.split(",")[1];
  return 0 <= x && x < column.value && 0 <= y && y < row.value;
};
//重置高亮过的所有的点
const resetHighDies = (dies = [], picksDie = []) => {
  dies.forEach((die) => {
    const waferIndex = +die.split(",")[1] * column.value + +die.split(",")[0];
    const color = picksDie.includes(die)
      ? "#999"
      : getCellStatus(sourceText.value[waferIndex]);
    lightUpDie(die, color);
  });
};

//将数组中的元素拼接成指定行数的字符串
const joinedArray = (arr, rows, columns) => {
  const multiStr = arr.some((v) => v.length > 1);
  return Array.from({ length: rows }, (_, rowIndex) => {
    const startIndex = rowIndex * columns;
    const endIndex = startIndex + columns;
    const rowElements = arr.slice(startIndex, endIndex).map((item) => {
      return item.replace(/[\n\r\t]/g, "");
    });
    if (multiStr) {
      return rowElements.join("\t");
    } else {
      return rowElements.join("");
    }
  }).join("\r\n");
};
//旋转并输出结果
const rotateWaferText = (originText, row, col, angle) => {
  //创建一个和原数据长度一致的数组接收转后的数据
  const destArray = new Array(originText.length);

  //记录旋转之后的行列数
  let rotateRow = row;
  let rotateCol = col;
  //行
  for (let i = 0; i < row; i++) {
    //列
    for (let j = 0; j < col; j++) {
      let _i = null;
      let _j = null;
      const _angle = angle % 360;
      if (_angle === 0) {
        //未旋转
        _i = i;
        _j = j;
      } else if (_angle === 90) {
        //旋转90
        //行列数交换
        rotateRow = col;
        rotateCol = row;
        _i = j; //X:列数-原坐标的y
        _j = row - i - 1; //Y：原坐标的x
      } else if (_angle === 180) {
        //旋转180
        _i = row - i - 1; //X:行数-原坐标的y
        _j = col - j - 1; //Y:列数-原坐标的x
      } else if (_angle === 270) {
        //旋转270
        //行列数交换
        rotateRow = col;
        rotateCol = row;
        _i = col - j - 1; //X:原坐标的y
        _j = i; //Y:原坐标的x
      }
      //原位置索引
      const index = i * col + j;
      //新位置索引
      const _index = _i * rotateCol + _j;
      //替换指定位置的字符
      destArray[_index] = originText[index];
    }
  }

  //已添加制表符、换行符的数据
  let rotateWaferData = {
    BIN_LIST: joinedArray(destArray, rotateRow, rotateCol),
    rotateRow: rotateRow,
    rotateCol: rotateCol,
  };
  return rotateWaferData;
};

const exportWaferData = () => {
  const originText = sourceText.value;
  const rowNumber = row.value;
  const colnumber = column.value;
  const destWaferData = rotateWaferText(
    originText,
    rowNumber,
    colnumber,
    ROTATE.value
  );
  const exportWaferData = {
    BIN_LIST: destWaferData.BIN_LIST,
    row: destWaferData.rotateRow,
    column: destWaferData.rotateCol,
    fnloc: fnloc.value,
  };
  emits("handleRotateOutShow", exportWaferData);
  return exportWaferData; //用在拼接的json页面
};
//设置相应的行列为指定的颜色
const setDieColor = (dieX, dieY, fillColor, strokeColor) => {
  //获取wafer层的画布
  const cvs = refInteractive.value;
  const ctx = cvs.getContext("2d");
  //单元格坐标
  const x = dieX * DIE_WIDTH.value;
  const y = dieY * DIE_HEIGHT.value;
  ctx.clearRect(
    x - DIE_BORDER_WIDTH.value,
    y - DIE_BORDER_WIDTH.value,
    DIE_WIDTH.value + 2 * DIE_BORDER_WIDTH.value,
    DIE_HEIGHT.value + 2 * DIE_BORDER_WIDTH.value
  );
  //渲染每个die
  Die.renderDie(
    ctx,
    x,
    y,
    DIE_WIDTH.value,
    DIE_HEIGHT.value,
    DIE_BORDER_WIDTH.value,
    fillColor
  );
  Die.renderDieStroke(
    ctx,
    x,
    y,
    DIE_WIDTH.value,
    DIE_HEIGHT.value,
    DIE_BORDER_WIDTH.value,
    strokeColor
  );
};

//暴露给外部的函数
defineExpose({
  // ...methods,
  /**
   * 重新加载
   */
  // reload() {
  //   return forceRefresh.value();
  // },
  /**
   * 重置Wafer图
   */
  resetWafer,
  /**
   * Wafer旋转
   */
  handleRotate,
  /**
   * 多点追溯的预览
   */
  setMultipointShow,
  /**
   * 行列预览
   */
  setPrePositionShow,
  /**
   * 转换坐标轴的坐标
   */
  transformLoc,
  /**
   * 笛卡尔坐标预览
   */
  setDiePositionShow,
  /**
   * 高亮die并且die在可视区之内
   */
  highDie,
  /**
   * 高亮pick的die
   */
  highPickDie,
  /**
   * 历史捡起点的集合，重置Die
   */
  resetHighDies,
  /**
   * 导出Wafer图数据
   */
  exportWaferData,
  /**
   * 改变选中die的颜色
   */
  setDieColor,
  /**
   * 右击清空选中点
   */
  clearSelectDies,
});


</script>

<template>
  <div style="width: 100%; height: 100%; position: relative; overflow: hidden">
    <div
      :id="refId"
      @wheel="wheelEvent"
      style="width: 100%; height: 100%; overflow: auto"
    >
      <div
        :style="{
          backgroundColor: '#cccccc',
          transformOrigin: 'top left',
          transform: `scale(${scale})`,
          width: `${
            [90, 270].includes(ROTATE) ? CVS_PARENT_HEIGHT : CVS_PARENT_WIDTH
          }px`,
          height: `${
            [90, 270].includes(ROTATE) ? CVS_PARENT_WIDTH : CVS_PARENT_HEIGHT
          }px`,
        }"
      >
        <!-- Wafer -->
        <div
          :style="{
            position: 'absolute',
            top: 0,
            left: 0,
            transformOrigin: '50% 50%',
            transform:`rotate(${ROTATE}deg) translate(${translate}px,${translate}px)`,
            width: `${CVS_PARENT_WIDTH}px`,
            height: `${CVS_PARENT_HEIGHT}px`,
          }"
        >
          <!--Wafer Die层-->
          <canvas
            ref="refWafer"
            :width="CVS_WIDTH"
            :height="CVS_HEIGHT"
            id="wafer"
            :style="{
              position: 'absolute',
              top: `${refIsShowRuler ? ruler_range * DIE_HEIGHT : 0}px`,
              left: `${refIsShowRuler ? ruler_range * DIE_WIDTH : 0}px`,
              width: `${CVS_WIDTH}px`,
              height: `${CVS_HEIGHT}px`,
            }"
          >
          </canvas>

          <!--交互层-->
          <canvas
            ref="refInteractive"
            :width="CVS_WIDTH"
            :height="CVS_HEIGHT"
            id="interactive"
            :style="{
              position: 'absolute',
              top: `${refIsShowRuler ? ruler_range * DIE_HEIGHT : 0}px`,
              left: `${refIsShowRuler ? ruler_range * DIE_WIDTH : 0}px`,
              width: `${CVS_WIDTH}px`,
              height: `${CVS_HEIGHT}px`,
              //backgroundColor: 'yellow',
            }"
            @click.left="handleDieClick"
            @click.right="clearSelectDies"
            @dblclick="dbDieClick"
            @mousedown="handlemouseDown"
          >
          </canvas> 

          <!--显示Wafer的缺口方向-->
          <canvas
            ref="refNotchTriangle"
            :style="{
              position: 'absolute',
              top: `${refIsShowRuler ? ruler_range * DIE_HEIGHT : 0}px`,
              left: `${refIsShowRuler ? ruler_range * DIE_WIDTH : 0}px`,
              width: `${DIE_WIDTH}px`,
              height: `${DIE_HEIGHT}px`,
              pointerEvents: 'none'
            }"
          >
          </canvas>

          <!--tool tips 小贴士-->
          <div
            v-if="refIsCross"
            class="toolTip"
            :style="{
              position: 'absolute',
              transformOrigin: 'top left',
              transform: `rotate(${-ROTATE}deg)`,
              top: `${
                (refIsShowRuler ? ruler_range * DIE_HEIGHT : 0) +
                (TIP_Y + ([90, 180].includes(ROTATE) ? -3 : +3))
              }px`,
              left: `${
                (refIsShowRuler ? ruler_range * DIE_WIDTH : 0) +
                (TIP_X + ([0, 90].includes(ROTATE) ? +3 : -3))
              }px`,
              width: 'auto',
              height: '20px',
              lineHeight: '20px',
              backgroundColor: 'white',
              display: TIP_VISIABLE ? 'block' : 'none',
              opacity: '0.8',
            }"
          >
            {{ TIP_TEXT }}
          </div>

          <!-- 框选 -->
          <div id="rectangular" class="rectangular"></div>
        </div>
 
        <!-- 标尺 -->
        <canvas
          ref="refRuler"
          :width="[90, 270].includes(ROTATE) ? CVS_PARENT_HEIGHT : CVS_PARENT_WIDTH"
          :height="[90, 270].includes(ROTATE) ? CVS_PARENT_WIDTH : CVS_PARENT_HEIGHT"
          :style="{
              position: 'absolute',
              left: 0,
              top: 0,
              pointerEvents: 'none'
          }"
        >
        </canvas>
      </div>
      <div
        v-show="calculateWaferData.length > 0"
        class="numberTip"
        :style="{
          zIndex: 1001,
          position: 'absolute',
          transformOrigin: 'top right',
          width: 'auto',
          height: 'auto',
          lineHeight: '20px',
          top: '0px',
          right: '15px',
          backgroundColor: 'white',
        }"
      >
        <ul class="ui_css">
          <li v-for="item of calculateWaferData" :key="item.label">
            <div
              style="border: 1px solid #cacaca"
              :style="{
                width: '20px',
                height: '20px',
                backgroundColor: `${item.color ?? '#CCCCCC'}`,
              }"
            ></div>
            <div style="flex: 1; height: 20px; text-align: center">
              {{ item.value }}
            </div>
          </li>
        </ul>
      </div>
    </div>
  </div>
</template>

<style lang="scss" scoped>
.toolTip {
  pointer-events: none;
  white-space: normal;
  color: black;
}
.numberTip {
  pointer-events: none;
  white-space: normal;
  color: black;
  padding: 0;
  border-radius: 8px;
  border: 1px solid rgb(178, 233, 233);
  opacity: 0.8;
  padding: 0;
  background-color: aliceblue;
}
.rectangular {
  background-color: rgba(235, 239, 243, 0.45);
  position: absolute;
  border: 1px solid rgba(24, 135, 243, 1);
  z-index: 20;
  display: none;
}
.ui_css {
  font-size: 12px;
  list-style: none;
  padding: 3px;
  margin: 0;
  li {
    margin: 3px;
    margin-bottom: 5px;
    white-space: normal;
    width: 100px;
    height: 20px;
    font-size: 14px;
    text-align: center;
    align-self: center;
    display: flex;
    flex-direction: row;
    div {
      border: 1px solid #cacaca;
    }
  }
}
</style>
