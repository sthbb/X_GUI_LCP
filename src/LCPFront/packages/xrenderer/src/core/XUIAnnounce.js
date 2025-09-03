if (!window._widgets) {
  window._widgets = new Map();
}
if (!window._pages) {
  window._pages = new Map();
}

export class XUIAnnounce {
  static set widgets(val) {
    window._widgets = val;
  }
  static get widgets() {
    return window._widgets;
  }
  static set pages(val) {
    window._pages = val;
  }
  static get pages() {
    return window._pages;
  }
  static hasWidget(key) {
    return XUIAnnounce.widgets.has(key);
  }
  static setWidget(key, widget) {
    XUIAnnounce.widgets.set(key, widget);
  }
  static getWidgets() {
    return XUIAnnounce.widgets;
  }
  static hasPage(key) {
    return XUIAnnounce.pages.has(key);
  }
  static setPage(key, page) {
    XUIAnnounce.pages.set(key, page);
  }
  static getPages() {
    return XUIAnnounce.pages;
  }
}
