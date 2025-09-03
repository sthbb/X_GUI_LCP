<template>
  <div
    :id="id"
    @wheel="wheelEvent"
    style="width: 100%; height: 100%; overflow: auto"
  >
    <!-- <el-button @click="handleRotate">转</el-button> -->
    <div
      :style="{
        backgroundColor: '#cccccc',
        transformOrigin: 'top left',
        transform: `scale(${scale})`,
        width: `${[90, 270].includes(ROTATE) ? CVS_PARENT_HEIGHT : CVS_PARENT_WIDTH}px`,
        height: `${[90, 270].includes(ROTATE) ? CVS_PARENT_WIDTH : CVS_PARENT_HEIGHT}px`,
      }"
    >
      <!--wafer-->
      <div
        :style="{
          position: 'absolute',
          top: 0,
          left: 0,
          transformOrigin: '50% 50%',
          transform: `rotate(${ROTATE}deg) translate(${translate},${translate})`,
          width: `${CVS_PARENT_WIDTH}px`,
          height: `${CVS_PARENT_HEIGHT}px`,
        }"
      >
        <!--Wafer Die层-->
        <canvas
          ref="wafer"
          :width="CVS_WIDTH"
          :height="CVS_HEIGHT"
          id="wafer"
          :style="{
            position: 'absolute',
            top:  `${isShowRuler ? ruler_range*DIE_HEIGHT : 0}px`,
            left: `${isShowRuler ? ruler_range*DIE_WIDTH : 0}px`,
            width: `${CVS_WIDTH}px`,
            height: `${CVS_HEIGHT}px`,
          }"
        >
        </canvas>

        <!--交互层-->
        <canvas
          ref="interactive"
          :width="CVS_WIDTH"
          :height="CVS_HEIGHT"
          id="interactive"
          :style="{
            position: 'absolute',
            top: `${isShowRuler ? ruler_range*DIE_HEIGHT : 0}px`,
            left: `${isShowRuler ? ruler_range*DIE_WIDTH : 0 }px`,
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

        <!-- 标尺 -->
        <canvas 
          ref="ruler" 
          :width="CVS_PARENT_WIDTH"
          :height="CVS_PARENT_HEIGHT"
        />

        <!--tool tips 小贴士-->
        <div
          v-if="isCross"
          class="toolTip"
          :style="{
            position: 'absolute',
            transformOrigin: 'top left',
            transform: `rotate(${-ROTATE}deg)`,
            top: `${(isShowRuler ? ruler_range*DIE_HEIGHT : 0) + (TIP_Y + ([90, 180].includes(this.ROTATE) ? -3 : +3))}px`,
            left: `${(isShowRuler ? ruler_range*DIE_WIDTH : 0) + (TIP_X + ([0, 90].includes(this.ROTATE) ? +3 : -3))}px`,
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
    </div>
  </div>
</template>

<script>
//import { row, column, data } from "../data/wdata";
import Die from "./widgets/Die";
import CrossPoint from "./widgets/CrossPoint";
import Multipoint from "./widgets/Multipoint";
import Util from "./widgets/Util"; 
import { I18n } from "@lcp/xrenderer/hooks/index.js";
//const math = require("mathjs"); //运用于提高JS计算精度的高精度运算库

const DIE_BORDER_WIDTH = 1; //单元格边框宽度
const DIE_GOOD_COLOR = "#00cc00";
const DIE_BAD_COLOR = "#ff0000";
const DIE_MARK_COLOR = "#ffff00";

