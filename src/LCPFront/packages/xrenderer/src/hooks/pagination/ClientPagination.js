import { ref, watch } from "vue";
//默认的分页参数
import { PaginationSettings } from "./PaginationSettings.js";
import _ from "lodash-es";
const { DEFAULT_CURRENT_PAGE, DEFAULT_PAGE_SIZE } = PaginationSettings;

/**
 * 客户端分页不刷新
 * @param {*} refPropCurrentPage
 * @param {*} refPropPageSize
 * @param {*} data
 * @returns
 */
const useClientPage = (
  refPropCurrentPage,
  refPropPageSize,
  data,
  sortProp,
  sortOrder
) => {
  //分页逻辑
  const currentPage = ref(refPropCurrentPage.value ?? DEFAULT_CURRENT_PAGE);
  const pageSize = ref(refPropPageSize.value ?? DEFAULT_PAGE_SIZE);
  const total = ref(0);
  const pageData = ref([]);
  let refSortProp = ref(sortProp?.value);
  let refSortOrder = ref(sortOrder?.value);

  const setPageResult = () => {
    let records =
      (Array.isArray(data.value) ? data.value : data.value?.records) ?? [];

    total.value = records.length;
    const start = (currentPage.value - 1) * pageSize.value;
    const end = start + pageSize.value;
    records = _.orderBy(records, refSortProp?.value, refSortOrder?.value);
    pageData.value = records.slice(start, end);
  };

  const handleCurrentChange = (val) => {
    currentPage.value = val;
  };
  const handleSizeChange = (val) => {
    currentPage.value = 1;
    pageSize.value = val;
  };

  //立刻执行
  const unwatch1 = watch(
    refPropCurrentPage,
    (newVal, oldVal) => {
      if (newVal !== null && newVal !== undefined && newVal !== oldVal) {
        currentPage.value = newVal;
      }
    },
    {
      immediate: true,
    }
  );
  const unwatch2 = watch(
    refPropPageSize,
    (newVal, oldVal) => {
      if (newVal !== null && newVal !== undefined && newVal !== oldVal) {
        pageSize.value = newVal;
      }
    },
    {
      immediate: true,
    }
  );
  //执行一次,加上异步一共执行2次
  const unwatch3 = watch(
    [currentPage, pageSize, data, sortProp, sortOrder],
    () => {
      setPageResult();
    },
    {
      immediate: true,
    }
  );
  //监听排序规则
  const unwatch5 = watch(
    sortProp,
    (newVal, oldVal) => {
      if (newVal !== null && newVal !== undefined && newVal !== oldVal) {
        refSortProp.value = newVal;
      }
    },
    {
      immediate: true,
    }
  );

  const unwatch6 = watch(
    sortOrder,
    (newVal, oldVal) => {
      if (newVal !== null && newVal !== undefined && newVal !== oldVal) {
        refSortOrder.value = newVal;
      }
    },
    {
      immediate: true,
    }
  );

  const unPagination = () => {
    unwatch1();
    unwatch2();
    unwatch3();
    unwatch5();
    unwatch6();
    //这里可以做分页数据归0动作
  };

  return {
    currentPage,
    pageSize,
    total,
    pageData,
    handleCurrentChange,
    handleSizeChange,
    unPagination,
  };
};

/**
 * 客户端分页刷新逻辑
 * @param {*} refPropCurrentPage
 * @param {*} refPropPageSize
 * @param {*} data
 * @param {*} forceRefresh
 * @returns
 */
