<script setup>
import { ref } from "vue";
//低代码渲染器
import { XRenderer } from "@lcp/xrenderer";
//import { Utils } from "@lcp/xrenderer";
import { XConfigProvider } from "@lcp/xwidgets";
import { AccessResource } from "@/utils/AccessResource";
import appJSON from "./schema/app.json";
import mockToken from "./schema/mockToken.json";

//const {Expression} = Utils;

appJSON.auth.mockToken = mockToken;
// 如果app.json中由配置logo优先使用，没有的话就使用当前项目的logo，都没有的话，就使用xwidgets中的logo
if (appJSON.logo) {
  appJSON.logo = AccessResource.getAssetsResource(appJSON.logo);
}
const appSchema = ref(appJSON);

// const result = Expression.test_dataMapping(
//   { "&": "${b}", d: "$$" },
//   { b: { c: 6 } }
// );
// console.log(result, "test_dataMapping Test");

// const result1 = Expression.test_evaluate("${SUM(a,b)}", { a: 222, b: 222 });
// console.log(result1, "test_evaluate Test1");

// const result2 = Expression.test_render("<span><%=this.a%></span>", { a: 222 });
// console.log(result2, "test_render Test2");

// const result3 = Expression.test_evaluate(false, { a: 222, b: 222 });
// console.log(typeof result3, "test_evaluate Test3");

// const result5 = Expression.test_dataMapping("${{abc:${b}}}", { b: 1 });
// console.log(result5, "test_dataMapping Test5");
</script>

<template>
  <XConfigProvider>
    <XRenderer :schema="appSchema" />
  </XConfigProvider>
</template>

<style scoped></style>
