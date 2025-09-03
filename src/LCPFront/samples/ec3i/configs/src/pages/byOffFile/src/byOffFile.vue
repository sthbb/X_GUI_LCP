<template>
  <div
    style="
      margin: 0 0px 0 10px;
      min-height: 620px;
      height: 620px;
      text-align: center;
      display: flex;
    "
  >
    <el-row>
      <template #title>
        <span v-text="props.RECIPE_ID"></span>
      </template>
      <template v-slot>
        <el-container>
          <el-main>
            <el-upload
              action="#"
              :on-change="handleChange"
              :show-file-list="false"
              :file-list="fileList"
              accept=".png,.jpg,.zip"
              :auto-upload="false"
            >
              <el-button size="small" type="primary">点击上传</el-button>
              <div slot="tip" class="el-upload__tip">
                只能上传jpg/png/zip文件，且不超过20M
              </div>
            </el-upload>
            <div
              class="bottomLine"
              v-for="(item, index) in fileList"
              :key="index"
            >
              <div style="display: flex; flex: 1; min-width: 0">
                <div class="txtPadding" :id="'fname' + index">
                  {{ item.name }}
                </div>
              </div>
              <div style="display: flex">
                <div style="width: 80px; display: flex; align-items: center">
                  <el-popover
                    v-if="isImage(item.name)"
                    placement="bottom"
                    trigger="hover"
                    :width="200"
                    @show="handlePictureCardPreview(item)"
                  >
                    <template #reference>
                      <el-icon :size="40">
                        <ZoomIn class="iconSet" />
                      </el-icon>
                    </template>
                    <template #default>
                      <div
                        class="demo-rich-conent"
                        style="display: flex; gap: 16px; flex-direction: column"
                      >
                        <el-avatar
                          :size="180"
                          :src="picUrl"
                          alt=""
                          style="margin-bottom;: 8px"
                        />
                      </div>
                    </template>
                  </el-popover>
                  <el-icon :size="40" color="#409eff">
                    <Download class="iconSet" @click="handleDownload(item)" />
                  </el-icon>
                  <el-icon :size="40" color="#f56c6c">
                    <delete class="iconSet" @click="handleRemove(item)" />
                  </el-icon>
                </div>
              </div>
            </div>
          </el-main>
        </el-container>
      </template>
    </el-row>
  </div>

  <!--  <vxe-modal-->
  <!--    v-model="isShow"-->
  <!--    id="myModal6"-->
  <!--    width="1006"-->
  <!--    height="720"-->
  <!--    min-width="1006"-->
  <!--    min-height="720"-->
  <!--    size="medium"-->
  <!--    resize-->
  <!--    storage-->
  <!--    transfer-->
  <!--    @close="clearStatus"-->
  <!--  >-->

  <!--  </vxe-modal>-->
</template>

<script setup>
import Axios from "axios";
import { defineProps, onMounted, ref, nextTick } from "vue";
import { Hooks, Utils } from "@lcp/xrenderer";
import { ElMessageBox, ElMessage } from "element-plus";

import {
  DelByOffFile,
  DownLoadByOffFile,
  GetByOffFiles,
  GetCheckFailNameInfoList,
  GetParamSpecList,
  QueryRecipeListApprove,
  UpByOffFile,
} from "@/pages/api.js";
import CNotification from "@/widgets/__notification/index.js";
const { t } = I18n.useTranslate();
import Upload from "../../recipeApprove/component/upload/index.vue";
import { Registers } from "@lcp/xwidgets";
import { Definition } from "../Definition.js";
const { WidgetRegister } = Registers;

const { I18n } = Hooks;
const { request, Auth } = Utils;