const useRefreshPage = (
  refPropCurrentPage,
  refPropPageSize,
  data,
  forceRefresh,
  sortProp,
  sortOrder
) => {
  //分页逻辑
  const currentPage = ref(refPropCurrentPage.value ?? DEFAULT_CURRENT_PAGE);
  const pageSize = ref(refPropPageSize.value ?? DEFAULT_PAGE_SIZE);
  const total = ref(0);
  const pageData = ref([]);
  let refSortProp = ref(sortProp?.value);
  let refSortOrder = ref(sortOrder?.value);

  const setPageResult = () => {
    let records =
      (Array.isArray(data.value) ? data.value : data.value?.records) ?? [];
    total.value = records.length;
    const start = (currentPage.value - 1) * pageSize.value;
    const end = start + pageSize.value;
    records = _.orderBy(records, refSortProp?.value, refSortOrder?.value);
    pageData.value = records.slice(start, end);
  };

  const handleCurrentChange = (val) => {
    currentPage.value = val;
  };
  const handleSizeChange = (val) => {
    pageSize.value = val;
  };

  //立刻执行
  const unwatch1 = watch(
    refPropCurrentPage,
    (newVal, oldVal) => {
      if (newVal !== null && newVal !== undefined && newVal !== oldVal) {
        currentPage.value = newVal;
      }
    },
    {
      immediate: true,
    }
  );

  const unwatch2 = watch(
    refPropPageSize,
    (newVal, oldVal) => {
      if (newVal !== null && newVal !== undefined && newVal !== oldVal) {
        pageSize.value = newVal;
      }
    },
    {
      immediate: true,
    }
  );

  const unwatch3 = watch(
    [currentPage, pageSize, sortProp, sortOrder],
    () => {
      forceRefresh.value();
    },
    {
      immediate: false,
    }
  );

  //执行一次,加上异步一共执行2次
  const unwatch4 = watch(
    data,
    () => {
      setPageResult();
    },
    {
      immediate: true,
    }
  );

  //监听排序规则
  const unwatch5 = watch(
    sortProp,
    (newVal, oldVal) => {
      if (newVal !== null && newVal !== undefined && newVal !== oldVal) {
        refSortProp.value = newVal;
        pageData.value =  _.orderBy( pageData.value, refSortProp?.value, refSortOrder?.value);
      }
    },
    {
      immediate: true,
    }
  );

  const unwatch6 = watch(
    sortOrder,
    (newVal, oldVal) => {
      if (newVal !== null && newVal !== undefined && newVal !== oldVal) {
        refSortOrder.value = newVal;
        pageData.value =  _.orderBy( pageData.value, refSortProp?.value, refSortOrder?.value);
      }
    },
    {
      immediate: true,
    }
  );

  const unPagination = () => {
    unwatch1();
    unwatch2();
    unwatch3();
    unwatch4();
    unwatch5();
    unwatch6();
    //这里可以做分页数据归0动作
  };

  return {
    currentPage,
    pageSize,
    total,
    pageData,
    handleCurrentChange,
    handleSizeChange,
    unPagination,
  };
};

/**
 * 不分页
 * @param {*} data
 * @param {*} forceRefresh
 * @returns
 */
const useNonePage = (data, forceRefresh, sortProp, sortOrder) => {
  //不分页的页面逻辑
  const pageData = ref([]);

  let refSortProp = ref(sortProp?.value);
  let refSortOrder = ref(sortOrder?.value);

  //执行一次,加上异步一共执行2次
  const unwatch1 = watch(
    data,
    (newVal) => {
      let records = (Array.isArray(newVal) ? newVal : newVal?.records) ?? [];
      records = _.orderBy(records, refSortProp?.value, refSortOrder?.value);
      pageData.value = records;
    },
    {
      immediate: true,
    }
  );

  //监听排序规则
  const unwatch5 = watch(
    sortProp,
    (newVal, oldVal) => {
      if (newVal !== null && newVal !== undefined && newVal !== oldVal) {
        refSortProp.value = newVal;
        pageData.value =  _.orderBy( pageData.value, refSortProp?.value, refSortOrder?.value);
      }
    },
    {
      immediate: true,
    }
  );

  const unwatch6 = watch(
    sortOrder,
    (newVal, oldVal) => {
      if (newVal !== null && newVal !== undefined && newVal !== oldVal) {
        refSortOrder.value = newVal;
        pageData.value =  _.orderBy( pageData.value, refSortProp?.value, refSortOrder?.value);
      }
    },
    {
      immediate: true,
    }
  );

  const unPagination = () => {
    unwatch1();
    unwatch5();
    unwatch6();
    //这里可以做分页数据归0动作
  };

  return {
    pageData,
    unPagination,
  };
};

/**
 * @class 客户端分页帮助类
 */
export class ClientPagination {
  //同步分页数据
  static usePagination(
    refPageMode,
    refPropCurrentPage,
    refPropPageSize,
    data,
    scopedData,
    forceRefresh,
    sortProp,
    sortOrder
  ) {
    //当前分页的相关信息
    let currentPagination = ref({});

    watch(
      refPageMode,
      (newMode) => {
        //取消当前的分页模式
        currentPagination.value?.unPagination?.();

        if (newMode === "client") {
          currentPagination.value = useClientPage(
            refPropCurrentPage,
            refPropPageSize,
            data,
            sortProp,
            sortOrder
          );
        } else if (newMode === "refresh") {
          currentPagination.value = useRefreshPage(
            refPropCurrentPage,
            refPropPageSize,
            data,
            forceRefresh,
            sortProp,
            sortOrder
          );
        } else if (newMode === "none") {
          currentPagination.value = useNonePage(
            data,
            forceRefresh,
            sortProp,
            sortOrder
          );
        } else {
          currentPagination.value = useNonePage(
            data,
            forceRefresh,
            sortProp,
            sortOrder
          );
        }
      },
      {
        immediate: true,
      }
    );

    //返回当前分页的相关信息
    return currentPagination;
  }
}
