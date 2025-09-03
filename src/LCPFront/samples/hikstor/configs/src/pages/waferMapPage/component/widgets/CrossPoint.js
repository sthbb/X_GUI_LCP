//十字线坐标
export default class CrossPoint {
  //显示十字焦点
  static setCrossPoint(
    canvas,
    cvsWidth,
    cvsHeight,
    pointPos,
    rectWidth,
    rectHeight,
    isTrace,
    isCross
  ) {
    const cvs = canvas;
    const ctx = cvs.getContext("2d");
    if (isCross || isTrace) {
      //清屏
      ctx.clearRect(0, 0, cvsWidth, cvsHeight);
      ctx.beginPath();
    }

    if (isCross) {
      ctx.lineWidth = 2;
      ctx.strokeStyle = "#0000ff";

      ctx.moveTo(pointPos.x, 0);
      ctx.lineTo(pointPos.x, cvsHeight);

      ctx.moveTo(0, pointPos.y);
      ctx.lineTo(cvsWidth, pointPos.y);

      ctx.stroke();
    }
    if (isTrace) {
      ctx.fillStyle = "rgba(255, 255, 255, 0.8)";
      // //绘制边缘小方格
      // ctx.strokeRect(
      //   pointPos.x - rectWidth / 2,
      //   pointPos.y - rectHeight / 2,
      //   rectWidth,
      //   rectHeight
      // );

      //绘制小方格
      ctx.fillRect(
        pointPos.x - rectWidth / 2,
        pointPos.y - rectHeight / 2,
        rectWidth,
        rectHeight
      );
    }
  }

  //重置十字焦点
  static resetCrossPoint(canvas, cvsWidth, cvsHeight) {
    const cvs = canvas;
    const ctx = cvs.getContext("2d");

    // window.setTimeout(() => {
    //   //清屏
    //   ctx.clearRect(0, 0, cvsWidth, cvsHeight);
    //   ctx.beginPath();
    // });
    //清屏
    ctx.clearRect(0, 0, cvsWidth, cvsHeight);
    ctx.beginPath();
  }
}
