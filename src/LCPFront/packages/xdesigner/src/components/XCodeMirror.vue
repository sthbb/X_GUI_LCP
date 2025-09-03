<script>
import { computed, defineComponent, ref, shallowRef, toRef } from "vue";
import { Codemirror } from "vue-codemirror";
import { javascript } from "@codemirror/lang-javascript";
import { oneDark } from "@codemirror/theme-one-dark";
import { jsonSchema } from "codemirror-json-schema";

export default defineComponent({
  components: {
    Codemirror,
  },
  props: {
    modelValue: {
      type: String,
    },
    width: {
      type: Number,
      default: () => undefined,
    },
    height: {
      type: Number,
      default: () => 500,
    },
    placeholder: {
      type: String,
      default: () => "Code goes here...",
    },
    codeMode: {
      type: String,
      required: false,
      default: () => "json", // json | javascript
    },
  },
  emits: ["update:modelValue"],
  setup(props, { emit }) {
    //const code = ref(`console.log('Hello, world!')`);

    const _schema = {
      type: "object",
      properties: {
        example: {
          type: "boolean",
        },
      },
    };

    const refValue = toRef(props, "modelValue");

    // const extensions = [javascript(), oneDark];
    // const extensions = [jsonSchema(_schema), oneDark];
    const extensions = computed(() =>
      props.codeMode === "json"
        ? [jsonSchema(_schema), oneDark]
        : [javascript(), oneDark]
    );

    console.log(props.codeMode, "extensions");
    // Codemirror EditorView instance ref
    const view = shallowRef();
    //handleReady
    const handleReady = (payload) => {
      view.value = payload.view;
    };
    //handleChange
    const handleChange = (evt) => {
      console.log(evt, "evt");
      emit("update:modelValue", evt);
    };

    // Status is available at all times via Codemirror EditorView
    const getCodemirrorStates = () => {
      const state = view.value.state;
      const ranges = state.selection.ranges;
      const selected = ranges.reduce(
        (r, range) => r + range.to - range.from,
        0
      );
      const cursor = ranges[0].anchor;
      const length = state.doc.length;
      const lines = state.doc.lines;
      // more state info ...
      // return ...
    };

    return {
      //code,
      props,
      refValue,
      extensions,
      handleReady,
      handleChange,
      log: console.log,
    };
  },
});
</script>

<template>
  <codemirror
    :modelValue="refValue"
    :placeholder="props.placeholder"
    :style="{
      height: `${props.height}px`,
      width:`${props.width}px`
    }"
    :autofocus="true"
    :indent-with-tab="true"
    :tab-size="2"
    :extensions="extensions"
    @ready="handleReady"
    @change="handleChange"
  />
</template>
