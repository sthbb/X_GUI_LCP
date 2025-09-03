import { ref } from "vue";
import { ElMessage } from "element-plus";
import { cloneDeep } from "lodash-es";

export function useTimeTravel(drawerData, travelMaxStep) {
  const travelMaxStepRef = ref(travelMaxStep);
  const operateStackRef = ref([]);
  const currentOperateCursorRef = ref(-1);

  function setTravelMaxStep(travelMaxStep) {
    travelMaxStepRef.value = travelMaxStep;
    limitMaxStep();
  }

  function resetTimeTravelStack() {
    currentOperateCursorRef.value = -1;
    operateStackRef.value = [];
  }

  function resetTimeTravel() {
    resetTimeTravelStack();
    recordCurrentStateSnapshot();
  }

  function limitMaxStep() {
    const maxStep = travelMaxStepRef.value;
    if (operateStackRef.value.length > maxStep) {
      operateStackRef.value.shift();
      currentOperateCursorRef.value = maxStep - 1;
    }
  }

  function recordCurrentStateSnapshot() {
    limitMaxStep();
    // operateStackRef.value.splice(currentOperateCursorRef.value + 1);
    operateStackRef.value.push(cloneDeep(drawerData.value));
    currentOperateCursorRef.value++;
  }

  function undoRecord() {
    currentOperateCursorRef.value--;
    if (currentOperateCursorRef.value <= -1) {
      currentOperateCursorRef.value++;
      ElMessage.warning("已撤销到最后一步");
    } else {
      drawerData.value.layers = cloneDeep(
        operateStackRef.value[currentOperateCursorRef.value].layers
      );
    }
  }

  function redoRecord() {
    currentOperateCursorRef.value++;
    if (currentOperateCursorRef.value > operateStackRef.value.length - 1) {
      currentOperateCursorRef.value--;
      ElMessage.warning("已重做到最后一步");
    } else {
      drawerData.value.layers = cloneDeep(
        operateStackRef.value[currentOperateCursorRef.value].layers
      );
    }
  }

  return {
    recordCurrentStateSnapshot,
    setTravelMaxStep,
    resetTimeTravel,
    undoRecord,
    redoRecord,
  };
}
