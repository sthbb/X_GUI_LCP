<template>
    <!-- <div class="pageSettings"> -->
    <el-container>
        <!-- 左侧区域 -->
        <el-aside width="200px" class="aside-menu" style="overflow-x: hidden;padding-top:10px;"
            @contextmenu="hideGroupMenu">
            <el-tree ref="menuTree" :data="treeFilterData" :props="treeDefaultProps" :highlight-current="true" node-key="Id"
                @node-click="menuClickHandle" @node-contextmenu="showGroupMenu">
                <template #default="{ node, data }">
                    <div style="width: 100%" :class="[{ 'menu--actived': contextMenuData.ID === data.ID }]">
                        {{ data['Name'] }}
                    </div>
                </template>
            </el-tree>
        </el-aside>
        <el-main style="padding:10px 10px 0px 10px">
            <el-form :model="menuData" ref="menuForm" :rules="rules" style="width: 100%" label-width="100px">
                <el-row :gutter="5">
                    <el-col :span="24" style="padding-bottom: 10px">
                        <el-button type="primary" style="margin-right: 5px" @click="saveMenuData">{{ t("mu_save_menu")
                        }}</el-button>
                        <el-button
                            v-if="(!currentMenuData['Children'] || currentMenuData['Children'].length == 0) && menuData?.IsShowDesign"
                            type="primary" style="margin-left: 0px; margin-right: 5px" @click="switchPageHandle">
                            {{ t('interface_design') }}
                        </el-button>
                        <el-tag type="info" size="large">{{ t("mu_id") }}:{{ menuData.ID }}</el-tag>
                    </el-col>
                    <el-col :span="12">
                        <el-form-item :label="t('tb_menu_name')" prop="NAME">
                            <el-input v-model="menuData.NAME" :placeholder="t('tg_placeholder_input')" clearable></el-input>
                        </el-form-item>
                    </el-col>
                    <el-col :span="12">
                        <el-form-item :label="t('route_name')" prop="ROUTE_NAME">
                            <el-input v-model="menuData.ROUTE_NAME" :placeholder="t('tg_placeholder_input')"
                                clearable></el-input>
                        </el-form-item>
                    </el-col>
                    <el-col :span="12">
                        <el-form-item :label="t('tb_menu_i18nkey')" prop="I18N_KEY">
                            <el-input v-model="menuData.I18N_KEY" :placeholder="t('tg_placeholder_input')"
                                clearable></el-input>
                        </el-form-item>
                    </el-col>
                    <el-col :span="12">
                        <el-form-item :label="t('i8n_alias')" prop="I18N_KEY_ALIAS">
                            <el-input v-model="menuData.I18N_KEY_ALIAS" :placeholder="t('tg_placeholder_input')"
                                clearable></el-input>
                        </el-form-item>
                    </el-col>
                    <el-col :span="12">
                        <el-form-item :label="t('tb_menu_view')" prop="VIEW_URL">
                            <el-input v-model="menuData.VIEW_URL" clearable readonly>
                                <!-- <template #append>
                                        <div :style="`color: ${menuData.isFileExist ? '#67c23a' : 'red'}`">
                                            {{ menuData.isFileExist === true ? '文件存在' : '' }}
                                            {{ menuData.isFileExist === false ? '文件不存在' : '' }}
                                        </div>
                                    </template> -->
                            </el-input>
                        </el-form-item>
                    </el-col>
                    <el-col :span="12">
                        <el-form-item :label="t('tb_menu_icon')" prop="ICON">
                            <el-input v-model="menuData.ICON" :placeholder="t('tg_placeholder_input')" clearable></el-input>
                        </el-form-item>
                    </el-col>
                    <el-col :span="6">
                        <el-form-item :label="t('tb_is_show')" prop="IS_SHOW">
                            <el-select style="width: 100%" v-model="menuData.IS_SHOW" placeholder="请选择..." clearable>
                                <el-option v-for="(item, index) in isShowOptions" :key="index" :value="item['value']"
                                    :label="item['label']"></el-option>
                            </el-select>
                        </el-form-item>
                    </el-col>
                    <el-col :span="6">
                        <el-form-item :label="t('a_sort')" prop="SORT">
                            <el-input-number style="width: 100%" v-model="menuData.SORT" controls-position="right"
                                :placeholder="t('tg_placeholder_input')" clearable></el-input-number>
                        </el-form-item>
                    </el-col>
                    <el-col :span="12">
                        <el-form-item :label="t('tb_permission') + t('tb_name')" prop="PERMISSION_CODE">
                            <el-input v-model="menuData.PERMISSION_CODE" :placeholder="t('tg_placeholder_input')"
                                clearable></el-input>
                        </el-form-item>
                    </el-col>
                    <el-col :span="24">
                        <el-form-item :label="t('REMARK')" prop="REMARK">
                            <el-input type="textarea" v-model="menuData.REMARK" :placeholder="t('tg_placeholder_input')"
                                clearable></el-input>
                        </el-form-item>
                    </el-col>
                    <el-col :span="24">
                        <el-form-item :label="t('tb_permission')">
                            <el-button type="primary" @click="addPermissionHandle">{{ t("mu_add_per") }}</el-button>
                        </el-form-item>
                    </el-col>
                    <el-col :span="24">
                        <el-form-item>
                            <el-form ref="permissionFormRef" :model="permissionForm" :rules="permissionRules"
                                style="width:100%;">
                                <el-table :data="menuPermission" :empty-text="t('no_data')">
                                    <el-table-column type="index" :label="t('a_log_seq')" width="60">
                                        <template #default="scope">
                                            {{ scope.$index + 1 }}
                                        </template>
                                    </el-table-column>
                                    <el-table-column prop="NAME" :label="t('tb_name')" width="200">
                                        <template #default="scope">
                                            <div v-if="!scope.row.edit" class="menu-table-cell">
                                                {{ scope.row.NAME }}
                                            </div>
                                            <el-form-item prop="NAME" v-else>
                                                <el-input v-model="scope.row.NAME" clearable></el-input>
                                            </el-form-item>
                                        </template>
                                    </el-table-column>
                                    <el-table-column prop="VALUE" :label="t('tb_value1')" width="120">
                                        <template #default="scope">
                                            <div v-if="!scope.row.edit" class="menu-table-cell">
                                                {{ scope.row.VALUE }}
                                            </div>
                                            <el-form-item prop="VALUE" v-else>
                                                <el-input v-model="scope.row.VALUE" clearable></el-input>
                                            </el-form-item>
                                        </template>
                                    </el-table-column>
                                    <el-table-column prop="COMPARE_VALUE" :label="t('tb_Compar_value')" width="120">
                                        <template #default="scope">
                                            <div v-if="!scope.row.edit" class="menu-table-cell">
                                                {{ calculate(scope.row.VALUE) }}
                                            </div>
                                            <el-form-item v-else>
                                                {{ calculate(scope.row.VALUE) }}
                                            </el-form-item>
                                        </template>
                                    </el-table-column>
                                    <el-table-column prop="REMARK" :label="t('REMARK')">
                                        <template #default="scope">
                                            <div v-if="!scope.row.edit" class="menu-table-cell">
                                                {{ scope.row.REMARK }}
                                            </div>
                                            <el-form-item v-else>
                                                <el-input v-model="scope.row.REMARK" clearable></el-input>
                                            </el-form-item>
                                        </template>
                                    </el-table-column>
                                    <el-table-column width="200" :label="t('btn_action')">
                                        <template #default="scope">
                                            <el-button v-if="!scope.row.save" type="primary" circle
                                                @click="editPermissionHandle(scope)">
                                                <el-icon style="margin-right: 0px">
                                                    <Edit />
                                                </el-icon>
                                            </el-button>
                                            <el-button v-if="!scope.row.save && scope.row.ID" type="warning" circle
                                                :disabled="scope.$index === 0" @click="upSortPermissionHandle(scope)">
                                                <el-icon style="margin-right: 0px">
                                                    <ArrowUp />
                                                </el-icon>
                                            </el-button>
                                            <el-button v-if="!scope.row.save && scope.row.ID" type="warning" circle
                                                :disabled="scope.$index === menuPermission.length - 1"
                                                @click="downSortPermissionHandle(scope)">
                                                <el-icon style="margin-right: 0px">
                                                    <ArrowDown />
                                                </el-icon>
                                            </el-button>
                                            <el-button v-if="scope.row.save" type="success" circle
                                                @click="savePermissionHandle(scope)">
                                                <el-icon style="margin-right: 0px"><Select /></el-icon>
                                            </el-button>
                                            <el-button v-if="scope.row.save && scope.row.ID" type="danger" circle
                                                @click="cancelPermissionHandle(scope)">
                                                <el-icon style="margin-right: 0px">
                                                    <CloseBold />
                                                </el-icon>
                                            </el-button>
                                            <el-button v-if="!scope.row.save || !scope.row.ID" type="danger" circle
                                                @click="deletePermissionHandle(scope)">
                                                <el-icon style="margin-right: 0px">
                                                    <Delete />
                                                </el-icon>
                                            </el-button>
                                        </template>
                                    </el-table-column>
                                </el-table>
                            </el-form>
                        </el-form-item>
                    </el-col>
                </el-row>
            </el-form>
        </el-main>
    </el-container>
    <contextMenu ref="contextMenuRef" :contextMenuAxis="contextMenuAxis">
        <div v-if="contextMenuType === 'p'">
            <div class="context-menu-item" @click="addParentNodelHandle">{{ t('add_peer') }}</div>
            <div class="context-menu-item" @click="addChildNodeHandle">{{ t('add_child') }}</div>
            <div class="context-menu-item" @click="deleteParentNodeHandle">{{ t('btn_del') }}</div>
        </div>
        <div v-if="contextMenuType === 'c'">
            <div class="context-menu-item" @click="addChildNodeHandle">{{ t('add_peer') }}</div>
            <div class="context-menu-item" @click="deleteChildNodeHandle">{{ t('btn_del') }}</div>
        </div>
    </contextMenu>
    <vxe-modal v-model="dialogVisible" :draggable="false">
        <template #title>
            {{ dialogTitle }}
        </template>
        <template #default>
            <el-form :model="contextMenuFormData" label-width="100px">
                <el-form-item :label="t('mu_menu_name')">
                    <el-input v-model="contextMenuFormData.NAME"></el-input>
                </el-form-item>
                <el-form-item>
                    <el-button type="primary" @click="menuDataSubmitHandle">{{ t('tg_submit') }}</el-button>
                </el-form-item>
            </el-form>
        </template>
    </vxe-modal>
    <vxe-modal v-model="designerVisible" width="100%" height="100%" show-footer @close="goBackHandle" :transfer="true"
        v-if="designerVisible" className="pop-design">
        <template #title>
            {{ designerTitle }}
        </template>
        <template #default>
            <XDesignerWrapper v-model="menuData.JSONCONTENT" />
        </template>
        <template #footer>
            <el-button type="primary" @click="saveJSONHandle">{{ t('a_save') }}</el-button>
            <el-button style="margin-left: 5px" @click="goBackHandle">{{ t('a_close') }}</el-button>
        </template>
    </vxe-modal>

    <!-- </div> -->
