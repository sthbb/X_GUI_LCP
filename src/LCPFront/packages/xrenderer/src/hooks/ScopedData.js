import { provide, inject, ref, watch, toRef } from "vue";
import {
  Expression,
  cloneUnwrap,
  mergeScopedData,
  overrideScopedData,
  merge as rawMerge,
} from "@/utils/index.js";

//是否禁用数据域
const canAccessSuper = (canAccessSuperData) => {
  return canAccessSuperData?.value ?? true;
};

//计算初始化数据,性能差触发次数较少
const getInitData = (
  _superData,
  _propData,
  canAccessSuperData,
  mergeSuper2DataMap
) => {
  const _superData_ = cloneUnwrap(_superData);
  const _propData_ = cloneUnwrap(_propData);
  // const _superData_ = _superData;
  // const _propData_ = _propData;
  if (canAccessSuper(canAccessSuperData)) {
    if (_propData_) {
      const _mapData_ = Expression.dataMapping(_propData_, _superData_);
      if (mergeSuper2DataMap) {
        const _mergeData_ = rawMerge(_mapData_, _superData_);
        return _mergeData_;
      } else {
        return _mapData_;
      }
    } else {
      return _superData_;
    }
  } else {
    if (_propData_) {
      return Expression.dataMapping(_propData_, {});
    } else {
      return {};
    }
  }
};

//属性变化时计算当前数据域的数据值,性能差触发次数较少
const getPropDataValue = (
  _superData,
  _propData,
  canAccessSuperData,
  mergeSuper2DataMap
) => {
  // const _superData_ = cloneUnwrap(_superData);
  // const _propData_ = cloneUnwrap(_propData);
  const _superData_ = _superData;
  const _propData_ = _propData;
  if (canAccessSuper(canAccessSuperData)) {
    if (_propData_) {
      const _mapData_ = Expression.dataMapping(_propData_, _superData_);
      if (mergeSuper2DataMap) {
        const _mergeData_ = rawMerge(_mapData_, _superData_);
        return _mergeData_;
      } else {
        return _mapData_;
      }
    } else {
      return _superData_;
    }
  } else {
    if (_propData_) {
      return Expression.dataMapping(_propData_, {});
    } else {
      return {};
    }
  }
};

//未禁止数据域链时合并访问父级数据域,性能好触发次数较多
const mergeSuperData = (_ownData, _superData) => {
  // const _ownData_ = cloneUnwrap(_ownData);
  // const _superData_ = cloneUnwrap(_superData);
  const _ownData_ = _ownData;
  const _superData_ = _superData;
  const _mergeData_ = mergeScopedData(_ownData_, _superData_);
  return _mergeData_;
};

//属性中的KEY
const PROP_DATA_KEY = "data";

//数据域中的DATA_KEY
const SCOPED_DATA_KEY = "data";

//属性中是否禁用数据域链的KEY
const CAN_ACCESS_SUPER_DATA_KEY = "canAccessSuperData";

/**@class 提供数据域链中的data数据 */
export class ScopedData {
  //创建根数据域
  static createRootScope() {
    const rootScope = ref({});
    provide(SCOPED_DATA_KEY, rootScope);
    return rootScope;
  }
  //根据提供的数据创建数据域
  static createScopedByDeepClone(refFromData, canAccessSuperData = undefined) {
    //初始化的refOwnData
    const refOwnData = ref(cloneUnwrap(refFromData));
    //父级数据域存储的数据
    const superScope = inject(SCOPED_DATA_KEY);

    //自身变化时更新相应的自身数据域(fix表格行相关的BUG)
    watch(
      refFromData,
      (newVal) => {
        //修改scopedData
        //清理干净数据再合并父级数据域
        refOwnData.value = overrideScopedData(refOwnData.value, newVal);
        refOwnData.value = mergeSuperData(refOwnData.value, superScope.value);

        //修改scopedData
        //refOwnData.value = overrideScopedData(refOwnData.value, newVal);
        //合并新的值以保持状态-注意这里不能override否则会造成数据域丢失的BUG
        //refOwnData.value = mergeScopedData(refOwnData.value, newVal);
      },
      {
        immediate: false,
        deep: true,
      }
    );
    //父数据域变化,当前作用域也随着改变
    watch(
      superScope,
      (newVal) => {
        //判断是否禁用数据域
        if (canAccessSuper(canAccessSuperData)) {
          refOwnData.value = mergeSuperData(refOwnData.value, newVal);
        }
      },
      {
        immediate: true,
        deep: true,
      }
    );
    provide(SCOPED_DATA_KEY, refOwnData);
    return refOwnData;
  }
  //根据传入的refData值创建数据域
  static createScopedByRef(refFromData, canAccessSuperData = undefined) {
    //父级数据域存储的数据
    const superScope = inject(SCOPED_DATA_KEY);
    //父数据域变化,当前作用域也随着改变
    watch(
      superScope,
      (newVal) => {
        //判断是否禁用数据域
        if (canAccessSuper(canAccessSuperData)) {
          refFromData.value = mergeSuperData(refFromData.value, newVal);
        }
      },
      {
        immediate: true,
        deep: true,
      }
    );
    provide(SCOPED_DATA_KEY, refFromData);
    return refFromData;
  }

  //创建自身的数据域(是否需要禁用作用域链)
  static createOwnScope(
    propData,
    canAccessSuperData = undefined,
    mergeSuper2DataMap = true
  ) {
    //父级数据域存储的数据
    const superScope = inject(SCOPED_DATA_KEY);

    //初始化的数据
    const initData = getInitData(
      superScope.value,
      propData.value,
      canAccessSuperData,
      mergeSuper2DataMap
    );
    const ownScope = ref(initData);

    //父数据域变化,当前作用域也随着改变
    watch(
      superScope,
      (newVal) => {
        //判断是否禁用数据域
        if (canAccessSuper(canAccessSuperData)) {
          ownScope.value = mergeSuperData(ownScope.value, newVal);
        }
      },
      {
        //immediate: true,
        deep: true,
      }
    );
    //属性变化,当前数据域也随之变化
    watch(
      propData,
      (newVal) => {
        //属性变化时计算当前数据域的数据值
        const propDataValue = getPropDataValue(
          superScope.value,
          newVal,
          canAccessSuperData,
          mergeSuper2DataMap
        );
        ownScope.value = overrideScopedData(ownScope.value, propDataValue);
      },
      {
        //immediate: true,
        deep: true,
      }
    );

    provide(SCOPED_DATA_KEY, ownScope);
    return { superScope, ownScope };
  }

  //使用数据域
  static useScopedData() {
    const data = inject(SCOPED_DATA_KEY);
    return data;
  }

  //获取属性中的Data
  static getPropData(props) {
    return toRef(props, PROP_DATA_KEY);
  }
  //是否禁用数据域链的属性
  static getCanAccessSuperData(props) {
    return toRef(props, CAN_ACCESS_SUPER_DATA_KEY, true);
  }
}

//方案2使用代理对象式
