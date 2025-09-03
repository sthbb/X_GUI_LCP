import _ from "lodash-es";
import { watch, onMounted, ref, unref, computed } from "vue";
import { WidgetRenderMode } from "../../WidgetRenderMode.js"; //渲染模式
import { Expression, cloneDeep } from "../../../utils/index.js";
import { RequestMethods } from "./RequestMethods.js";

//返回值的问题
export class RestfulApi {
  //refApi的引用
  refApi = null;
  //观察的数据域
  scopedData = null;
  //返回的结果对象
  apiResult = null;

  //选项
  options = null;
  //配置一些基本的events注入到请求的各个阶段后续可能会用到
  events = null;
  //请求方法
  requestMethods = null;

  //构造函数
  constructor(refApi, scopedData, apiResult, options, events) {
    this.refApi = refApi;
    this.scopedData = scopedData;
    this.apiResult = apiResult;
    this.options = options;
    this.events = events;
    //方便进一步传参
    this.requestMethods = new RequestMethods();
  }

  //获取到sendOnValue的值
  getSendOnValue(curApi, curScopedData) {
    //发送条件
    const sendOnExpr = curApi.sendOn ?? "${true}";
    //发送的值
    const sendOnValue = Expression.evaluate(sendOnExpr, curScopedData);

    return sendOnValue;
  }

  //restful api
  useApiImpl() {
    //解构参数
    const refApi = this.refApi;
    const scopedData = this.scopedData;
    const {
      data,
      loading,
      p, //当前请求的p-promise
      methods: { forceRefresh, pauseRefresh, resumeRefresh, unuse },
    } = this.apiResult;
    const {
      defaultLoadOnce = false, //是否仅需读取一次就释放
      defaultDefaultValue = undefined,
      defaultAutoRefresh = true,
      renderMode, //渲染器运行模式
    } = this.options;

    //使用当前数据域和当前api的配置去请求服务器
    const _requestCurrent = () => {
      //设计模式直接返回
      if (renderMode.value === WidgetRenderMode.mode.design) {
        return;
      }
      p.value = this.requestMethods.doRequest(
        refApi.value,
        scopedData.value,
        data,
        loading
      );
    };

    //是否仅仅加载一次
    const _loadOnce = computed(() => refApi.loadOnce ?? defaultLoadOnce);

    //默认值
    const _defaultValue = computed(
      () => refApi.defaultValue ?? defaultDefaultValue
    );
    //初始化data为默认值,避免有些组件会出现undefined空默认值导致错误
    data.value = unref(_defaultValue);

    //若仅仅加载一次,请求后直接返回无需后续操作
    if (_loadOnce.value) {
      //请求服务器
      _requestCurrent();
      return;
    }

    //自动刷新
    const _autoRefresh = ref(defaultAutoRefresh);
    const unwatch1 = watch(
      () => {
        return refApi.value.autoRefresh;
      },
      (newVal) => {
        _autoRefresh.value = newVal ?? defaultAutoRefresh;
      },
      {
        immediate: true,
      }
    );

    //更新主动刷新的方法
    forceRefresh.value = (useSendOnConfig = true) => {
      if (useSendOnConfig) {
        //获取到sendOn的值
        const sendOnValue = this.getSendOnValue(refApi.value, scopedData.value);
        if (!sendOnValue) {
          return;
        }
        _requestCurrent();
      } else {
        _requestCurrent();
      }
    };
    //暂停刷新
    pauseRefresh.value = () => {
      _autoRefresh.value = false;
    };
    //恢复刷新
    resumeRefresh.value = () => {
      _autoRefresh.value = true;
    };

    //是否初始化的时候调用
    const isInit = refApi.value.init ?? false;
    //若是要求初始化则
    if (isInit) {
      //挂载
      onMounted(() => {
        //请求
        _requestCurrent();
      });
    }

    //观测刷新时机
    const unwatch2 = watch(
      [
        () => {
          //return JSON.stringify(refApi.value);
          return cloneDeep(refApi.value);
        },
        () => {
          //return JSON.stringify(scopedData.value);
          return cloneDeep(scopedData.value);
        },
      ],
      (
        [
          //curStrApi,
          //curStrScopedData,
          curApi,
          curScopedData,
        ],
        [
          //prevStrApi,
          //prevStrScopedData
          prevApi,
          prevScopedData,
        ]
      ) => {
        //是否允许自动刷新
        if (!_autoRefresh.value) {
          return;
        }

        //当前的发送对象
        // const curApi = JSON.parse(curStrApi);
        // const curScopedData = JSON.parse(curStrScopedData);

        //获取到sendOn的值
        const sendOnValue = this.getSendOnValue(curApi, curScopedData);

        if (!sendOnValue) {
          return;
        }

        //上次的发送对象
        // const prevApi = JSON.parse(prevStrApi);
        // const prevScopedData = JSON.parse(prevStrScopedData);

        //自动跟踪变化
        //过滤掉重复请求,保证跟踪掉的值变化时才需要发送请求
        const prevUrl = Expression.render(prevApi.url, prevScopedData);
        const curUrl = Expression.render(curApi.url, curScopedData);

        const prevStrTrack = Expression.render(
          prevApi.trackExpression ?? "",
          prevScopedData
        );
        const curStrTrack = Expression.render(
          curApi.trackExpression ?? "",
          curScopedData
        );

        //关心的所有字段均无任何变化,则无需发送重复请求
        if (prevUrl === curUrl && prevStrTrack === curStrTrack) {
          return;
        }

        //设计模式直接返回
        if (renderMode.value === WidgetRenderMode.mode.design) {
          return;
        }

        //通过所有条件后
        //请求服务器
        p.value = this.requestMethods.doRequest(
          curApi,
          curScopedData,
          data,
          loading
        );
      },
      {
        immediate: false,
        deep: true,
      }
    );

    //不再使用该响应式api观察
    unuse.value = () => {
      unwatch1();
      unwatch2();
    };
  }
}