</template>
<script setup>
import { ref, onMounted, watch, nextTick,computed } from 'vue'
import { I18n } from "@lcp/xrenderer/hooks/index.js";
import { request } from "@lcp/xrenderer/utils/index.js";
import { Edit, ArrowUp, ArrowDown, Delete, Select, CloseBold } from '@element-plus/icons-vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import contextMenu from './components/contextMenu/index.vue'
import XDesignerWrapper from './XDesignerWrapper.vue'
import { Identity } from "@lcp/xrenderer/utils/index.js";
import { Storage } from "@lcp/xrenderer/utils/Storage.js";
import { jwtDecode } from "jwt-decode";

defineProps({
    id: {
        type: String
    },
    ctype: {
        type: String
    }
})

const { t } = I18n.useTranslate();
const currentMenuData = ref({})
const contextMenuData = ref({})
const contextMenuFormData = ref({ NAME: '' })
const contextMenuType = ref('') // p父节点 c子节点
const contextMenuAxis = ref({
    x: null,
    y: null
})
const treeData = ref([])
const treeFilterData = ref([])
const treeDefaultProps = ref({
    children: 'Children',
    label: 'Name'
})
const client = ref('')
const clientList = ref([])
const menuTree = ref(null)
const menuName = ref('')

const contextMenuRef = ref();

