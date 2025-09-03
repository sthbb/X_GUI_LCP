import { provide, inject } from "vue";
const COTEXT_KEY = "COTEXT_KEY";
export class DesignerContext {
  static createContext(context) {
    return provide(COTEXT_KEY, context);
  }
  static appendToContext(_key, _value) {
    const _context = inject(COTEXT_KEY);
    _context[_key] = _value;
    return _context;
  }
  static useContext() {
    return inject(COTEXT_KEY);
  }
}
