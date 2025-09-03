<template>
  <div class="approval-container">
    <div class="rules-box">
      <template v-if="rules.length === 0">
        <div @click="addRule" :class="[approvalType === 'see' ? 'no-rules common-style disabled-approval' : 'no-rules common-style']">
          <i class="el-icon-plus" />
        </div>
      </template>
      <template
        v-if="rules.length > 0 && rules.length < 4"
      >
        <div v-for="(rule, index) in rules" :key="index">
          <div class="rules-content common-style">
            <div class="rule-approval">
              <div class="approval-level">{{ `${rule.APPROVE_LEVEL}${"级审批"}` }}</div>
              <div class="approval-name" v-if="showState">{{ rule.IS_APPROVE===true? rule.FiNANL_APPROVE_USER:getUsers(rule)}}</div>
              <div class="approval-name" v-else>{{ getUsers(rule)}}</div>
              <div class="approval-state" v-if="showState">{{getState(index,rule)}}</div>
            </div>
            <div class="add-rule common-icon" v-if="type === 'edit'">
              <i
                v-if="index === rules.length - 1 && index < 2"
                class="el-icon-circle-plus-outline icon-add"
                @click="addRule"
              />
              <i class="el-icon-edit-outline" @click="toEditRule(rule)" />
            </div>
            <div class="del-rule common-icon" @click="delRule(index)" v-if="type === 'edit'">
              <i class="el-icon-remove-outline" />
            </div>
          </div>
          <div v-if="index !== rules.length - 1">
            <svg height="80" width="160">
              <polygon
                points="70,0 90,0 90,40 110,40 80,80 50,40 70,40 70,0"
                fill="#409eff"
              />
            </svg>
          </div>
        </div>
      </template>
    </div>
    <el-dialog
      :title="modelType === 'add' ? '审批节点' : '编辑审批节点'"
      :visible.sync="dialogVisible"
      width="30%"
      :before-close="
        () => {
          cancelDialog();
        }
      "
    >
      <div>
        <el-form :model="editRule" ref="addApprovalRule">
          <el-form-item :label="'审批级别'" prop="APPROVE_LEVEL">{{
            editRule.APPROVE_LEVEL
          }}</el-form-item>
          <el-form-item :label="'审批人'" prop="APPROVE_USERS" :rules="[{ required: true, message: '请选择审批人' }]">
            <el-select
              filterable
              clearable
              multiple
              v-model="editRule.APPROVE_USERS"
              :placeholder="'请选择审批人'"
            >
              <el-option
                v-for="item in approvalSelectUsers"
                :key="item.USER_ID"
                :label="item.USER_NAME"
                :value="item.USER_ID"
              />
            </el-select>
          </el-form-item>
        </el-form>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button @click="cancelDialog">{{"取消"}}</el-button>
        <el-button type="primary" @click="submitForm('addApprovalRule')"
          >{{"确认"}}</el-button
        >
      </span>
    </el-dialog>
  </div>
</template>
<script>
export default {
  props: ["approvalUsers","approvalConfig","approvalType","showState"],
  data() {
    return {
      rules: this.approvalConfig || [],
      approvalSelectUsers: this.approvalUsers || [],
      dialogVisible: false,
      editRule: {
        APPROVE_LEVEL: this.approvalConfig.length || 0,
        APPROVE_USERS: [],
        APPROVE_STATE:''
      },
      modelType: "add",
      type:this.approvalType || 'edit'
    };
  },
  created() {
  },
  computed: {
     getState(){
       return function(index=0,data={}){
        const stateMap = new Map([
          [0,data.IS_APPROVE  ? "已审批" : "待审批"],
          [1,data.IS_APPROVE ? "已审批" : "待审批"],
          [2,data.IS_APPROVE ? "已完成" : "待审批"],
        ])
        return stateMap.get(index)
      }
    },
    getUsers(){
      return function(rule){
        return this.approvalSelectUsers.filter(v=>{
          return rule.APPROVE_USERS.includes(v.USER_ID)
        }).map(v=>v.USER_NAME).join(",")
      }
    }
  },
  watch:{
    approvalUsers(newData){
      this.approvalSelectUsers = newData;
    },
    approvalConfig(newData){
      this.rules = newData;
      this.editRule = newData.length > 0 ? newData[newData.length - 1] : { APPROVE_LEVEL: 0, APPROVE_USERS: [],APPROVE_STATE:''}
    },
    approvalType(type){
      this.type = type;
    }
  },
  methods: {
    // 取消弹框
    cancelDialog(){
      this.dialogVisible = false
      this.editRule = {...this.editRule,APPROVE_LEVEL:this.editRule.APPROVE_LEVEL-1}
    },
    // 添加审批
    addRule(){
      if(this.type === 'edit'){
        this.dialogVisible = true
        this.modelType = "add";
        this.editRule = {...this.editRule,APPROVE_LEVEL:this.editRule.APPROVE_LEVEL+1,APPROVE_USERS:[]}
      }
    },
    // 删除审批
    delRule(index) {
      this.rules = this.rules.slice(0, index);
      this.editRule.APPROVE_LEVEL = index;
      this.$emit("change",this.rules)
    },
    //编辑审批
    toEditRule(rule) {
      this.dialogVisible = true
      this.modelType = "edit";
      this.editRule = {...rule};
    },
    //审批
    submitForm(formName) {
      this.$refs[formName].validate((valid) => {
        if (!valid) {
          return false;
        }
        this.dialogVisible = false;
        if (this.modelType === "edit") {
          this.rules[this.editRule.APPROVE_LEVEL - 1] = this.editRule;
        }else{
          const APPROVE_STATE = this.rules.length === 0 ? 'O1' : (this.rules.length === 1 ? 'O2' : 'Y')
          this.rules.push({...this.editRule,APPROVE_STATE});
        }
        this.$emit("change",this.rules)
      });
    }
  },
};
</script>
<style lang="scss" scoped>
.approval-container {
  .rules-box {
    .common-style {
      width: 100%;
      border: 1px solid #ccc;
      border-radius: 10px;
      margin-bottom: 10px;
      display: flex;
      align-items: center;
      justify-content: center;
      padding: 10px;
      box-sizing: border-box;
      &:last-child{
        margin-bottom: 0 !important;
      }
    }
    .no-rules {
      height: 100px;
      font-size: 30px;
      cursor: pointer;
    }
    .rules-content {
      min-height: 100px;
      position: relative;
      .rule-approval{
        width: 100%;
        text-align: center;
        .approval-level{
          font-size: 20px;
          font-weight: bold;
        }
        .approval-state{
          padding: 0 10px;
          background: #54B095;
          color: #fff;
          width: max-content;
          margin: 0 auto;
          border-radius: 6px;
          transform: scale(0.8);
        }
        .approval-name{
          line-height: 1;
          margin-top:6px;
        }
      }
      .common-icon {
        position: absolute;
        top: 50%;
        transform: translateY(-50%);
        font-size: 30px;
        color: #ccc;
        display: none;
        cursor: pointer;
        z-index: 1;
      }
      .del-rule {
        left: -30px;
      }
      .add-rule {
        right: -30px;
        width: 30px;
        ///deep/ .icon-add {
        //  margin-bottom: 16px;
        //}
      }
      &:hover {
        .common-icon {
          display: block;
        }
      }
    }
  }
  .disabled-approval{
    background-color: #F5F7FA;
    border-color: #E4E7ED;
    color: #C0C4CC;
  }
}
</style>