// 弹窗
const dialogVisible = ref(false)

//界面设计弹框
const designerVisible = ref(false);

//界面设计弹框标题
const designerTitle = ref('');

const dialogTitle = ref('')

//权限表单
const permissionForm = ref({});

//权限表单对应ref对象
const permissionFormRef = ref();

// 菜单数据
const menuData = ref({})
const menuForm = ref(null)
const menuPermission = ref([])
const menuPermissionRecord = ref([])
const isShowOptions = ref([
    { label: t('yes'), value: true },
    { label: t('no'), value: false }
])
const rules = ref({
    NAME: { required: true, message: t("name_notempty"), trigger: 'blur' },
    ROUTE_NAME: { required: true, message: t("route_name_required"), trigger: 'blur' },
    I18N_KEY: { required: true, message: t("I18N_nottempty"), trigger: 'blur' },
    PERMISSION_CODE: { required: true, message: t("msg_enum_001"), trigger: 'blur' }
})

const permissionRules = ref({
    NAME: { required: true, message: computed(() => t("alert_require_02", [t("tb_name")])), trigger: 'change' },
    VALUE: { required: true, message: computed(() => t("alert_require_02", [t("tb_Compar_value")])), trigger: 'blur' },
})

// 右键菜单方法
const showGroupMenu = (event, data, node) => {
    const level = node['level'];
    contextMenuFormData.value = {}
    contextMenuType.value = level === 1 ? 'p' : 'c'
    contextMenuData.value = data
    contextMenuAxis.value.x = event.clientX
    contextMenuAxis.value.y = event.clientY
}

