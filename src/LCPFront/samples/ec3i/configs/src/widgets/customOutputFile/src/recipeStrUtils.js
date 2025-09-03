/**
 *
 *   recipe文件帮助类
 *
 */
let base64StrToUint8Array = function(base64Str){
    let binaryStr = window.atob(base64Str);//解码使用base64编码的字符串
    let len = binaryStr.length; //获取长度
    let bytes = new Uint8Array(len);
    for (let i = 0; i < len; i++) {
      bytes[i] = binaryStr.charCodeAt(i);
    } 
    return bytes; 
}

let exportBlobToFile = function(blob,fileName) { 
    if(window.navigator.msSaveOrOpenBlob) { //IE浏览器
        navigator.msSaveBlob(blob, fileName);
    } else { //非IE浏览器
        let link=document.createElement('a');
        link.href=window.URL.createObjectURL(blob);
        link.download=fileName;
        link.style.display="none";
        document.body.appendChild(link);
        link.click();
        window.URL.revokeObjectURL(link.href);
        document.body.removeChild(link);
    }
}
export default {
    saveAsFile(recipeBase64Str,fileName){//c#后台使用JsonConvert.SerializeObject(bytes)得到使用base64编码的字符串        
        let recipeStrToUint8Array = base64StrToUint8Array(recipeBase64Str);
        let blob = new Blob([recipeStrToUint8Array], { type: 'application/octet-stream' });
        exportBlobToFile(blob,fileName);
    }
}