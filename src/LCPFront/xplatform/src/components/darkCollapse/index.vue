<template>
    <div>
        <slot></slot>
    </div>
</template>
<script setup>

</script>
<style scoped type="scss">
:deep(.el-collapse-item__header) {
    padding-left: 5px;
    line-height: 24px;
    height: 24px;
    font-size: 12px;
    background-color: #252528;
    color: #b4bec7;
    border-bottom: 1px solid #3d4043;
}

:deep(.el-collapse-item__content){
    color: #e0e2e5;
    background-color: #1d1e21;
    font-size: 12px;
    padding-top: 5px;
    padding-left: 5px;
}

:deep(.el-collapse) {
    --el-collapse-border-color: #3d4043;
}
</style>