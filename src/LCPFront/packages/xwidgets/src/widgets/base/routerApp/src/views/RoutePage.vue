<script setup>
import { defineProps, onMounted, reactive, ref, toRef } from "vue";
import { XSchemaNode, XNamespace, Utils } from "@lcp/xrenderer";
import Loading from "./Loading.vue";

const { cloneUnwrap, request } = Utils;
//属性定义
const props = defineProps({
  page: {},
});

//页面配置
const refPage = toRef(props, "page");
//当前页面的schema
const refSchema = ref(null);

//挂载时立刻执行此方法
onMounted(async () => {
  //克隆页面对象
  const page = cloneUnwrap(refPage.value);
  if (page.schema) {
    //直接指定schema
    refSchema.value = reactive(page.schema); //reactive 增加可读性-非必须
  } else if (page.schemaUrl) {
    //请求获取schema
    const schema = await request({ url: page.schemaUrl });
    refSchema.value = reactive(schema); //reactive 增加可读性-非必须
  } else {
    //没有指定schema空页面
  }
});
</script>
<template>
  <div class="c-route-page">
    <XNamespace v-if="refSchema" :namespace="props.page.id">
      <XSchemaNode :config="refSchema" />
    </XNamespace>
    <Loading v-else :type="5" />
  </div>
</template>