//隐藏右键菜单
const hideGroupMenu = () => {
    contextMenuRef.value.hideContextMenuHandle();
}

// 关键字过滤方法
const filterHandle = () => {
    let _treeFilterData = []

    const isMatch = (i) => {
        const name = i['Name'].trim().toLocaleLowerCase()
        const mName = menuName.value.trim().toLocaleLowerCase()
        if (name.indexOf(mName) !== -1) {
            return true
        } else {
            return false
        }
    }

    const dealChildren = (items) => {
        let children = []
        items.forEach((item) => {
            const _item = JSON.parse(JSON.stringify(item))
            if (isMatch(item)) {
                _item['Children'] = []
                if (item['Children'] && item['Children'].length !== 0) {
                    _item['Children'] = dealChildren(item['Children'])
                }
                children.push(_item)
            } else {
                _item['Children'] = []
                if (item['Children'] && item['Children'].length !== 0) {
                    _item['Children'] = dealChildren(item['Children'])
                    if (_item['Children'] && _item['Children'].length !== 0) {
                        children.push(_item)
                    }
                }
            }
        })
        return children
    }

    if (menuName.value !== '') {
        _treeFilterData = dealChildren(treeData.value)
        treeFilterData.value = _treeFilterData
    } else if (treeData.value !== '') {
        treeFilterData.value = treeData.value
    }

}

// 获取所有菜单数据
const getAllMenu = (id) => {
    request({
        method: "get",
        url: "/api/DNO/menu/all",
        reqData: {
            id
        },
    })
        .then(async (res) => {
            treeData.value = res
            await nextTick()
            if (res.length !== 0) {
                if (!currentMenuData.value.Id) {
                    menuClickHandle(res[0])
                }
                else {
                    menuClickHandle(currentMenuData.value);
                }
            }
            filterHandle()
        })
}

