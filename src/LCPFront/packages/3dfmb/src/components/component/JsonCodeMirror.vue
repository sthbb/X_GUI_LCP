<template>
  <codemirror
    v-model="code"
    :style="{ height: '100%' }"
    :lineNumbers="true"
    :lineWrapping="true"
    :autofocus="true"
    :foldGutter="true"
    :indent-with-tab="true"
    :tabSize="2"
    :gutters="[
      'CodeMirror-linenumbers',
      'CodeMirror-foldgutter',
      'CodeMirror-lint-markers',
    ]"
    :extensions="extensions"
  />
</template>

<script>
import { Codemirror } from "vue-codemirror";
import { json } from "@codemirror/lang-json";
import { oneDark } from "@codemirror/theme-one-dark";

import { ref, toRef } from "vue";

export default {
  components: {
    Codemirror,
  },
  props: {
    modelValue: String,
  },
  setup(props) {
    const code = JSON.stringify(JSON.parse(props.modelValue), null, "\t");
    const extensions = [json(), oneDark];
    console.log(props.modelValue, "ppppppppppp");
    return {
      code,
      extensions,
      log: console.log,
    };
  },
};
</script>
