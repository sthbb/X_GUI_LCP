const images = import.meta.glob("@/assets/eqp_img/*.*", { eager: true });
const floor = images["/src/assets/eqp_img/floor.svg"].default;
// const floorShow = images["/src/assets/eqp_img/floorShow.svg"].default;
// const floor3 = images["/src/assets/eqp_img/floor3.svg"].default;
const wallLeft = images["/src/assets/eqp_img/wall-left.svg"].default;
const wallTop = images["/src/assets/eqp_img/wall-top.svg"].default;
const wallRight = images["/src/assets/eqp_img/wall-right.svg"].default;
const wallDown = images["/src/assets/eqp_img/wall-down.svg"].default;
const monitorRight = images["/src/assets/eqp_img/monitorRight.svg"].default;
const monitorLeft = images["/src/assets/eqp_img/monitorLeft.svg"].default;
const fireHydrant = images["/src/assets/eqp_img/FireHydrant.svg"].default;
const monitor = images["/src/assets/eqp_img/monitor.svg"].default;
const door = images["/src/assets/eqp_img/door.svg"].default;
const window = images["/src/assets/eqp_img/window.svg"].default;
const windowLeft = images["/src/assets/eqp_img/window-left.svg"].default;
const windowRight = images["/src/assets/eqp_img/window-right.svg"].default;
const windowTop = images["/src/assets/eqp_img/window-top.svg"].default;
const windowDown = images["/src/assets/eqp_img/window-down.svg"].default;
const wall = images["/src/assets/eqp_img/wall.svg"].default;
const BackGrind = images["/src/assets/eqp_img/BackGrind.svg"].default;
const WaferSaw = images["/src/assets/eqp_img/WaferSaw.svg"].default;
const DieBond = images["/src/assets/eqp_img/DieBond.svg"].default;
const WireBond = images["/src/assets/eqp_img/WireBond.svg"].default;
const Taping = images["/src/assets/eqp_img/Taping.svg"].default;
const CONNX_ELITE = images["/src/assets/eqp_img/CONNX_ELITE.png"].default;
const CONNX_PLUS = images["/src/assets/eqp_img/CONNX_PLUS.png"].default;
const defaultImg = images["/src/assets/eqp_img/default.png"].default;
const HL_X = images["/src/assets/eqp_img/HL_X.png"].default;
const ICONN_PLUS = images["/src/assets/eqp_img/ICONN_PLUS.png"].default;
const IHAWK_AERO = images["/src/assets/eqp_img/IHAWK_AERO.png"].default;
const PF_TL2 = images["/src/assets/eqp_img/PF_TL2.png"].default;
const Plasma = images["/src/assets/eqp_img/Plasma.png"].default;
const POWER_C = images["/src/assets/eqp_img/POWER_C.png"].default;
const RAPID = images["/src/assets/eqp_img/RAPID.png"].default;
const text = images["/src/assets/eqp_img/text.svg"].default;
const imageList = {
  floor: floor,
  // floorShow: floorShow,
  // floor3: floor3,
  wall: wall,
  wallLeft: wallLeft,
  wallDown: wallDown,
  wallRight: wallRight,
  wallTop: wallTop,
  monitorRight: monitorRight,
  monitorLeft: monitorLeft,
  monitor: monitor,
  fireHydrant: fireHydrant,
  door: door,
  window: window,
  windowLeft: windowLeft,
  windowRight: windowRight,
  windowDown: windowDown,
  windowTop: windowTop,
  BackGrind: BackGrind,
  DieBond: DieBond,
  WireBond: WireBond,
  WaferSaw: WaferSaw,
  Taping: Taping,
  CONNX_ELITE: CONNX_ELITE,
  CONNX_PLUS: CONNX_PLUS,
  defaultImg: defaultImg,
  HL_X: HL_X,
  ICONN_PLUS: ICONN_PLUS,
  IHAWK_AERO: IHAWK_AERO,
  PF_TL2: PF_TL2,
  Plasma: Plasma,
  POWER_C: POWER_C,
  RAPID: RAPID,
  text: text,
};
export default imageList;