// 获取菜单数据
const getMenuData = async (id) => {
    request({
        method: "get",
        url: "/api/DNO/menu",
        reqData: {
            id
        },
    }).then(async (res) => {
        if (!res) {
            ElMessage.error(t('obtain_menu_failed'))
            return
        }
        menuData.value = res
        await nextTick()
        menuTree.value && menuTree.value.setCurrentKey(id)
        getMenuPermission(id)
        const { VIEW_URL } = res
        getJsonData(VIEW_URL)
        setTimeout(() => {
            menuForm.value && menuForm.value.clearValidate()
        }, 10)
    })
}

// 获取JSON数据
const getJsonData = (path) => {
    request({
        method: "get",
        url: "/api/PageDesign/Json",
        reqData: {
            path
        },
    }).then((res) => {
        if (!res) {
            ElMessage.error(t('retrieve_json_failed'))
            return
        }
        let defaultJson = {
            "ctype": "c-page",
            "toolbar": [],
            "body": [],
            "dndKey": Identity.newDefaultDndKey()
        }
        //后台返回异常
        if (!menuData.value.VIEW_URL || res === '文件不存在') {
            // ElMessage.error(resData.Msg)
            menuData.value['JSONCONTENT'] = JSON.stringify(defaultJson);
            menuData.value['isFileExist'] = false // 文件不存在
            return
        }
        menuData.value['JSONCONTENT'] = JSON.stringify(res);
        menuData.value['isFileExist'] = true // 文件存在
    })
}

// 获取菜单权限
const getMenuPermission = (id) => {
    request({
        method: "get",
        url: "/api/DNO/menu/permission",
        reqData: {
            id
        },
    })
        .then(async (res) => {
            if (!res) {
                ElMessage.error(t('obtain_menu_permission_failed'))
                return
            }
            menuPermissionRecord.value = res;
            const data = []
            res.forEach((item) => {
                data.push({
                    ...item,
                    // 默认不是编辑状态
                    edit: false,
                    // 默认不是切换成保存状态
                    save: false
                })
            })
            menuPermission.value = data
        })
}

// 点击菜单
const menuClickHandle = async (data) => {
    const { Id } = data
    currentMenuData.value = data
    hideGroupMenu();
    if (data['Children'] && data['Children'].length !== 0) {
        await nextTick()
    }

    getMenuData(Id)
}

// 获取平台列表
const getClients = () => {
    request({
        method: "get",
        url: "/api/DNO/clients",
    }).then((res) => {
        if (!res) {
            ElMessage.error(t('obtain_client_failed'))
            return
        }
        clientList.value = res
        //获取本地存储中的token信息
        const tokenInfo = Storage.getItem('__TOKEN__');
        if (!tokenInfo) {
            ElMessage.error(t('token_login'))
            return
        }
        //解析token
        const decode = jwtDecode(tokenInfo.token);
        //设置客户端编号
        client.value = decode.ClientId;
    })
}

// 添加同级
const addParentNodelHandle = () => {
    dialogTitle.value = t('add_peer')
    dialogVisible.value = true
    hideGroupMenu();
    contextMenuFormData.value['NAME'] = ''
    contextMenuFormData.value['SYS_CLIENT_ID'] = client.value
}

// 添加子级
const addChildNodeHandle = () => {
    const { Id, ParentId } = contextMenuData.value
    dialogTitle.value = ParentId ? t('add_peer') : t('add_child')
    dialogVisible.value = true
    hideGroupMenu();
    contextMenuFormData.value['NAME'] = ''
    contextMenuFormData.value['PARENT_ID'] = ParentId ? ParentId : Id
    contextMenuFormData.value['SYS_CLIENT_ID'] = client.value
}

// 界面形态切换
const switchPageHandle = async () => {
    designerVisible.value = true;
    designerTitle.value = t('interface_design') + '——' + menuData.value.NAME;
    await nextTick()
    // menuClickHandle(contextMenuData.value)
}

