import { computed } from "vue";
// 获取组件change之后的数据
const getChangeValue = (value, props = {}) => {
  const {
    modelValue,
    propInfo: { propChildBind },
  } = props;
  return propChildBind ? {...(modelValue||{}),[propChildBind]:value} : value;
};
//获取当前数据
const getCurrentValue = computed(() => (props = {}) => {
  const {
    modelValue,
    propInfo: { propChildBind, defaultValue },
  } = props;
  return (
    (propChildBind ? (modelValue || {})[propChildBind] : modelValue) ??
    defaultValue
  );
});
 
// 删除默认style一些不必要的属性
const deleteStyleProps = (defaultStyle=[],delKeys=[]) => {
    return defaultStyle.filter(v=>!delKeys.includes(v.propLabel))
};
export { getChangeValue, getCurrentValue, deleteStyleProps };
