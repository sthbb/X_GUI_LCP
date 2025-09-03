import { ref, watch } from "vue";
//默认的分页参数
import { PaginationSettings } from "./PaginationSettings.js";
const { DEFAULT_CURRENT_PAGE, DEFAULT_PAGE_SIZE, DEFAULT_PAGE_SIZES } =
  PaginationSettings;

const useServerPage = (
  refPageMode,
  refPropCurrentPage,
  refPropPageSize,
  scopedData
) => {
  //分页逻辑
  const currentPage = ref(refPropCurrentPage.value ?? DEFAULT_CURRENT_PAGE);
  const pageSize = ref(refPropPageSize.value ?? DEFAULT_PAGE_SIZE);
  const pageSizes = DEFAULT_PAGE_SIZES;

  const handleCurrentChange = (val) => {
    currentPage.value = val;
  };
  const handleSizeChange = (val) => {
    pageSize.value = val;
    currentPage.value = 1;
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
        currentPage.value = 1;
        pageSize.value = newVal;
      }
    },
    {
      immediate: true,
    }
  );

  //同步到scopedData
  const unwatch3 = watch(
    [currentPage, pageSize],
    ([newCurrentPage, newPageSize]) => {
      scopedData.value = {
        ...scopedData.value,
        currentPage: newCurrentPage,
        pageSize: newPageSize,
      };
    },
    {
      immediate: true,
    }
  );

  const unPagination = () => {
    unwatch1();
    unwatch2();
    unwatch3();
    //这里可以做分页数据归0动作
  };

  return {
    currentPage,
    pageSize,
    pageSizes,
    handleCurrentChange,
    handleSizeChange,
    unPagination,
  };
};

export class ServerPagination {
  //同步分页数据
  static usePagination(
    refPageMode,
    refPropCurrentPage,
    refPropPageSize,
    scopedData
  ) {
    //当前分页的相关信息
    let currentPagination = ref({});

    watch(
      refPageMode,
      (newMode) => {
        //取消当前的分页模式
        currentPagination.value?.unPagination?.();
        if (newMode === "server") {
          currentPagination.value = useServerPage(
            refPageMode,
            refPropCurrentPage,
            refPropPageSize,
            scopedData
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
