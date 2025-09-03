<template>
    <json-viewer :value="jsonData" theme="dark-json-theme" ></json-viewer>
</template>
<script setup>
import JsonViewer from 'vue-json-viewer'
/**
 * 属性定义区域
 */
const props=defineProps({
    jsonData:{
        type:Object
    }
})
</script>
<style type="scss">
.dark-json-theme {
  background: #1c1e20;
  color: #525252;
  font-size: 12px;
  font-family: Consolas, Menlo, Courier, monospace;

  .jv-ellipsis {
    color: #999;
    background-color: #e0e2e5;
    display: inline-block;
    line-height: 0.9;
    font-size: 0.9em;
    padding: 0px 4px 2px 4px;
    border-radius: 3px;
    vertical-align: 2px;
    cursor: pointer;
    user-select: none;
  }
  .jv-button { color: #49b3ff }
  .jv-key { color: #e0e2e5 }
  .jv-item {
    &.jv-array { color: #e0e2e5 }
    &.jv-boolean { color: #fc1e70 }
    &.jv-function { color: #067bca }
    &.jv-number { color: #fc1e70 }
    &.jv-number-float { color: #fc1e70 }
    &.jv-number-integer { color: #fc1e70 }
    &.jv-object { color: #e0e2e5 }
    &.jv-undefined { color: #e08331 }
    &.jv-string {
      color: #42b983;
      word-break: break-word;
      white-space: normal;
      .jv-link {
          color: #0366d6;
        }
    }
  }
  .jv-code {
    .jv-toggle {
      &:before {
        padding: 0px 2px;
        border-radius: 2px;
      }
      &:hover {
        &:before {
          background: #eee;
        }
      }
    }
  }
}
.jv-container .jv-code {
    padding:5px 5px !important; 
}

</style>