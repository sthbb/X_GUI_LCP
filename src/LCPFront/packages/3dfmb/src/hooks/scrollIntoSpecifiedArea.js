import { ElMessage } from "element-plus";
import { isEmpty } from "lodash-es";
const scrollIntoSpecifiedArea = (areaId) => {
  if (!isEmpty(areaId)) {
    let element = document.getElementById(areaId);
    if (!element) {
      element = document.getElementsByName(areaId)[0];
    }
    element.scrollIntoView({
      behavior: "smooth",
      block: "start",
      inline: "nearest",
    });
  } else {
    ElMessage.warning("传入区域为空");
  }
};
export { scrollIntoSpecifiedArea };