// 删除父节点
const deleteParentNodeHandle = () => {
    const { Id: id } = contextMenuData.value
    ElMessageBox.confirm(t('del_menu_confirm'), t('tip'), {
        confirmButtonText: t('f_ok'),
        cancelButtonText: t('btn_cancel'),
        type: 'warning'
    })
        .then(() => {
            request({
                method: "delete",
                url: "/api/DNO/menu?id=" + id
            }).then(async (res) => {
                if (!res) {
                    ElMessage.error(t('del_failed'))
                    return
                }
                ElMessage.success(t('del_success'))
                currentMenuData.value={};
                getAllMenu(client.value)
            })
        })
        .catch(() => { })
}

// 删除子节点
const deleteChildNodeHandle = () => {
    hideGroupMenu();
    const { Id: id } = contextMenuData.value
    ElMessageBox.confirm(t('del_menu_confirm'), t('tip'), {
        confirmButtonText: t('f_ok'),
        cancelButtonText: t('btn_cancel'),
        type: 'warning'
    })
        .then(() => {
            request({
                method: "delete",
                url: "/api/DNO/menu?id=" + id,
            }).then(async (res) => {
                if (!res) {
                    ElMessage.error(t('del_failed'))
                    return
                }
                ElMessage.success(t('del_success'))
                currentMenuData.value={};
                getAllMenu(client.value)
            })
        })
        .catch(() => { })
}

// 菜单数据提交
const menuDataSubmitHandle = () => {
    const { NAME } = contextMenuFormData.value
    if (!NAME) {
        ElMessage.error(t('menu_name_input'))
        return false
    }
    request({
        method: "put",
        url: "/api/DNO/menu/save",
        reqData: {
            ...contextMenuFormData.value
        },
    }).then(async (res) => {
        if (!res) {
            ElMessage.error(t('a_save_failed'))
            return
        }
        if (!contextMenuFormData.value.Id) {
            currentMenuData.value.Id = res;
        }
        dialogVisible.value = false
        getAllMenu(client.value)
    })
}

// 保存菜单信息
const saveMenuData = () => {
    menuForm.value.validate((valid) => {
        if (valid) {
            request({
                method: "put",
                url: "/api/DNO/menu/save",
                reqData: {
                    ...menuData.value
                },
            }).then(async (res) => {
                if (!res) {
                    ElMessage.error(t('a_save_failed'))
                    return
                }
                ElMessage.success(t('a_save_success'))
                getAllMenu(client.value);
            })
        } else {
            return false
        }
    })
}

const addPermissionHandle = () => {
    if (menuPermission.value.find(w => w.edit == true || !w.ID)) {
        ElMessage.warning(t('exists_edit_record'));
        return;
    }
    const { ID } = menuData.value
    const defaultPermission = {
        NAME: '',
        REMARK: '',
        SYS_MENU_ID: ID,
        VALUE: '',
        edit: true,
        save: true
    }
    menuPermission.value.push(defaultPermission)
    permissionForm.value = defaultPermission;
}

const inputSwitchHandle = (scope) => {
    menuPermission.value.forEach((item, index) => {
        if (index === scope.$index) {
            item.edit = true
        } else {
            item.edit = false
        }
    })
}

