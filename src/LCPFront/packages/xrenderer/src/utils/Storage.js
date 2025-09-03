//存储
export class Storage {
  static setItem(key, value) {
    if (value === null || value === undefined) {
      return window.localStorage.setItem(key, value);
    }
    return window.localStorage.setItem(key, JSON.stringify(value));
  }
  static getItem(key) {
    const item = window.localStorage.getItem(key);
    if (item === null || item === undefined) {
      return item;
    }
    if (item === "undefined") {
      return undefined;
    }
    return JSON.parse(item);
  }
  static removeItem(key) {
    return window.localStorage.removeItem(key);
  }
}
