/**@class TypeChecker */
export class TypeChecker {
  //isText
  static isText(input) {
    return (
      input === null ||
      typeof input === "bigint" ||
      typeof input === "boolean" ||
      typeof input === "number" ||
      typeof input === "string" ||
      typeof input === "undefined"
    );
  }
  //isTpl
  static isTpl(input) {
    return input?.ctype === "tpl";
  }
  //isArray
  static isArray(input) {
    return Array.isArray(input);
  }
  //isPromise
  static isPromise(p) {
    return p && Object.prototype.toString.call(p) === "[object Promise]";
  }
}
