//多选坐标
export default class Multipoint {
  //
  static setMultipoint(canvas, pointPos, rectWidth, rectHeight, fillText) {
    canvas.fillStyle = "rgba(255, 255, 255, 0.7)";

    //绘制边缘小方格
    canvas.strokeRect(
      pointPos.x - rectWidth / 2,
      pointPos.y - rectHeight / 2,
      rectWidth,
      rectHeight
    );

    //绘制小方格
    canvas.fillRect(
      pointPos.x - rectWidth / 2,
      pointPos.y - rectHeight / 2,
      rectWidth,
      rectHeight
    );
    if (fillText != null) {
      canvas.fillStyle = "black";
      canvas.fillText(
        fillText,
        pointPos.x - rectWidth / 2 + 2,
        pointPos.y - rectHeight / 2 + 9
      );
      canvas.font = "10px 微软雅黑";
    }
  }

  //重置多点（清空上一次的选择）
  static resetMultipoint(canvas, cvsWidth, cvsHeight) {
    //清屏
    canvas.clearRect(0, 0, cvsWidth, cvsHeight);
    canvas.beginPath();
  }
}