const upload = ref("");
const recipeInfo = ref({
  MODEL_ID: String,
  EQP_ID: String,
  RECIPE_ID: String,
  RECIPE_VER: String,
  PROD_TYPE: String,
  BYOFF_APPROVE_TIME: String,
  BYOFF_APPROVE_USER: String,
  F_APPROVE_TIME: String,
  F_APPROVE_USER: String,
  S_APPROVE_TIME: String,
  S_APPROVE_USER: String,
  T_APPROVE_TIME: String,
  T_APPROVE_USER: String,
  UPDATE_TIME: String,
  UPDATE_USER: String,
  UPLOAD_EQP_ID: String,
});
// 属性定义
const props = defineProps({
  MODEL_ID: String,
  EQP_ID: String,
  RECIPE_ID: String,
  RECIPE_VER: String,
  PROD_TYPE: String,
  BYOFF_APPROVE_TIME: String,
  BYOFF_APPROVE_USER: String,
  F_APPROVE_TIME: String,
  F_APPROVE_USER: String,
  S_APPROVE_TIME: String,
  S_APPROVE_USER: String,
  T_APPROVE_TIME: String,
  T_APPROVE_USER: String,
  UPDATE_TIME: String,
  UPDATE_USER: String,
  UPLOAD_EQP_ID: String,
});
// 注册组件
const {
  scopedData,
  methods,
  Expr: { evaluateScopedData },
} = WidgetRegister.registCommon(Definition, props);
let MODEL_ID = evaluateScopedData(props.MODEL_ID);
let EQP_ID = evaluateScopedData(props.EQP_ID);
let RECIPE_ID = evaluateScopedData(props.RECIPE_ID);
let RECIPE_VER = evaluateScopedData(props.RECIPE_VER);
let PROD_TYPE = evaluateScopedData(props.PROD_TYPE);
let BYOFF_APPROVE_TIME = evaluateScopedData(props.BYOFF_APPROVE_TIME);
let BYOFF_APPROVE_USER = evaluateScopedData(props.BYOFF_APPROVE_USER);
let F_APPROVE_TIME = evaluateScopedData(props.F_APPROVE_TIME);
let F_APPROVE_USER = evaluateScopedData(props.F_APPROVE_USER);
let S_APPROVE_TIME = evaluateScopedData(props.S_APPROVE_TIME);
let S_APPROVE_USER = evaluateScopedData(props.S_APPROVE_USER);
let T_APPROVE_TIME = evaluateScopedData(props.T_APPROVE_TIME);
let T_APPROVE_USER = evaluateScopedData(props.T_APPROVE_USER);
let UPDATE_TIME = evaluateScopedData(props.UPDATE_TIME);
let UPDATE_USER = evaluateScopedData(props.UPDATE_USER);
let UPLOAD_EQP_ID = evaluateScopedData(props.UPLOAD_EQP_ID);

const isShow = ref(true);
const picUrl = ref("");
const picShow = ref(false);
const disabled = ref(false);
const fileList = ref([]);
//是否是图片
const isImage = (name) => {
  let extension = name.substring(name.lastIndexOf("."));
  return extension === ".png" || extension === ".jpg";
};
onMounted(() => {
  getByOffFiles(recipeInfo);
});

//获取byOff文件
const getByOffFiles = (recipeInfo) => {
  recipeInfo.value.MODEL_ID = MODEL_ID;
  recipeInfo.value.EQP_ID = EQP_ID;
  recipeInfo.value.RECIPE_ID = RECIPE_ID;
  recipeInfo.value.RECIPE_VER = RECIPE_VER;
  recipeInfo.value.PROD_TYPE = PROD_TYPE;
  recipeInfo.value.BYOFF_APPROVE_TIME = BYOFF_APPROVE_TIME;
  recipeInfo.value.BYOFF_APPROVE_USER = BYOFF_APPROVE_USER;
  recipeInfo.value.F_APPROVE_TIME = F_APPROVE_TIME;
  recipeInfo.value.F_APPROVE_USER = F_APPROVE_USER;
  recipeInfo.value.S_APPROVE_TIME = S_APPROVE_TIME;
  recipeInfo.value.S_APPROVE_USER = S_APPROVE_USER;
  recipeInfo.value.T_APPROVE_TIME = T_APPROVE_TIME;
  recipeInfo.value.T_APPROVE_USER = T_APPROVE_USER;
  recipeInfo.value.UPDATE_TIME = UPDATE_TIME;
  recipeInfo.value.UPDATE_USER = UPDATE_USER;
  recipeInfo.value.UPLOAD_EQP_ID = UPLOAD_EQP_ID;
  request({
    method: "post",
    url: GetByOffFiles,
    reqData: {
      RECIPE_ID: recipeInfo.value.RECIPE_ID,
      EQP_ID: recipeInfo.value.EQP_ID,
      MODEL_ID: recipeInfo.value.MODEL_ID,
      PROD_TYPE: recipeInfo.value.PROD_TYPE,
      RECIPE_VER: recipeInfo.value.RECIPE_VER,
      BYOFF_APPROVE_TIME: recipeInfo.value.BYOFF_APPROVE_TIME,
      BYOFF_APPROVE_USER: recipeInfo.value.BYOFF_APPROVE_USER,
      F_APPROVE_TIME: recipeInfo.value.F_APPROVE_TIME,
      F_APPROVE_USER: recipeInfo.value.F_APPROVE_USER,
      S_APPROVE_TIME: recipeInfo.value.S_APPROVE_TIME,
      S_APPROVE_USER: recipeInfo.value.S_APPROVE_USER,
      T_APPROVE_TIME: recipeInfo.value.T_APPROVE_TIME,
      T_APPROVE_USER: recipeInfo.value.T_APPROVE_USER,
      UPDATE_TIME: recipeInfo.value.UPDATE_TIME,
      UPDATE_USER: recipeInfo.value.UPDATE_USER,
      UPLOAD_EQP_ID: recipeInfo.value.UPLOAD_EQP_ID,
    },
  }).then((res) => {
    if (res.data.IsOk === true) {
      fileList.value.length = 0;
      res.data.Pics.forEach((p) => {
        fileList.value.push({
          name: p.FileName,
          url: getBase64(
            p.PicBase64Str,
            isImage(p.FileName),
            name.substring(name.lastIndexOf(".") + 1)
          ),
        });
      });
    } else {
      CNotification.openWarning(res.data.Msg);
    }
  });
};

