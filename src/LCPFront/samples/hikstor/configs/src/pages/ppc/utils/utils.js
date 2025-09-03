const numAdd = (num1,num2) => {// 两个浮点数求和
    let r1,r2,m;
    try{
        r1 = num1.toString().split('.')[1].length;
        r2=num2.toString().split(".")[1].length;
    }catch(e){
        r1 = 0;
        r2=0;
    }
    m=Math.pow(10,Math.max(r1,r2));
    return Math.round(num1*m+num2*m)/m;
}

const numSubtract = (num1,num2) => {// 两个浮点数相减
    let r1,r2,m,n;
    try{
      r1 = num1.toString().split('.')[1].length;
      r2=num2.toString().split(".")[1].length;
    }catch(e){
      r1 = 0;
      r2=0;
    }
    m=Math.pow(10,Math.max(r1,r2));
    n=(r1>=r2)?r1:r2;
    return Number((Math.round(num1*m-num2*m)/m).toFixed(n));
}
export {
    numAdd,
    numSubtract
}