<template>
  <div
    ref="container1"
    class="theme"
    :style="{ height: height, 'margin-top': '30px' }"
  ></div>
</template>
<script setup>
import * as echarts from "echarts";
import { Hooks, Utils } from "@lcp/xrenderer";
import { GetEqpCountReport } from "./api";
import { ref, onMounted, nextTick } from "vue";
import CNotification from "@/widgets/__notification/index.js";

const { I18n } = Hooks;
const { request, Auth } = Utils;
const { t } = I18n.useTranslate();
let eqpCount = ref([]);
let rcpHistCount = ref([]);
let rcpSpecCount = ref([]);
let rcpCount = ref([]);
let height = window.innerHeight - 150 + "px";

onMounted(() => {
  window.onresize = () => {
    height = window.innerHeight - 150 + "px";
  };
  // nextTick(() => {
  //   getCount();

  // });
  let newPromise = new Promise((resolve) => {
    resolve();
  });
  newPromise.then(() => {
    getCount();
  });
});

const getCount = () => {
  request({
    method: "get",
    url: GetEqpCountReport,
  }).then((res) => {
    // console.log('rrrrrrrr',res.ON_LINE)
    let eqpList = res.data.ON_LINE;
    let rcpHistList = res.data.RECIPE_HIST_CUNT;
    let rcpSpecList = res.data.RECIPE_SPEC_CUNT;
    let rcpList = res.data.RECIPE_CUNT;
    for (var p in eqpList) {
      eqpCount.value.push(eqpList[p].Count);
    }
    for (var p in rcpHistList) {
      rcpHistCount.value.push(rcpHistList[p].Count);
    }
    for (var p in rcpSpecList) {
      rcpSpecCount.value.push(rcpSpecList[p].Count);
    }
    for (var p in rcpList) {
      rcpCount.value.push(rcpList[p].Count);
    }
    drawChart();
  });
};

const container1 = ref();
//画图
const drawChart = () => {
  //container1.value;
  // console.log(container1,'container1');
  //var myChart = echarts.init(document.getElementById("container1"));
  var myChart = echarts.init(container1.value);

  var option;
  var app = {};
  const posList = [
    "left",
    "right",
    "top",
    "bottom",
    "inside",
    "insideTop",
    "insideLeft",
    "insideRight",
    "insideBottom",
    "insideTopLeft",
    "insideTopRight",
    "insideBottomLeft",
    "insideBottomRight",
  ];
  app.configParameters = {
    rotate: {
      min: -90,
      max: 90,
    },
    align: {
      options: {
        left: "left",
        center: "center",
        right: "right",
      },
    },
    verticalAlign: {
      options: {
        top: "top",
        middle: "middle",
        bottom: "bottom",
      },
    },
    position: {
      options: posList.reduce(function (map, pos) {
        map[pos] = pos;
        return map;
      }, {}),
    },
    distance: {
      min: 0,
      max: 100,
    },
  };
  app.config = {
    rotate: 90,
    align: "left",
    verticalAlign: "middle",
    position: "insideBottom",
    distance: 15,
    onChange: function () {
      const labelOption = {
        rotate: app.config.rotate,
        align: app.config.align,
        verticalAlign: app.config.verticalAlign,
        position: app.config.position,
        distance: app.config.distance,
      };
      myChart.setOption({
        series: [
          {
            label: labelOption,
          },
          {
            label: labelOption,
          },
          {
            label: labelOption,
          },
          {
            label: labelOption,
          },
        ],
      });
    },
  };
  const labelOption = {
    show: true,
    position: app.config.position,
    distance: app.config.distance,
    align: app.config.align,
    verticalAlign: app.config.verticalAlign,
    rotate: app.config.rotate,
    fontSize: 15,
    rich: {
      name: {},
    },
  };
  option = {
    tooltip: {
      trigger: "axis",
      axisPointer: {
        type: "shadow",
      },
    },
    legend: {
      data: [
        t("tb_menu_recipenumber"),
        t("tb_menu_maintainparameternumber"),
        t("tb_menu_procedureaudits"),
        t("tb_menu_onlinemachines"),
      ],
    },
    toolbox: {
      show: true,
      orient: "vertical",
      left: "right",
      top: "center",
      feature: {
        mark: { show: true },
        dataView: { show: true, readOnly: false },
        magicType: { show: true, type: ["line", "bar", "stack"] },
        restore: { show: true },
        saveAsImage: { show: true },
      },
    },
    xAxis: [
      {
        type: "category",
        axisTick: { show: false },
        data: [
          "8#DB",
          "8#WB",
          "10#DB",
          "10#WB",
          "headquartersDB",
          "headquartersWS",
          "headquartersWB",
        ],
      },
    ],
    yAxis: [
      {
        type: "value",
      },
    ],
    series: [
      {
        name: t("tb_menu_recipenumber"),
        type: "bar",
        barGap: 0,
        label: labelOption,
        emphasis: {
          focus: "series",
        },
        data: rcpHistCount.value,
      },
      {
        name: t("tb_menu_maintainparameternumber"),
        type: "bar",
        label: labelOption,
        emphasis: {
          focus: "series",
        },
        data: rcpSpecCount.value,
      },
      {
        name: t("tb_menu_procedureaudits"),
        type: "bar",
        label: labelOption,
        emphasis: {
          focus: "series",
        },
        data: rcpCount.value,
      },
      {
        name: t("tb_menu_onlinemachines"),
        type: "bar",
        label: labelOption,
        emphasis: {
          focus: "series",
        },
        data: eqpCount.value,
      },
    ],
  };
  if (option && typeof option === "object") {
    myChart.setOption(option);
  }
};
</script>

<style lang="scss" scoped>
.theme {
  ::v-deep div {
    color: var(--el-text-color-regular) !important;
    background: var(--el-bg-color) !important;
    border-color: var(--el-border-color);
  }
  ::v-deep textarea {
    background: var(--el-bg-color) !important;
    color: var(--el-text-color-regular) !important;
    border-color: var(--el-border-color);
  }
  ::v-deep h4 {
    color: var(--el-text-color-regular) !important;
  }
}
</style>
