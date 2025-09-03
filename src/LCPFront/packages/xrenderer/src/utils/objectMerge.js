import { unref, toRaw } from "vue";
import _ from "lodash-es";

function arrOverrideCustomizer(targetValue, srcValue) {
  if (_.isArray(srcValue)) {
    return srcValue;
  }
}
const mergeWithArrOverride = (targetValue, srcValue) => {
  return _.mergeWith(targetValue, srcValue, arrOverrideCustomizer);
};

//随机数的属性KEY
const RANDOM_KEY = "$$___$$___";
//增加随机数的属性
const attachRandom = (obj) => {
  return { ...obj, [RANDOM_KEY]: Math.random() };
};
//删除随机数的属性
const detachRandom = (obj) => {
  const { [RANDOM_KEY]: randomProp, ...rest } = obj;
  return { ...rest };
};

//拷贝原始对象
export const cloneUnwrap = (obj) => {
  return _.cloneDeep(unref(toRaw(obj)));
};
//清除对象的所有属性
export const clearAllProps = (obj) => {
  for (const k in obj) {
    obj[k] = undefined;
  }
};
//清除需要删除的对象属性
export const clearProps = (obj, deleteKeys) => {
  for (const k of deleteKeys) {
    obj[k] = undefined;
  }
};

//合并数据域
export const mergeScopedData = (ownScopeData, data) => {
  return mergeWithArrOverride(ownScopeData, cloneUnwrap(data));
};

//重写数据域
export const overrideScopedData = (ownScopeData, data) => {
  //自身数据域的keys
  const okeys = Object.keys(ownScopeData);
  console.log(okeys, "okeys");
  //需要合并数据的keys
  //const dkeys = Object.keys(data);
  //确认需要删除的keys
  //const deleteKeys = okeys.filter((o) => !dkeys.includes(o));
  //全部删除再重写避免deepMerge造成的bug
  const deleteKeys = okeys;
  //清除需要删除的属性
  clearProps(ownScopeData, deleteKeys);
  //merge数据域
  return mergeWithArrOverride(ownScopeData, cloneUnwrap(data));
};

//assign数据域-后覆盖前
export const assignScopedData = (ownScopeData, data) => {
  //assign数据域
  return Object.assign(ownScopeData, cloneUnwrap(data));
};

//以下两个自动方法无需引入框架其功能也可通过手动来实现
//合并数据域并强制刷新子数据域
export const mergeScopedDataRefreshSub = (ownScopeData, data) => {
  return mergeScopedData(ownScopeData, cloneUnwrap(attachRandom(data)));
};

//重写数据域并强制刷新子数据域
export const overrideScopedDataRefreshSub = (ownScopeData, data) => {
  return overrideScopedData(ownScopeData, cloneUnwrap(attachRandom(data)));
};

//assign数据域-后覆盖前
export const assignScopedDataRefreshSub = (ownScopeData, data) => {
  return assignScopedData(ownScopeData, cloneUnwrap(attachRandom(data)));
};

//原生merge
export const merge = (...p) => {
  return mergeWithArrOverride(...p);
};