export default {
  props: {
    //interactive: Boolean,
    id: {
      type: String,
      default: "waferMap",
    },
    isTrace: Boolean, //是否显示Die白块
    isCross: Boolean, //是否显示十字架
    isEdit: Boolean, //是否启用编辑功能
    isMultiple: Boolean, //是否启用多选
    wafermapdata: {
      waferid: String,
      row: Number,
      column: Number,
      sourceText: String,
      goodBin: Array,
      markBin: Array,
      nullBin: {
        type: Array,
        default: () => ['.']
      },
      borderWidth: {
        type: Number,
        default: () => DIE_BORDER_WIDTH,
      },
      goodColor: {
        type: String,
        default: () => DIE_GOOD_COLOR,
      },
      badColor: {
        type: String,
        default: () => DIE_BAD_COLOR,
      },
      markColor: {
        type: String,
        default: () => DIE_MARK_COLOR,
      },
    },
    waferAngle: {
      type: Number,
      default: 0,
    },
    isShowRuler:{
      type:Boolean,
      default:true
    },// 是否展示标尺
    isMove:Boolean,// 当前闪烁的die是否需要展示在可视化区域内
    orignalAngel:{
      type:Number,
      default:2
    },// die作业的起始角度  1左上角  2 左下脚  3 右上角 4 右下角  0 圆的圆心
    isFrameSelection:Boolean,//是否框选
  },

  data() {     
    return {
      //缩放比例
      scale: 1,

      //wafer的二维表
      row: 0,
      column: 0,
      tableData: [],

      //canvas宽高
      CVS_WIDTH: 0,
      CVS_HEIGHT: 0,

      // CVS父级盒子宽度高度
      CVS_PARENT_WIDTH: 0,
      CVS_PARENT_HEIGHT: 0,

      //wafer的实际宽高
      WAFER_WIDTH: 0,
      WAFER_HEIGHT: 0,

      //单元格宽高和边框
      DIE_WIDTH: 10,
      DIE_HEIGHT: 10,
      DIE_BORDER_WIDTH: DIE_BORDER_WIDTH,
      DIE_GOOD_COLOR: DIE_GOOD_COLOR,
      DIE_BAD_COLOR: DIE_BAD_COLOR,
      DIE_MARK_COLOR: DIE_MARK_COLOR,
      // 照搬之前的逻辑
      sourceText: "",
      goodBin: new Set(),
      markBin: new Set(),
      nullBin: ['.'],

      //角度
      ROTATE: 0,

      //提示框
      TIP_X: 0, //提示框的横坐标
      TIP_Y: 0, //提示框的纵坐标
      TIP_TEXT: "", //提示的文本内容
      TIP_VISIABLE: false, //默认提示框的显示状态

      multipleDiesPos: [], //多选的点十字中心集合,
      translate: 0, // 偏移量
      ruler_range:6,// ruler标尺超出占的格数 4个是标尺格数 2格式空白格子,
      picks:[],// 当前die闪烁后，捡起来的die的集合
      isFrameMoving:false,//判断是不是框选中 用来标记mouseup事件和点击事件
    };
  },

  methods: {
    //重置
    resetWafer() {
      //缩放比例
      this.scale = 1;

      //wafer的二维表
      this.row = 0;
      this.column = 0;
      this.tableData = [];

      //canvas宽高
      this.CVS_WIDTH = 0;
      this.CVS_HEIGHT = 0;

      //wafer的实际宽高
      this.WAFER_WIDTH = 0;
      this.WAFER_HEIGHT = 0;

      this.DIE_BORDER_WIDTH = DIE_BORDER_WIDTH;

      // 照搬之前的逻辑
      this.sourceText = "";
      this.goodBin = new Set();
      this.markBin = new Set();
      this.nullBin = new Set();

      //角度
      this.ROTATE = 0;

      //提示框
      this.TIP_X = 0; //提示框的横坐标
      this.TIP_Y = 0; //提示框的纵坐标
      this.TIP_TEXT = ""; //提示的文本内容
      this.TIP_VISIABLE = false; //默认提示框的显示状态
    },

    //加载wafer
    loadWafer() {
      // 初始化旋转方向
      // this.ROTATE = 0;
      // this.translate = 0;
      //准备画布的初始大小
      const w = this.DIE_WIDTH * this.column;
      const h = this.DIE_HEIGHT * this.row;
      // const SIZE = w > h ? w : h;
      // this.CVS_WIDTH = SIZE;
      // this.CVS_HEIGHT = SIZE;
      // 宽高按实际的来算
      this.CVS_WIDTH = w;
      this.CVS_HEIGHT = h;

      this.CVS_PARENT_WIDTH = this.isShowRuler && this.CVS_WIDTH ? this.CVS_WIDTH + this.DIE_WIDTH * 2 * this.ruler_range : this.CVS_WIDTH
      this.CVS_PARENT_HEIGHT = this.isShowRuler && this.CVS_HEIGHT ? this.CVS_HEIGHT + this.DIE_HEIGHT * 2 * this.ruler_range : this.CVS_HEIGHT

      //设置wafer的宽高
      this.WAFER_WIDTH = w;
      this.WAFER_HEIGHT = h;

      //获取wafer层的画布
      const cvs = this.$refs.wafer;
      const ctx = cvs.getContext("2d");
      //获取wafer层的画布
      const cvsi = this.$refs.interactive;
      const ctxi = cvsi.getContext("2d");
      ctxi.clearRect(0, 0, this.CVS_PARENT_WIDTH, this.CVS_PARENT_WIDTH);
      window.setTimeout(() => {
        //清除画布
        ctx.clearRect(0, 0, this.CVS_PARENT_WIDTH, this.CVS_PARENT_WIDTH);
        this.loadRules()
        // //准备waferData
        //行
        for (let rw = 0; rw < this.row; rw++) {
          //列
          for (let co = 0; co < this.column; co++) {
            //在sourceText中的序号
            const waferIndex = rw * this.column + co;

            //单元格坐标
            const x = co * this.DIE_WIDTH;
            const y = rw * this.DIE_HEIGHT;

            //渲染每个die
            Die.renderDie(
              ctx,
              x,
              y,
              this.DIE_WIDTH,
              this.DIE_HEIGHT,
              this.DIE_BORDER_WIDTH,
              this.getCellStatus(this.sourceText[waferIndex])
            );
          }
        }
      }, 0);
    },

    //得到单元格的状态
    getCellStatus(rawText) {  
      if (this.nullBin.has(rawText)) {
        return "#ffffff";
      } else if (this.goodBin.has(rawText)) {
        return this.DIE_GOOD_COLOR;
      } else if(this.markBin.has(rawText)){
        return this.DIE_MARK_COLOR;
      } else {
        return this.DIE_BAD_COLOR;
      }
    },

    //判断是否点击越界
    isOutOfWaferArea(pointPos) {
      return pointPos.x >= this.WAFER_WIDTH || pointPos.y >= this.WAFER_HEIGHT;
    },

    //单击某个单元格时
    handleDieClick(evt) {
      //阻止默认事件
      evt.preventDefault();
      //阻止交互
      if ((!this.isTrace && !this.isCross) || this.isFrameMoving){
        this.isFrameMoving = false;//标记重置
        return
      };
      //获取在canvas上点击的坐标
      const clickPointPos = Util.getCursorPosition(this.$refs.interactive, evt);

      //点击越界直接不显示
      if (this.isOutOfWaferArea(clickPointPos)) {
        CrossPoint.resetCrossPoint(
          this.$refs.interactive,
          this.CVS_WIDTH,
          this.CVS_HEIGHT
        );
        return;
      }

      //点击的坐标转换为die的坐标
      const dieOriginPos = Die.getDieOriginPos(
        clickPointPos,
        this.DIE_WIDTH,
        this.DIE_HEIGHT
      );
      const relativeOriginDie = {
        dieX:+this.transformLoc(`${dieOriginPos.dieX},${dieOriginPos.dieY}`).split(",")[0],
        dieY:+this.transformLoc(`${dieOriginPos.dieX},${dieOriginPos.dieY}`).split(",")[1]
      }
      //die的笛卡尔坐标系
      const dieOriginCasPos = Die.translateDieOriginPos2DieOriginCasPos(
        dieOriginPos,
        this.row,
        this.column
      );
      console.log(
        `笛卡尔坐标系转换后的结果x:${dieOriginCasPos.dieX},y:${dieOriginCasPos.dieY}`
      );

      // if (this.isEdit) {
      //   let index = dieOriginPos.dieY * 1 * this.column + dieOriginPos.dieX * 1;
      //   let picDiePos = {
      //     dieX: dieOriginPos.dieX * 1,
      //     dieY: dieOriginPos.dieY * 1,
      //     dieOriginX:dieOriginCasPos.dieX,
      //     dieOriginY:dieOriginCasPos.dieY,
      //     relativeOriginDieX:relativeOriginDie.dieX,
      //     relativeOriginDieY:relativeOriginDie.dieY,
      //     index: index,
      //     targetCode: null,
      //   };
      //   this.$emit("dieclick", picDiePos);
      // }

      console.log(`原始行:${dieOriginPos.dieX},列:${dieOriginPos.dieY}`);

      //获取die的中心点坐标
      const dieCenterPointPos = Die.getDieCenterPointPos(
        dieOriginPos,
        this.DIE_WIDTH,
        this.DIE_HEIGHT
      );
      if (this.isMultiple) {
        this.multipleDiesPos.push(dieCenterPointPos);
        for (let m = 0; m < this.multipleDiesPos.length; m++) {
          //在对应坐标显示白块
          Multipoint.setMultipoint(
            this.$refs.interactive.getContext("2d"),
            dieCenterPointPos,
            this.DIE_WIDTH,
            this.DIE_HEIGHT
          );
        }
      } else {
        //在对应坐标显示十字线
        CrossPoint.setCrossPoint(
          this.$refs.interactive,
          this.CVS_WIDTH,
          this.CVS_HEIGHT,
          dieCenterPointPos,
          this.DIE_WIDTH,
          this.DIE_HEIGHT,
          this.isTrace,
          this.isCross
        );
      }

      //原坐标位置
      const revertDieOriginPos = Die.revertDieOriginCasPos2DieOriginPos(
        dieOriginCasPos,
        this.row,
        this.column
      );
      console.log(
        `逆算回原坐标后的结果x:${revertDieOriginPos.dieX},y:${revertDieOriginPos.dieY}`
      );

      //配合角度算显示出的坐标
      const dieFixedAxisCasPos =
        Die.translateDieOriginCasPos2DieFixedAxisCasPos(
          dieOriginCasPos,
          this.ROTATE
        );
      console.log(
        `轴固定根据角度旋转笛卡尔坐标系转换后的结果x:${dieFixedAxisCasPos.dieX},y:${dieFixedAxisCasPos.dieY}`
      );

      //反向还原回的笛卡尔坐标系角度
      const revertDieOriginCasPos =
        Die.revertDieFixedAxisCasPos2DieOriginCasPos(
          dieFixedAxisCasPos,
          this.ROTATE
        );
      console.log(
        `反向还原回的笛卡尔坐标系角度的结果x:${revertDieOriginCasPos.dieX},y:${revertDieOriginCasPos.dieY}`
      );

      //显示TIPS
      this.TIP_VISIABLE = this.isTrace;
      this.TIP_TEXT = `X:${this.isShowRuler ? dieOriginPos.dieX : dieFixedAxisCasPos.dieX},Y:${this.isShowRuler ? (this.row - 1 - dieOriginPos.dieY) : dieFixedAxisCasPos.dieY}`;
      this.TIP_X = dieCenterPointPos.x;
      this.TIP_Y = dieCenterPointPos.y;
      const angle = this.ROTATE % 360;
      let r = null;
      let c = null;
      if (angle === 90 || angle === 270) {
        r = this.column;
        c = this.row;
      } else {
        r = this.row;
        c = this.column;
      }

      //追溯
      const dieTracePos = Die.revertDieOriginCasPos2DieOriginPos(
        dieFixedAxisCasPos,
        r,
        c
      );
      console.log(`追溯需要的行列:${dieTracePos.dieX},y:${dieTracePos.dieY}`);
      let index = dieOriginPos.dieY * 1 * this.column + dieOriginPos.dieX * 1;
      //返回选择的坐标
      this.$emit("dieclick", {
        dieOriginPos: dieOriginPos,
        dieOriginCasPos: dieOriginCasPos,
        dieFixedAxisCasPos: dieFixedAxisCasPos,
        dieTracePos: dieTracePos, //追溯页面用
        relativeOriginDie,
        index,
        test: Die.revertDieOriginCasPos2DieOriginPos(dieFixedAxisCasPos, r, c),
      });
    },
    //双击某个单元格时
    dbDieClick(evt) {
      //阻止默认事件
      evt.preventDefault();
      //阻止交互
      if (!this.isTrace && !this.isCross) return;

      //获取在canvas上点击的坐标
      const clickPointPos = Util.getCursorPosition(this.$refs.interactive, evt);

      //点击越界直接不显示
      if (this.isOutOfWaferArea(clickPointPos)) {
        CrossPoint.resetCrossPoint(
          this.$refs.interactive,
          this.CVS_WIDTH,
          this.CVS_HEIGHT
        );
        return;
      }

      //点击的坐标转换为die的坐标
      const dieOriginPos = Die.getDieOriginPos(
        clickPointPos,
        this.DIE_WIDTH,
        this.DIE_HEIGHT
      );

      if (this.isEdit) {
        let index = dieOriginPos.dieY * 1 * this.column + dieOriginPos.dieX * 1;
        let picDiePos = {
          dieX: dieOriginPos.dieX * 1,
          dieY: dieOriginPos.dieY * 1,
          index: index,
          targetCode: null,
        };
        this.$emit("dbClick", picDiePos);
      }
    },
    //右击
    clearSelectDies(evt) {
      const cvs = this.$refs.interactive;
      const ctx = cvs.getContext("2d");
      Multipoint.resetMultipoint(ctx, this.CVS_WIDTH, this.CVS_HEIGHT);
      this.TIP_VISIABLE = false;
      this.multipleDiesPos = [];
      this.$emit('rightClick')
    },

    //设置相应的行列为指定的颜色
    setDieColor(dieX, dieY, fillColor, strokeColor) {
      //获取wafer层的画布
      const cvs = this.$refs.interactive;
      const ctx = cvs.getContext("2d");
      //单元格坐标
      const x = dieX * this.DIE_WIDTH;
      const y = dieY * this.DIE_HEIGHT;
      ctx.clearRect(x-this.DIE_BORDER_WIDTH,y-this.DIE_BORDER_WIDTH,this.DIE_WIDTH+2*this.DIE_BORDER_WIDTH,this.DIE_HEIGHT+2*this.DIE_BORDER_WIDTH)
      //渲染每个die
      Die.renderDie(
        ctx,
        x,
        y,
        this.DIE_WIDTH,
        this.DIE_HEIGHT,
        this.DIE_BORDER_WIDTH,
        fillColor
      );
      Die.renderDieStroke(
        ctx,
        x,
        y,
        this.DIE_WIDTH,
        this.DIE_HEIGHT,
        this.DIE_BORDER_WIDTH,
        strokeColor
      );
    },
    //设置相应的行列为指定的颜色（无边框）
    setRawDieColor(dieX, dieY, fillColor) {
      //获取wafer层的画布
      const cvs = this.$refs.interactive;
      const ctx = cvs.getContext("2d");
      //单元格坐标
      const x = dieX * this.DIE_WIDTH;
      const y = dieY * this.DIE_HEIGHT;
      ctx.clearRect(x-this.DIE_BORDER_WIDTH,y-this.DIE_BORDER_WIDTH,this.DIE_WIDTH+2*this.DIE_BORDER_WIDTH,this.DIE_HEIGHT+2*this.DIE_BORDER_WIDTH)
      //渲染每个die
      Die.renderDie(
        ctx,
        x,
        y,
        this.DIE_WIDTH,
        this.DIE_HEIGHT,
        this.DIE_BORDER_WIDTH,
        fillColor
      );
    },
    //滚动事件
    wheelEvent(event) {
      const step = event.deltaY > 0 ? -0.1 : 0.1;
      if (this.scale + step >= 0.1 && event.ctrlKey) {
        event.preventDefault();
        //ctrl+滚轮缩放
        this.scale += step 
        this.isMove && this.resetDom()
      } else {
        //滚轮滚动wafer图
        // const dom = document.getElementById(this.id);
        // dom.scrollBy({
        //   top: 1000 * step,
        //   behavior: "smooth",
        // });
      }
    },
    //旋转
    handleRotate() {
      this.ROTATE += 90;
      //清空十字选择线,必须要重新选择,因为坐标体系有变化
      CrossPoint.resetCrossPoint(
        this.$refs.interactive,
        this.CVS_WIDTH,
        this.CVS_HEIGHT,
        this.isTrace,
        this.isCross
      );
    },

    //修改
    handleChangeDie() {
      this.setDieColor(1, 1, "red", "#0000ff");
    },

    exportWaferData() {
      const originText = this.sourceText;
      const row = this.row;
      const col = this.column;
      const destWaferData = this.rotateWaferText(
        originText,
        row,
        col,
        this.ROTATE
      );
      let destText = this.getExportMapData(
        destWaferData.BIN_LIST,
        destWaferData.rotateRow,
        destWaferData.rotateCol
      );
      const exportWaferData = {
        BIN_LIST: destText,
        row: destWaferData.rotateRow,
        column: destWaferData.rotateCol,
        fnloc: this.ROTATE,
      };
      this.$emit("handleRotateOutShow", exportWaferData);
    },

    //旋转并输出结果
    rotateWaferText(originText, row, col, angle) {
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
            _i = row - j; //X:列数-原坐标的y
            _j = i; //Y：原坐标的x
          } else if (_angle === 180) {
            //旋转180
            _i = row - i; //X:行数-原坐标的y
            _j = col - j; //Y:列数-原坐标的x 
          } else if (_angle === 270) {
            //旋转270
            //行列数交换
            rotateRow = col;
            rotateCol = row;
            _i = j; //X:原坐标的y
            _j = row - i; //Y:原坐标的x
          }
          //原位置索引
          const index = i * col + j;
          //新位置索引
          const _index = _i * rotateCol + _j;
          //替换指定位置的字符
          destArray[_index] = originText[index];
        }
      }
      //方便添加换行符的数据
      let rotateWaferData = {
        BIN_LIST: destArray.join(""),
        rotateRow: rotateRow,
        rotateCol: rotateCol,
      };
      return rotateWaferData;
    },

    //将图的数据包装成导出的数据 加换行
    getExportMapData(BIN_LIST, Row, Col) {
      //在每行的结尾加入\r\n
      let newBIN_LIST = "";
      for (let i = 0; i < Row * Col; i++) {
        newBIN_LIST += BIN_LIST[i];
        if ((i + 1) % Col === 0) {
          newBIN_LIST += "\n";
        }
      }
      return newBIN_LIST;
    },
    //笛卡尔坐标预览
    setDiePositionShow(dieLoc,showTip) {
      //反向计算出行列
      // const revertDieOriginCasPos =
      //   Die.revertDieFixedAxisCasPos2DieOriginCasPos(
      //     dieFixedAxisCasPos,
      //     this.ROTATE
      //   );
      // //原坐标位置
      // const revertDieOriginPos = Die.revertDieOriginCasPos2DieOriginPos(
      //   revertDieOriginCasPos,
      //   this.row,
      //   this.column
      // );
      const loc = this.transformLoc(dieLoc);//将笛卡尔坐标转换为左上角为原点的坐标
      const dieOriginPos = {
        dieX:+loc.split(",")[0],
        dieY:+loc.split(",")[1]
      }
      this.setPrePositionShow(dieOriginPos,showTip);
    },

    //行列预览
    setPrePositionShow(dieOriginPos,showTip = false) {
      //获取die的中心点坐标
      const dieCenterPointPos = Die.getDieCenterPointPos(
        dieOriginPos, //行列数据（从0开始）
        this.DIE_WIDTH,
        this.DIE_HEIGHT
      );
      const transfer = this.transformLoc(`${dieOriginPos.dieX},${dieOriginPos.dieY}`)
      const transferX = transfer.split(",")[0]
      const transferY = transfer.split(",")[1]
      this.TIP_VISIABLE = showTip;
      if(this.TIP_VISIABLE){
        this.TIP_TEXT = `X:${transferX},Y:${transferY}`
        this.TIP_X = dieCenterPointPos.x
        this.TIP_Y = dieCenterPointPos.y
      }
      //在对应坐标显示十字线
      CrossPoint.setCrossPoint(
        this.$refs.interactive,
        this.CVS_WIDTH,
        this.CVS_HEIGHT,
        dieCenterPointPos,
        this.DIE_WIDTH,
        this.DIE_HEIGHT,
        this.isTrace,
        this.isCross
      );
    },

    //追溯页面的行列预览
    setNewPositionShow(dieOriginPos) {
      //获取原笛卡尔坐标
      const dieOriginCasPos = Die.translateDieOriginPos2DieOriginCasPos(
        dieOriginPos, //行列数据（从0开始）
        this.row,
        this.column
      );
      //转角度之后的笛卡尔坐标
      const dieFixedAxisCasPos =
        Die.translateDieOriginCasPos2DieFixedAxisCasPos(
          dieOriginCasPos,
          this.ROTATE
        );
      let row = this.row;
      let col = this.column;
      if (this.ROTATE === 90 || this.ROTATE === 270) {
        row = this.column;
        col = this.row;
      }
      //新坐标行列
      const revertDieOriginPos = Die.revertDieOriginCasPos2DieOriginPos(
        dieFixedAxisCasPos,
        row,
        col
      );
      this.setPrePositionShow(revertDieOriginPos);
    },

    //多点追溯的预览
    setMultipointShow(dieOriginPos) {
      //模拟数据
      // let dieOriginPos = [
      //   { dieX: 32, dieY: 89 },
      //   { dieX: 40, dieY: 89 },
      //   { dieX: 32, dieY: 82 },
      // ];
      const cvs = this.$refs.interactive;
      const ctx = cvs.getContext("2d");
      Multipoint.resetMultipoint(ctx, this.CVS_WIDTH, this.CVS_HEIGHT);
      let row = this.row;
      let col = this.column;
      if (this.ROTATE === 90 || this.ROTATE === 270) {
        row = this.column;
        col = this.row;
      }

      for (let l = 0; l < dieOriginPos.length; l++) {
        //获取原笛卡尔坐标
        const dieOriginCasPos = Die.translateDieOriginPos2DieOriginCasPos(
          dieOriginPos[l], //行列数据（从0开始）
          this.row,
          this.column
        );
        //转角度之后的笛卡尔坐标
        const dieFixedAxisCasPos =
          Die.translateDieOriginCasPos2DieFixedAxisCasPos(
            dieOriginCasPos,
            this.ROTATE
          );
        //新坐标行列
        const revertDieOriginPos = Die.revertDieOriginCasPos2DieOriginPos(
          dieFixedAxisCasPos,
          row,
          col
        );
        //获取die的中心点坐标
        const dieCenterPointPos = Die.getDieCenterPointPos(
          revertDieOriginPos, //行列数据（从0开始）
          this.DIE_WIDTH,
          this.DIE_HEIGHT
        );

        //在对应坐标显示白块
        Multipoint.setMultipoint(
          ctx,
          dieCenterPointPos,
          this.DIE_WIDTH,
          this.DIE_HEIGHT,
          l + 1
        );
      }
    },
    //绘制标尺
    loadRules(){
      const cvs = this.$refs.ruler;
      const ctx = cvs.getContext("2d");
      if(!ctx || !this.row || !this.column || !this.isShowRuler){
        return
      }
      ctx.clearRect(0, 0, this.CVS_PARENT_WIDTH, this.CVS_PARENT_HEIGHT);
      ctx.beginPath();
      ctx.strokeStyle = "#999"
      ctx.textAlign = 'center';
      ctx.textBaseline = "middle"
      const disX = this.DIE_WIDTH*this.ruler_range
      const disY = this.DIE_HEIGHT*this.ruler_range
      // 绘制X轴
      this.strokeLine(ctx,disX,this.CVS_HEIGHT+disY,this.CVS_PARENT_WIDTH,this.CVS_HEIGHT+disY)
      // 绘制Y轴
      this.strokeLine(ctx,disX,0,disX,this.CVS_HEIGHT+disY)
      // 绘制标尺线加数字
      const rows = this.row + this.ruler_range - 2
      for (let rw = rows; rw >= 0; rw--) {
        const rw_h = (rw + 2) * this.DIE_HEIGHT
        const rw_ruler_dis = this.calcRulerDies(rows - rw,this.DIE_WIDTH)
        this.strokeLine(ctx,disX-rw_ruler_dis,rw_h,disX,rw_h)
        rw_ruler_dis === this.DIE_WIDTH && ctx.fillText((rows - rw),4*this.DIE_WIDTH,rw_h)
        for (let co = 0; co < this.column+this.ruler_range - 1; co++) {
          if(rw === 0){
            const co_w = co * this.DIE_WIDTH+disX
            const co_h = this.CVS_HEIGHT+disY
            const co_ruler_dis = this.calcRulerDies(co,this.DIE_HEIGHT)
            this.strokeLine(ctx,co_w,co_h,co_w,co_h+co_ruler_dis)
            if(co === 0 || co_ruler_dis === this.DIE_HEIGHT){
              ctx.fillText(co,co_w,co_h+2*this.DIE_HEIGHT)
            }
          }
        }
      }
      ctx.stroke();
    },
    // 绘制标尺X轴 Y轴线
    strokeLine(ctx,x1,y1,x2,y2){
      ctx.moveTo(x1,y1)
      ctx.lineTo(x2,y2)
    },
    //标尺的坐标线轴
    calcRulerDies(index,dis){
      let ruler_dis = dis/2
      if(index > 0 && (index%10 === 0 || index%5 === 0)){
        ruler_dis = index%10 === 0 ? dis : 3/4*dis
      }
      return ruler_dis
    },
    // 高亮die并且die在可视区之内
    highDie(dieLoc="0,0"){
      this.lightUpDie(dieLoc)
      this.showDieInSight(dieLoc)
    },
    //点亮die
    lightUpDie(loc='0,0',color="#ffff00"){
      const cvs = this.$refs.interactive;
      const ctx = cvs.getContext("2d");
      if(!cvs || !this.isDieRight(loc)){
        return 
      }
      const x = (+loc.split(",")[0])*this.DIE_WIDTH
      const y = (+loc.split(",")[1])*this.DIE_HEIGHT
    
      ctx.clearRect(x,y,this.DIE_WIDTH,this.DIE_HEIGHT)
      Die.renderDie(
        ctx,
        x,
        y,
        this.DIE_WIDTH,
        this.DIE_HEIGHT,
        this.DIE_BORDER_WIDTH,
        color
      );
    },
    // 高亮pick的die
    highPickDie(dies=[]){
      dies.forEach(v=>{
        this.lightUpDie(v,'#999')
      })
    },
    //判断当前点是否是wafer中的die
    isDieRight(die){
      const x = +die.split(",")[0]
      const y = +die.split(",")[1] 
      return 0 <= x && x < this.column && 0 <= y && y < this.row
    },
    //重置高亮过的所有的点
    resetHighDies(dies=[],picksDie=[]){
      dies.forEach(die=>{
        const waferIndex = +die.split(",")[1] * this.column + (+die.split(",")[0]);
        const color = picksDie.includes(die) ? '#999' : this.getCellStatus(this.sourceText[waferIndex])
        this.lightUpDie(die,color)
      })
    },
    // 当前展示的die显示在可视区区域内
    showDieInSight(loc="0,0"){
      const dom = document.getElementById(this.id)
      if(!this.isMove || !dom){
        return
      }
      const domWidth = dom.offsetWidth - 20
      const domHeight = dom.offsetHeight - 20
      const x0 = +loc.split(",")[0]
      const y0 = +loc.split(",")[1]
      const newDieWidth = this.DIE_WIDTH*this.scale
      const newDieHeight = this.DIE_HEIGHT*this.scale
      let {x:curDieWidth,y:curDieHeight} = this.transformRotateLoc(x0*newDieWidth,y0*newDieHeight,this.CVS_WIDTH*this.scale,this.CVS_HEIGHT*this.scale,this.ROTATE)
      curDieWidth = curDieWidth + (this.isShowRuler ? this.ruler_range : 0)*newDieWidth
      curDieHeight = curDieHeight + (this.isShowRuler ? this.ruler_range : 0)*newDieHeight
      // 可视区中心点的坐标 加上滚动区域 减去标尺占用的距离
      const centerDieWidth = (domWidth - (this.isShowRuler ? this.ruler_range * newDieWidth : 0))/2
      const centerDieHeight = (domHeight - (this.isShowRuler ? this.ruler_range * newDieHeight : 0))/2
      // 临界坐标  最后一个完整点往前移boundaryDie个坐标 超过这个坐标表示需要移动的坐标
      const boundaryDie = 6
      const boundaryDieWidth = boundaryDie * newDieWidth
      const boundaryDieHeight = boundaryDie * newDieHeight
      const boundary_width = (domWidth + dom.scrollLeft) - boundaryDieWidth
      const boundary_height = (domHeight + dom.scrollTop) - boundaryDieHeight
      // 第一个判断条件是超过右边的距离  第二个判读条件是超过左边的距离
      if(curDieWidth >= boundary_width ||  (curDieWidth - dom.scrollLeft  <= boundaryDieWidth)){
        dom.scrollTo({
            left:curDieWidth - centerDieWidth,
            behavior: dom.scrollLeft ? 'smooth' : 'auto'
          }
        )
      }
      if(curDieHeight >= boundary_height || curDieHeight - dom.scrollTop <= boundaryDieHeight){
        dom.scrollTo({
            top:curDieHeight - centerDieHeight,
            behavior: dom.scrollTop ? 'smooth' : 'auto'
          }
        )
      }
    },
    //转换坐标轴的坐标
    transformLoc(dieLoc,direction = this.isShowRuler ? this.orignalAngel : 1) { //direction 0 原点 1左上 2 左下 3 右上 4 右下
      let x = +dieLoc.split(",")[0]
      let y = +dieLoc.split(",")[1]
      const center_x = Math.floor(this.column / 2)
      const center_y = Math.floor(this.row / 2)
      const calcLoc = new Map([
        [0, `${center_x - x},${center_y - y}`],
        [1, `${x},${y}`],
        [2, `${x},${this.row - 1 - y}`],
        [3, `${this.column - 1 - x},${y}`],
        [4, `${this.column - 1 - x},${this.row - 1 - y}`]
      ])
      return calcLoc.get(direction)
    },
    // 根据坐标计算旋转之后的坐标
    transformRotateLoc(x, y, width, height, angle){
      // 计算正方向的中心点坐标
      const centerX = width / 2;
      const centerY = height / 2;
      // 平移坐标系，使正方向中心对应新的原点
      const translatedX = x - centerX;
      const translatedY = y - centerY;
      // 将角度转换为弧度
      const radianAngle = angle * (Math.PI / 180);
      // 计算旋转后的坐标
      const rotatedX = translatedX * Math.cos(radianAngle) - translatedY * Math.sin(radianAngle);
      const rotatedY = translatedX * Math.sin(radianAngle) + translatedY * Math.cos(radianAngle);
      // 将坐标平移回正方向左上角为原点的坐标系
      let newX = rotatedX + centerX;
      let newY = rotatedY + centerY;
      // 由于旋转的是正方向,默认以左上角进行计算坐标,所以需要讲坐标都换算成左上角的
      newX = [90,180].includes(this.ROTATE) ? newX - this.DIE_WIDTH : newX
      newY = [180,270].includes(this.ROTATE) ? newY - this.DIE_HEIGHT : newY
      return { x:newX, y: newY };
    },
    // dom滚动条重新计算 每次旋转之后,需要重新计算
    resetDom(){
      const dom = document.getElementById(this.id)
      if(!dom){
        return
      }
      dom.scrollLeft = 0
      dom.scrollTop = 0
    },
    // 初始化页面数据
    initData(data){
      //设置新的数据
      this.DIE_BORDER_WIDTH = data?.borderWidth ?? DIE_BORDER_WIDTH;
      this.DIE_GOOD_COLOR = data?.goodColor ?? DIE_GOOD_COLOR;
      this.DIE_BAD_COLOR = data?.badColor ?? DIE_BAD_COLOR;
      this.DIE_MARK_COLOR = data?.markColor ?? DIE_MARK_COLOR;

      this.sourceText = data.sourceText;
      this.row = +data.row;
      this.column = +data.column;

      // this.sourceText = data;
      // this.row = row;
      // this.column = column;

      this.goodBin = new Set([...data?.goodBin??[]]);
      this.markBin = new Set([...data?.markBin??[]]);
      this.nullBin =  new Set([...data?.nullBin?? ['.']]);

      this.TIP_VISIABLE = false;
      if(this.row !== this.column){
        this.row > this.column ? this.DIE_WIDTH = Math.round(this.DIE_HEIGHT * (this.row / this.column)) : this.DIE_HEIGHT = Math.round(this.DIE_WIDTH * (this.column / this.row))
      }
      // this.$nextTick(()=>{
      //   this.loadWafer();
      // })
      this.loadWafer();
    },
    // 根据键盘的上下左右键进行移动wafer上面的die
    keyCodeMoveDie(){
      const that = this
	    document.onkeydown = (e) => { //键盘按下事件绑定
        const keys = [37,38,39,40]; // 37:左  38:上  39:右  40:下 
        const e1 = e || event || window.event || arguments.callee.caller.arguments[0]
        const keyCode = e1 && e1.keyCode
        if((!that.isTrace && !that.isCross) || !keys.includes(keyCode) || !that.TIP_TEXT || that.isMultiple){
          return 
        }
        e.stopPropagation()
        e.preventDefault()
        let originX = +that.TIP_TEXT.split(",")[0].substring(2);
        let originY = +that.TIP_TEXT.split(",")[1].substring(2);
        // 将笛卡尔坐标转换为原始行坐标
        let moveX = +that.transformLoc(`${originX},${originY}`).split(",")[0];
        let moveY = +that.transformLoc(`${originX},${originY}`).split(",")[1];
        [37,39].includes(keyCode) ? moveX = moveX + (keyCode === 37 ? -1 : 1) : moveY = moveY + (keyCode === 38 ? -1 : 1)
        if(!that.isDieRight(`${moveX},${moveY}`)){
          return
        }
        // 将原始行的坐标转化为笛卡尔坐标
        const transferX = +that.transformLoc(`${moveX},${moveY}`).split(",")[0];
        const transferY = +that.transformLoc(`${moveX},${moveY}`).split(",")[1];
        that.setDiePositionShow(`${transferX},${transferY}`,true)
        that.$emit("dieclick", {
          dieOriginPos: {dieX:moveX,dieY:moveY},
          relativeOriginDie:{dieX:transferX,dieY:transferY},
          index: moveX + moveY * that.column
        });
      }
    },
    //框选die
    handlemouseDown(event) {
      if (!this.isFrameSelection){
          return
      }
      const canvasDom = document.getElementById(this.id)
      const canvas = canvasDom.getBoundingClientRect();
      const scrollTop = canvasDom.scrollTop
      const scrollLeft = canvasDom.scrollLeft
      const canvasContain = this.$refs.interactive;
      const start_x = event.clientX - canvas.left + scrollLeft;
      const start_y = event.clientY - canvas.top + scrollTop;
      const that = this
      canvasContain.onmousemove = event => {
        const end_x = event.clientX - canvas.left + scrollLeft;
        const end_y = event.clientY - canvas.top + scrollTop;
        that.isFrameMoving = Math.abs(end_x - start_x) > 0 || Math.abs(end_y - start_y) > 0
        const width = Math.abs(start_x/that.scale - end_x/that.scale)
        const height = Math.abs(start_y/that.scale - end_y/that.scale)
        let divElement = document.getElementById("rectangular");
        divElement.style.display = "block";
        divElement.style.width = width + 'px';
        divElement.style.height = height + 'px';
        divElement.style.left = Math.min(start_x/that.scale,end_x/that.scale) + 'px'
        divElement.style.top =  Math.min(start_y/that.scale,end_y/that.scale) + 'px'
      };
      document.onmouseup = event => {
        canvasContain.onmousemove = null
        const end_x = event.clientX - canvas.left + scrollLeft;
        const end_y = event.clientY - canvas.top + scrollTop;
        const ids = ['wafer','interactive','rectangular']
        const isCanvasContainer = ids.includes(event.target.id)
        const divElement = document.getElementById("rectangular"); //移动样式清空
        divElement.style.display = "none";
        if(!isCanvasContainer || event.button === 2 || !that.isFrameSelection || !that.isFrameMoving){// 点击了右键
          return
        }
        const xMin = Math.floor(Math.min(start_x,end_x)/(that.DIE_WIDTH*this.scale)) - (that.isShowRuler ? that.ruler_range : 0)
        const xMax = Math.floor(Math.max(start_x,end_x)/(that.DIE_WIDTH*this.scale)) - (that.isShowRuler ? that.ruler_range : 0)
        const yMin = Math.floor(Math.min(start_y,end_y)/(that.DIE_HEIGHT*this.scale)) - (that.isShowRuler ? that.ruler_range : 0)
        const yMax = Math.floor(Math.max(start_y,end_y)/(that.DIE_HEIGHT*this.scale)) - (that.isShowRuler ? that.ruler_range : 0)
        const frameDie = that.calcDieByLocRange(xMin,xMax,yMin,yMax)
        that.$emit("frameSelect", frameDie);
      };
    },
    // 根据坐标轴范围计算出所有的die
    calcDieByLocRange(minX,maxX,minY,maxY){
      const that = this
      function getCoordinates(X = minX, Y = minY, coordinates=[]) {
        if (X > maxX || Y > maxY) {
          return coordinates;
        }
        const waferIndex = Y * that.column + X;
        // !that.nullBin.has(that.sourceText[waferIndex]) && coordinates.push({ X, Y }); // 这边排除空白的die
        coordinates.push({ dieX:X,dieY:Y,index:waferIndex });
        return   Y < maxY ? getCoordinates(X, Y + 1, coordinates) : getCoordinates(X + 1, minY, coordinates)
      }
      return getCoordinates()
    }
  },

  mounted() {
    //默认加载wafer数据
    // this.row = +this.wafermapdata.row;
    // this.column = +this.wafermapdata.column;
    // this.loadWafer();
    this.initData(this.wafermapdata)
  },
  activated(){
    this.keyCodeMoveDie()
  },
  watch: {
    wafermapdata: {
      handler(newValue, oldValue) {
        this.initData(newValue)
      },
      deep: true
    },
    waferAngle: {
      handler(newValue, oldValue) {
        this.ROTATE = +newValue;
        this.resetDom()
        // this.handleRotate();
        const value = (this.CVS_WIDTH - this.CVS_HEIGHT) / 2;
        this.translate = [90, 270].includes(this.ROTATE)
          ? (this.ROTATE === 270
              ? value > 0
                ? -value
                : Math.abs(value)
              : value) + "px"
          : 0;
      },
    },
  },
};
</script>

<style scoped>
.toolTip {
  pointer-events: none;
  white-space: normal;
  color: black;
}
.rectangular {
  background-color: rgba(235, 239, 243, 0.45);
  position: absolute;
  border: 1px solid rgba(24, 135, 243, 1);
  z-index: 20;
  display: none;
}
</style>
