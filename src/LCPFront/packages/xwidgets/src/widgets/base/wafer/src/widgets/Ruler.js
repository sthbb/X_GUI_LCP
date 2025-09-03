export default class Ruler {
    // 同时绘制xy轴
    static loadRules(ctx, x1, y1, x2, y2, x3, y3, dieWidth, dieHeight, rulerRange) {
        //清空画布
        ctx.clearRect(0, 0, ctx.canvas.width, ctx.canvas.height)

        const points = [{x: x1, y: y1}, {x: x2, y: y2}, {x: x3, y: y3}]
        const originLoc = this.getOrigin(x1, y1, x2, y2, x3, y3)
        const originLocIndex = points.findIndex(point => point.x === originLoc.x && point.y === originLoc.y)
        const rulerQuadrant = this.getQuadrant(points,originLocIndex)
        switch(originLocIndex){
            case 0:
                this.loadRule(ctx, points[0].x, points[0].y, points[1].x, points[1].y, rulerQuadrant, dieWidth, dieHeight, rulerRange, false)
                this.loadRule(ctx, points[0].x, points[0].y, points[2].x, points[2].y, rulerQuadrant, dieWidth, dieHeight, rulerRange, false)
                break;
            case 1:
                this.loadRule(ctx, points[1].x, points[1].y, points[0].x, points[0].y, rulerQuadrant, dieWidth, dieHeight, rulerRange, false)
                this.loadRule(ctx, points[1].x, points[1].y, points[2].x, points[2].y, rulerQuadrant, dieWidth, dieHeight, rulerRange, false)
                break;
            case 2:
                this.loadRule(ctx, points[2].x, points[2].y, points[0].x, points[0].y, rulerQuadrant, dieWidth, dieHeight, rulerRange, false)
                this.loadRule(ctx, points[2].x, points[2].y, points[1].x, points[1].y, rulerQuadrant, dieWidth, dieHeight, rulerRange, false)
                break;
            default:
                break;
        }
    }

    // 绘制标尺
    static loadRule(ctx, x1, y1, x2, y2, rulerQuadrant, dieWidth, dieHeight, rulerRange, isClear=true) {        
        !!isClear && ctx.clearRect(0, 0, ctx.canvas.width, ctx.canvas.height)
        ctx.beginPath();
        ctx.strokeStyle = "#999";
        ctx.textAlign = "center";
        ctx.textBaseline = "middle";

        // 绘制坐标轴
        this.strokeLine(ctx, x1, y1, x2, y2)
        
        // 绘制标尺线加数字
        if(x1 === x2){// 垂直方向绘制
            const rows = Math.ceil(Math.abs(y1-y2)/dieHeight)-rulerRange+2
            for (let rw = 0; rw <= rows; rw++) {
                const rw_h = y1>y2? y1 - rw * dieHeight: y1 + rw * dieHeight;
                const rw_ruler_dis = this.calcRulerDies(rw, dieWidth);
                const co_ruler_line = (rulerQuadrant === 1 || rulerQuadrant === 4)? x1 - rw_ruler_dis : x1 + rw_ruler_dis
                this.strokeLine(ctx, co_ruler_line, rw_h, x1, rw_h);
                
                const co_ruler_text = (rulerQuadrant === 1 || rulerQuadrant === 4)? x1 - 2 * dieWidth : x1 + 2 * dieWidth
                rw_ruler_dis === dieWidth && ctx.fillText(rw, co_ruler_text, rw_h);
            }
        }else if(y1 === y2){// 水平方向绘制
            const column = Math.ceil(Math.abs(x1-x2)/dieWidth)-rulerRange+2
            for (let co = 0; co <= column; co++) {
                const co_w = x1<x2? x1 + co * dieWidth: x1 - co * dieWidth
                const co_h = y1
                const co_ruler_dis = this.calcRulerDies(co, dieHeight);
                const co_ruler_line = (rulerQuadrant === 1 || rulerQuadrant === 2)? co_h + co_ruler_dis : co_h - co_ruler_dis
                this.strokeLine(ctx, co_w, co_h, co_w, co_ruler_line); 

                if(co === 0 || co_ruler_dis === dieHeight){
                    const co_ruler_text = (rulerQuadrant === 1 || rulerQuadrant === 2)? co_h + 2 * dieHeight : co_h - 2 * dieHeight
                    ctx.fillText(co, co_w, co_ruler_text)
                }                           
            }
        }else{
            throw new Error(`不支持绘制的坐标轴:${x1},${y1},${x2},${y2}`);
        } 

        ctx.stroke();
    }

    // 绘制两点之间的线条
    static strokeLine(ctx, x1, y1, x2, y2) {
        ctx.moveTo(x1, y1);
        ctx.lineTo(x2, y2);
    }

    // 标尺的坐标线轴
    static calcRulerDies(index, dis) {
        let ruler_dis = dis / 2;
        if (index > 0 && (index % 10 === 0 || index % 5 === 0)) {
           ruler_dis = index % 10 === 0 ? dis : (3 / 4) * dis;
        }
        return ruler_dis;
    }

    // 确定xy轴交叉点位置
    static getOrigin(x1, y1, x2, y2, x3, y3) {
        const xValues = [x1, x2, x3];
        const yValues = [y1, y2, y3];
        
        const xOrigin = xValues.find((val, index) => xValues.indexOf(val) !== index);
        const yOrigin = yValues.find((val, index) => yValues.indexOf(val) !== index);
      
        return {x: xOrigin, y: yOrigin};
    }

    // 确定xy轴正方向所在象限
    static getQuadrant(points,originLocIndex){
        const xValues = [points[0].x, points[1].x, points[2].x];
        const yValues = [points[0].y, points[1].y, points[2].y]; 

        const minX = Math.min(...xValues);
        const maxX = Math.max(...xValues);
        const minY = Math.min(...yValues);
        const maxY = Math.max(...yValues);

        if(points[originLocIndex].x === maxX && points[originLocIndex].y === maxY){
            return 2
        }else if(points[originLocIndex].x === maxX && points[originLocIndex].y === minY){
            return 3
        }else if(points[originLocIndex].x === minX && points[originLocIndex].y === minY){
            return 4
        }else{
            //points[originLocIndex].x === minX && points[originLocIndex].y === maxY
            return 1
        }
    }

    //获取旋转后的象限
    static getQuadrantRotate(rulerQuadrant,deg){
        const nextCount = deg/90>4?deg%360/90:deg/90
        return this.getNextItem([1,4,3,2],rulerQuadrant,nextCount)
    }

    // 复制cvs旋转rotate后的内容
    static rotateCanvas(cvs,rotate){
        // 创建新的临时canvas用于旋转
        const tempCvs = document.createElement('canvas')
        tempCvs.width = cvs.width
        tempCvs.height = cvs.height
        const tempCtx = tempCvs.getContext('2d')
  
        // 在临时canvas上绘制旋转后的内容
        tempCtx.translate(tempCvs.width / 2, tempCvs.height / 2)      
        tempCtx.rotate(rotate * Math.PI / 180); // 例：顺时针旋转270度 
  
        const tempW = rotate===0?-tempCvs.width/2:-tempCvs.height/2
        const tempH = rotate===0?-tempCvs.height/2:-tempCvs.width/2
        tempCtx.drawImage(cvs, tempW, tempH)
        return tempCvs
    }

    //获取指定元素的下X个元素(未找到会返回数组第一个元素)
    static getNextItem(arr,target,nextCount){
        const targetIndex = arr.indexOf(target)
        const next = (targetIndex + 1 + arr.length + nextCount)%arr.length
        const nextIndex = next===0?arr.length - 1 : next - 1 
        return arr[nextIndex]
    }
}