// import { Hooks } from "@lcp/xrenderer";
// const { I18n } = Hooks;
// const { t } = I18n.useTranslate();

export default class Die {
  //渲染修改后Die得边框
  static renderDieStroke(
    canvasContext,
    x,
    y,
    width,
    height,
    borderWidth,
    strokeColor
  ) {
    //stroke宽度
    canvasContext.lineWidth = borderWidth;
    //获取好点坏点空点的颜色
    canvasContext.strokeStyle = strokeColor;
    //绘制边缘小方格
    canvasContext.strokeRect(
      x + borderWidth,
      y + borderWidth,
      width - 2 * borderWidth,
      height - 2 * borderWidth
    );
  }

  static renderDie(canvasContext, x, y, width, height, borderWidth, fillColor) {
    //获取好点坏点空点的颜色
    canvasContext.fillStyle = fillColor;
    //渲染die
    canvasContext.fillRect(
      x + borderWidth,
      y + borderWidth,
      width - 2 * borderWidth,
      height - 2 * borderWidth
    );
  }

  //获取die的中心坐标
  static getDieCenterPointPos(dieOriginPos, cellWidth, cellHeight) {
    //点击的行列坐标
    const { dieX, dieY } = dieOriginPos;
    //十字中心点的坐标
    return {
      x: dieX * cellWidth + cellWidth / 2,
      y: dieY * cellHeight + cellHeight / 2,
    };
  }

  //获取die的坐标
  static getDieOriginPos(pointPos, cellWidth, cellHeight) {
    //原坐标转die坐标
    return {
      dieX: parseInt(pointPos.x / cellWidth),
      dieY: parseInt(pointPos.y / cellHeight),
    };
  }

  //传入的是以左上角为原点的坐标，传出的是笛卡尔坐标按照行列来算
  static translateDieOriginPos2DieOriginCasPos(
    dieOriginPos,
    waferRow,
    waferColumn
  ) {
    //行列
    const { dieX: originDieX, dieY: originDieY } = dieOriginPos;

    //转换后的行列
    let originCasDieX = null;
    let originCasDieY = null;

    //无行中心0点
    if (waferColumn % 2 === 0) {
      //水平中线
      const hHalf = waferColumn / 2;
      if (originDieX < hHalf) {
        originCasDieX = originDieX - hHalf;
      }
      //>=hHalf
      else {
        //需要+1
        originCasDieX = originDieX - hHalf + 1;
      }
    } else {
      //算中心方格横序号0开始
      const centerDieX = parseInt(waferColumn / 2);
      //转换的横坐标
      originCasDieX = originDieX - centerDieX;
    }

    //无行列心0点
    if (waferRow % 2 === 0) {
      //垂直中线
      const vHalf = waferRow / 2;
      if (originDieY < vHalf) {
        originCasDieY = (originDieY - vHalf) * -1;
      }
      //>=vHalf
      else {
        //需要+1
        originCasDieY = (originDieY - vHalf + 1) * -1;
      }
    } else {
      //算中心方格纵序号0开始
      const centerDieY = parseInt(waferRow / 2);
      //转换的纵坐标
      originCasDieY = (originDieY - centerDieY) * -1;
    }

    //originCasDieX,originCasDieY
    return {
      dieX: originCasDieX,
      dieY: originCasDieY,
    };
  }

  //获取坐标轴固定的笛卡尔坐标系坐标点
  static translateDieOriginCasPos2DieFixedAxisCasPos(dieOriginCasPos, angle) {
    //对角度进行化简
    const _angle = angle % 360;
    if (_angle === 0) {
      return {
        dieX: dieOriginCasPos.dieX,
        dieY: dieOriginCasPos.dieY,
      };
    } else if (_angle === 90) {
      return {
        dieX: dieOriginCasPos.dieY,
        dieY: dieOriginCasPos.dieX * -1,
      };
    } else if (_angle === 180) {
      return {
        dieX: dieOriginCasPos.dieX * -1,
        dieY: dieOriginCasPos.dieY * -1,
      };
    } else if (_angle === 270) {
      return {
        dieX: dieOriginCasPos.dieY * -1,
        dieY: dieOriginCasPos.dieX,
      };
    } else {
      // throw new Error(t("wafer_rotate_angle"));
      throw new Error("wafer_rotate_angle");
    }
  }

  //反算笛卡尔到原坐标
  static revertDieOriginCasPos2DieOriginPos(
    dieOriginCasPos,
    waferRow,
    waferColumn
  ) {
    const { dieX: originCasDieX, dieY: originCasDieY } = dieOriginCasPos;
    if (originCasDieX === 0 && waferColumn % 2 === 0) {
      // throw new Error(t("wafer_row_error"));
      throw new Error("wafer_row_error");
    }
    if (originCasDieY === 0 && waferRow % 2 === 0) {
      // throw new Error(t("wafer_column_error"));
      throw new Error("wafer_column_error");
    }
    const halfDieX = parseInt(waferColumn / 2);
    if (originCasDieX > halfDieX || originCasDieX < -halfDieX) {
      // throw new Error(t("wafer_x_bounds"));
      throw new Error("wafer_x_bounds");
    }
    const halfDieY = parseInt(waferRow / 2);
    if (originCasDieY > halfDieY || originCasDieY < -halfDieY) {
      // throw new Error(t("wafer_y_bounds"));
      throw new Error("wafer_y_bounds");
    }

    //准备数据
    //转换前的行列
    let originDieX = null;
    let originDieY = null;
    if (waferColumn % 2 === 0) {
      //水平中线
      const hHalf = waferColumn / 2;
      if (originCasDieX < 0) {
        originDieX = originCasDieX + hHalf;
      }
      //>0
      else {
        //需要+1
        originDieX = originCasDieX + hHalf - 1;
      }
    } else {
      //算中心方格横序号0开始
      const centerDieX = parseInt(waferColumn / 2);
      //转换的横坐标
      originDieX = originCasDieX + centerDieX;
    }

    //无行列心0点
    if (waferRow % 2 === 0) {
      //垂直中线
      const vHalf = waferRow / 2;
      if (originCasDieY < 0) {
        originDieY = originCasDieY * -1 + vHalf - 1;
      }
      //>0
      else {
        //需要+1
        originDieY = originCasDieY * -1 + vHalf;
      }
    } else {
      //算中心方格纵序号0开始
      const centerDieY = parseInt(waferRow / 2);
      //转换的纵坐标
      originDieY = originCasDieY * -1 + centerDieY;
    }

    return {
      dieX: originDieX,
      dieY: originDieY,
    };
  }

  //反向算法
  static revertDieFixedAxisCasPos2DieOriginCasPos(dieFixedAxisCasPos, angle) {
    //对角度进行化简
    const _angle = angle % 360;
    if (_angle === 0) {
      return {
        dieX: dieFixedAxisCasPos.dieX,
        dieY: dieFixedAxisCasPos.dieY,
      };
    } else if (_angle === 90) {
      return {
        dieX: dieFixedAxisCasPos.dieY * -1,
        dieY: dieFixedAxisCasPos.dieX,
      };
    } else if (_angle === 180) {
      return {
        dieX: dieFixedAxisCasPos.dieX * -1,
        dieY: dieFixedAxisCasPos.dieY * -1,
      };
    } else if (_angle === 270) {
      return {
        dieX: dieFixedAxisCasPos.dieY,
        dieY: dieFixedAxisCasPos.dieX * -1,
      };
    } else {
      throw new Error(`不支持该旋转角度的运算:${angle}`);
    }
  }
}
