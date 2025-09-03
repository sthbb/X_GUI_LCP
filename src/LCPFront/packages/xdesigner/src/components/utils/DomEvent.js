export class DomEvent {
  static setEventListener(_ele, _eventName, _cb, _options) {
    _ele.removeEventListener(_eventName, _cb);
    _ele.addEventListener(_eventName, _cb.bind(_ele), _options);
  }
}
