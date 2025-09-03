<template>
  <ul class="c-theme-images">
    <div
      class="image-item"
      style="display: flex"
      v-for="(area, index) of areaInfo"
      :key="index"
    >
      <div
        :class="['image-select-box', { active: area.isShow }]"
        @click="areaClick(area)"
      >
        <el-icon v-if="area.isShow"><Check /></el-icon>
      </div>
      <button
        :style="{
          backgroundColor: `${area.isShow ? area.color : '#CCCCCC'}`,
          width: '80px',
          height: '20px',
          borderRadius: '3px',
          fontSize: '14px',
          textAlign: 'center',
          border: 'white',
        }"
        :href="`${'javascript:' + area.parentId ? area.areaId : area.parentId}`"
        @click="scrollIntoSpecifiedArea(area.areaId)"
      >
        {{ area.label }}
      </button>
    </div>
  </ul>
</template>

<script setup>
import {
  computed,
  inject,
  onMounted,
  ref,
  onUnmounted,
  nextTick,
  watch,
} from "vue";
import XEUtils from "xe-utilS";
import { cloneDeep } from "lodash-es";

//舞台数据
const stageData = inject("stageData");
//定位方法
const scrollIntoSpecifiedArea = inject("scrollIntoSpecifiedArea");

let rawStageData = cloneDeep(stageData.value);

const arrayDistinctAndSort = (val) => {
  let unique = [];
  const arr = cloneDeep(val);
  for (const item of arr) {
    let a = unique.find((v) => v.areaId == item.regionId);
    if (a) {
    } else {
      unique.push({
        label: item.regionId,
        areaId: item.regionId,
        type: "region",
        color: item.regionColor,
        parentId: null,
        isShow: true,
      });
    }
  }
  for (const item of arr) {
    let a = unique.find((v) => v.areaId == item.laneId);
    if (a) {
    } else {
      unique.push({
        label: item.regionId + "~" + item.laneId,
        areaId: item.laneId,
        type: "lane",
        color: item.laneColor,
        parentId: item.regionId,
        isShow: true,
      });
    }
  }
  //过滤编号为空的
  unique = unique.filter((v) => v.areaId != "");
  //排序
  unique = XEUtils.orderBy(unique, [["label", "asc"]]);
  return unique;
};

onUnmounted(() => {
  stageData.value = rawStageData;
});

const areaInfo = ref([]);

const areaClick = (area) => {
  if (area.type == "lane") {
    let region = areaInfo.value.find((v) => v.areaId == area.parentId);
    console.log(region);
    areaInfo.value.forEach((element) => {
      if (element.areaId == area.areaId && region.isShow) {
        element.isShow = !element.isShow;
      }
    });
  } else {
    let regionShow = area.isShow;
    areaInfo.value.forEach((element) => {
      if (element.areaId == area.areaId || element.parentId == area.areaId) {
        element.isShow = !regionShow;
      }
    });
  }
  filterStageDataFun();
};
const filterStageDataFun = () => {
  let showArea = areaInfo.value.filter((v) => v.isShow == true);
  let showRegion = showArea.filter((v) => v.type == "region");
  let showLane = showArea.filter((v) => v.type == "lane");
  let tempRegionData1 = rawStageData.layers[0].children.filter((v) => {
    if (v.dtype == "door") {
      return true;
    } else if (showRegion.find((region) => region.areaId == v.regionId)) {
      return true;
    } else {
      return false;
    }
  });
  let tempLaneData1 = tempRegionData1.filter((v) => {
    if (v.dtype == "door") {
      return true;
    } else if (
      showLane.find((lane) => lane.areaId == v.laneId || v.laneId == "")
    ) {
      return true;
    } else {
      return false;
    }
  });
  let tempRegionData2 = rawStageData.layers[2].children.filter((v) => {
    if (showRegion.find((region) => region.areaId == v.regionId)) {
      return true;
    } else {
      return false;
    }
  });
  let tempLaneData2 = tempRegionData2.filter((v) => {
    if (showLane.find((lane) => lane.areaId == v.laneId || v.laneId == "")) {
      return true;
    } else {
      return false;
    }
  });

  stageData.value.layers[0].children = tempLaneData1;
  stageData.value.layers[2].children = tempLaneData2;
};
watch(stageData, () => {
  rawStageData = cloneDeep(stageData.value);
  areaInfo.value = arrayDistinctAndSort(
    Object.keys(rawStageData).length > 0 ? rawStageData.layers[0].children : []
  );
});
onMounted(() => {
  rawStageData = cloneDeep(stageData.value);
  areaInfo.value = arrayDistinctAndSort(
    Object.keys(rawStageData).length > 0 ? rawStageData.layers[0].children : []
  );
});
</script>

<style lang="scss" scoped>
ul {
  white-space: normal;
  list-style: none;
  position: absolute;
  left: 10px;
  top: 10px;
  color: black;
  padding: 0;
  border-radius: 8px;
  // border: 1px solid rgb(178, 233, 233);
  opacity: 0.9;
  padding: 0;
  background-color: white;
  z-index: 2000;
  margin: 0;
  li {
    margin: 4px;
    text-align: center;
    -webkit-user-select: none;
  }
}
.c-theme-images {
  .image-item {
    display: inline-flex;
    align-items: center;
    margin-left: 5px;
    margin-bottom: 8px;
    .image-select-box {
      width: 14px;
      height: 14px;
      display: inline-flex;
      align-items: center;
      justify-content: center;
      text-align: center;
      border: 1px solid var(--el-color-primary);
      border-radius: 50%;
      color: #fff;
      font-size: 11px;
      margin-right: 5px;
      cursor: pointer;
      &.active {
        background-color: var(--el-color-primary);
        color: #fff;
      }
    }
  }
}
</style>