const editPermissionHandle = (scope) => {
    if(menuPermission.value.find(w=>w.edit==true||!w.ID))
    {
        ElMessage.warning(t('exists_edit_record'));
        return;
    }
    permissionForm.value=scope.row;
    scope.row.edit = true
    scope.row.save = true
}
const upSortPermissionHandle = (scope) => {
    if (scope.$index !== 0) {
        request({
            method: "put",
            url: "/api/DNO/menu/permission/sort",
            reqData: {
                moveId: menuPermissionRecord.value[scope.$index]['ID'],
                replaceId: menuPermissionRecord.value[scope.$index - 1]['ID']
            },
        }).then(async (res) => {
            if (!res) {
                ElMessage.error(t('a_sort') + t('fail'))
                return
            }
            ElMessage.success(t('a_sort') + t('success'))
            getMenuPermission(menuData.value['ID'])
        })
    }
}
const downSortPermissionHandle = (scope) => {
    if (scope.$index !== menuPermissionRecord.value.length - 1) {
        request({
            method: "put",
            url: "/api/DNO/menu/permission/sort",
            reqData: {
                moveId: menuPermissionRecord.value[scope.$index]['ID'],
                replaceId: menuPermissionRecord.value[scope.$index + 1]['ID']
            },
        }).then(async (res) => {
            if (!res) {
                ElMessage.error(t('a_sort') + t('fail'))
                return
            }
            ElMessage.success(t('a_sort') + t('success'))
            getMenuPermission(menuData.value['ID'])
        })
    }
}
const deletePermissionHandle = (scope) => {
    const { ID } = scope.row
    if (ID) {
        ElMessageBox.confirm(t('del_permission_confirm'), t('tip'), {
            confirmButtonText: t('f_ok'),
            cancelButtonText: t('btn_cancel'),
            type: 'warning'
        })
            .then(() => {
                request({
                    method: "delete",
                    url: "/api/DNO/menu/permission?id=" + ID
                }).then(async (res) => {
                    if (!res) {
                        ElMessage.error(t('del_failed'))
                        return
                    }
                    ElMessage.success(t('del_success'))
                    getMenuPermission(menuData.value['ID'])
                })
            })
            .catch(() => { })
    } else {
        menuPermission.value.splice(scope.$index, 1)
    }
}
const savePermissionHandle = (scope) => {
    permissionFormRef.value.validate((valid) => {
        if (valid) {
            request({
                method: "put",
                url: "/api/DNO/menu/permission",
                reqData: {
                    ...scope.row
                },
            }).then(async (res) => {
                if (!res) {
                    ElMessage.error(t('a_save_failed'))
                    return
                }
                ElMessage.success(t('a_save_success'))
                getMenuPermission(menuData.value['ID'])
            })
        } else {
            return false
        }
    })
}
const cancelPermissionHandle = (scope) => {
    menuPermission.value[scope.$index] = { ...menuPermissionRecord.value[scope.$index], save: false, edit: false }
}

// 保存JSON
const saveJSONHandle = () => {
    const { ID: menuId, JSONCONTENT: jsonContent } = menuData.value
    request({
        method: "post",
        url: "/api/PageDesign/Json",
        reqData: {
            menuId,
            //jsonContent: JSON.stringify(jsonContent)
            jsonContent: jsonContent
        },
    }).then(async (res) => {
        if (!res) {
            ElMessage.error(t('save_json_failed'))
            return
        }
        ElMessage.success(t('save_json_success'))
    })
}

const goBackHandle = async () => {
    designerVisible.value = false;
    await nextTick()
    menuClickHandle(currentMenuData.value)
}

// 比较值方法
const calculate = (val) => {
    var value = 2
    if (val == 0) {
        value = 1
        return value
    }
    if (val > 0 && val <= 63) {
        for (var i = 1; i < val; i++) {
            value = value * 2
        }
        return value
    }
}

// 切换平台
watch(
    () => client.value,
    (newVal, oldVal) => {
        if (newVal && newVal !== oldVal) {
            getAllMenu(newVal)
        }
        if (!oldVal && !newVal) {
            getAllMenu()
        }
    },
    {
        immediate: true
    }
)

// 关键字检索
watch(
    () => menuName.value,
    (newVal, oldVal) => {
        if (newVal) {
            filterHandle()
        } else {
            treeFilterData.value = treeData.value
        }
    }
)

onMounted(() => {
    getClients()
})
</script>
<style lang="scss" scoped>
.pageSettings {
    height: 100%;
    padding-top: 10px;
    box-sizing: border-box;
}

.aside-menu {
    border-right: 1px solid #ccc;
    height: 100%;
}

.menu {}

:deep(.menu-dialog .el-dialog__body) {
    padding: 10px 20px;
}

:deep(.menu-dialog .el-dialog__footer) {
    padding: 0px 20px 10px;
}

.menu-table-cell {
    min-height: 23px;
}

.pageSettings-container {
    height: calc(100% - 50px);
}

.pageSettings-footer {
    width: 100%;
    position: fixed;
    bottom: 10px;
    height: 32px;
    box-sizing: border-box;
}
:deep(.el-tree-node__expand-icon.is-leaf){
    visibility: hidden;
}
</style>