const handleRemove = (file) => {
  ElMessageBox.confirm(t("alert_sfm_004"), "warning", {
    confirmButtonText: t("btn_configm"),
    cancelButtonText: t("tb_btn_cancel"),
    type: "warning",
    draggable: true,
  }).then((type) => {
    // '您确定要删除数据吗?'
    if (type === "confirm") {
      request({
        method: "post",
        url: DelByOffFile,
        reqData: {
          ...recipeInfo.value,
          fileName: file.name,
        },
      }).then((res) => {
        if (res.data.IsOk) {
          fileList.value.splice(
            fileList.value.findIndex((w) => w.name == file.name),
            1
          );
          ElMessage.success(t("colorset_delete_success"));
        }
      });
    }
  });
};

const handleChange = (file) => {
  console.log("-----------上传文件", file);
  //判断文件大小是否超过20M
  if (file.size > 20971520) {
    CNotification.openWarning(t("tg_the_file_size_cannot_exceed")); //文件大小不能超过20M
    return;
  }

  request({
    method: "post",
    url: UpByOffFile,
    reqData: {
      UpFile: file.raw,
      MODEL_ID: recipeInfo.value.MODEL_ID,
      EQP_ID: recipeInfo.value.EQP_ID ? recipeInfo.value.EQP_ID : "ALL",
      RECIPE_ID: recipeInfo.value.RECIPE_ID,
      RECIPE_VER: recipeInfo.value.RECIPE_VER,
      PROD_TYPE: recipeInfo.value.PROD_TYPE,
    },
    file: true,
  })
    .then((res) => {
      if (res.data.IsOk) {
        //上传成功将图片名称更换为返回的名称
        file.name = res.data.FileName;
        //图片将文件转换为blob并且创建url以便显示
        if (isImage(file.name)) {
          Reflect.set(
            file,
            "url",
            URL.createObjectURL(new Blob([file.raw], { type: file.raw.type }))
          );
        }
        fileList.value.push(file);
      } else {
        //上传失败删除该图片
        fileList.value.push(file);
        nextTick(() => {
          fileList.value.splice(
            fileList.value.findIndex((w) => w.name == file.name),
            1
          );
          CNotification.openWarning(t("tg_fail_to_upload")); //上传失败
        });
      }
    })
    .catch((err) => {
      console.log("--------上传byoff图片报错", err);
    });
};

const handlePictureCardPreview = (file) => {
  picUrl.value = file.url;
  // console.log('aaaaaaaaa',isImage(file.name))
  picShow.value = true;
};

const handleDownload = (file) => {
  const link = document.createElement("a");
  link.download = file.name;
  link.target = "_blank";
  if (isImage(file.name)) {
    link.href = file.url;
    link.click();
  } else {
    request({
      method: "post",
      url: DownLoadByOffFile,
      reqData: {
        recipeInfo: recipeInfo.value,
        fileName: file.name,
      },
    }).then((res) => {
      link.href = window.URL.createObjectURL(new Blob([res.data]));
      link.click();
    });
  }
};

const clearStatus = (file) => {
  isShow.value = false;
  fileList.value = [];
};

const getBase64 = (base64, isImg, fileExtension) => {
  if (base64 === "" || base64 == null) {
    return "";
  }
  let dataFmt = "data:image/" + fileExtension + ";base64,";
  if (!isImg) {
    dataFmt = "data:application/x-zip-compressed;base64,";
  }
  var changebase64 = dataFmt + base64.replace(/[\r\n]/g, "");
  return changebase64;
};
</script>

<style scoped>
.bottomLine {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.bottomLine el- .txtPadding {
  padding-left: 10px;
}

.iconSet {
  font-size: 18px;
  margin-left: 10px;
  cursor: pointer;
}
</style>
