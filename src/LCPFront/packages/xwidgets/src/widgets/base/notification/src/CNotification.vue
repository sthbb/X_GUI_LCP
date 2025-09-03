<script setup>

import { ElNotification } from 'element-plus';
import { defineProps, toRef, nextTick } from 'vue'
import { Definition } from "../Definition.js";
import { FormItemRegister } from "@/registers";

const props = defineProps(Definition.propsDefinition);
//注册组件
const {
    t, //翻译方法
    events: { },
} = FormItemRegister.registFormItem(Definition, props);

const refTitle = toRef(props, "title")

const refMessage = toRef(props, "message")

const refType = toRef(props, "type")

const refPosition = toRef(props, "position")

const refDuration = toRef(props, "duration")

const open = () => {
    ElNotification({
        title: refTitle,
        message: refMessage.value,
        type: refType.value,
        position: refPosition.value,
        duration: refDuration.value
    })
}

nextTick(() => {
    open();
})
</script>

