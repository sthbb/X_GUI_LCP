import { watch } from "vue";
import { useColorMode } from "@vueuse/core";

/**@class  ThemeBg */
export class ThemeBg {
  /**
   * MODES
   */
  static MODES = {
    xnebula: "xnebula",
    light: "light",
    dark: "dark",
    old :"old",
    green :"green",
    "industry-green":"industryGreen",
    "industry-blue":"industryBlue"
  };
  /**
   *
   * @returns 获得当前的主题
   */
  static useTheme() {
    const mode = useColorMode({
      attribute: "theme",
      modes: {
        ...ThemeBg.MODES,
      },
    });

    //同步全局样式
    watch(
      mode,
      (newVal, oldVal) => {
        if (newVal !== oldVal) {
          // console.log(1111)
          // const htmlElement = document.querySelector("html");
          // htmlElement.className = newVal;
          
          // htmlElement.setAttribute('style', `--baseColor: ${ newVal === 'dark' ? '#CFD3DC' : '#303133' }`);
          // htmlElement.setAttribute('style', `--baseBgColor: ${ newVal === 'dark' ? '#141414' : '#fff' }`);
        }
      },
      {
        immediate: true,
      }
    );

    return mode;
  }
}
