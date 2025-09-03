export default class Util {
  //获取坐标位置
  static getCursorPosition(canvas, evt) {
    let style = window.getComputedStyle(canvas, null);
    let boxSiZing =
      style.MozBoxSizing || style.WebkitBoxSizing || style.boxSizing;
    let borderLeft = parseFloat(style["borderLeftWidth"]);
    let borderTop = parseFloat(style["borderTopWidth"]);
    let paddingLeft = parseFloat(style["paddingLeft"]);
    let paddingTop = parseFloat(style["paddingTop"]);
    let cssWidth = parseFloat(style["width"]);
    let cssHeight = parseFloat(style["height"]);
    if (~boxSiZing.indexOf("border")) {
      cssWidth -= borderLeft + paddingLeft;
      cssHeight -= borderTop + paddingTop;
    } else if (~boxSiZing.indexOf("padding")) {
      cssWidth -= paddingLeft;
      cssHeight -= paddingTop;
    }
    let scaleX = canvas.width / cssWidth; // 水平方向的缩放因子
    let scaleY = canvas.height / cssHeight; // 垂直方向的缩放因子

    let x = evt.offsetX;
    let y = evt.offsetY;
    if (!/Firefox/i.test(navigator.userAgent)) {
      /* firefox 中 offset{X,Y} 不包括 border */
      x -= borderLeft;
      y -= borderTop;
    }
    x -= paddingLeft;
    y -= paddingTop;

    x *= scaleX;
    y *= scaleY;
    return {
      x: x,
      y: y,
    };
  }
}
