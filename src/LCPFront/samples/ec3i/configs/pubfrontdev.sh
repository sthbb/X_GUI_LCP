#!/bin/bash
set -xe

#服务器地址
SERVER_ADDR=192.168.1.163
#服务器端口
SERVER_PORT=22
#服务器用户名
SERVER_UNAME=root
#服务器密码
SERVER_PWD=Aa9568#in985
#部署的目录
DEPLOY_PATH=/home/eap/www
#程序目录名
WEB_DIR=EC3I_V3
#WEB生成结果目录
DIST_OUTDIR=./dist
#上传的临时目录改名用
PASS_DIR='./EC3I_V3'
#代码根目录
ROOT_PATH=../../../../..

#PLINK.exe
PLINK=$ROOT_PATH/tools/ci/plink.exe
#PSCP.exe
PSCP=$ROOT_PATH/tools/ci/pscp.exe



#在远程服务器执行指令
function REMOTE_CMD {
  echo ${1}>tmpcmd.txt
  echo y | $PLINK -C -P $SERVER_PORT -pw $SERVER_PWD -ssh $SERVER_UNAME@$SERVER_ADDR -m ./tmpcmd.txt
  rm ./tmpcmd.txt
}


#拷贝到远程
function COPY_TO_REMOTE {
  echo y | $PSCP -P $SERVER_PORT -pw $SERVER_PWD -r -ssh $1 $SERVER_UNAME@$SERVER_ADDR:$2
}


#高亮打印
function LIGHT_PRINT { 
 echo -e "\033[32m ${1} \033[0m"
}


#删除本地前端编译后的目录
rm -rf $DIST_OUTDIR
LIGHT_PRINT "已清除上次编译结果"

#本地构建发布#
pnpm run build
LIGHT_PRINT "本地前端构建完毕"

#移动
mv $DIST_OUTDIR $PASS_DIR
#临时拷贝一下后续规范后不再需要这段脚本
mkdir $PASS_DIR/src
cp -r ./src/schema $PASS_DIR/src/schema

#停止服务
REMOTE_CMD "systemctl stop ec3i_v3"
LIGHT_PRINT "服务已停止"


#删除远程服务的目录
REMOTE_CMD "rm -rf ${DEPLOY_PATH}/${WEB_DIR}"
LIGHT_PRINT "前端远程目录已删除"


#将本地文件拷贝到远程服务
COPY_TO_REMOTE $PASS_DIR  $DEPLOY_PATH
LIGHT_PRINT "已将前端生成结果上传至服务器"


#开启服务
REMOTE_CMD "systemctl start ec3i_v3"
LIGHT_PRINT "服务已开启"


#重启服务
REMOTE_CMD "systemctl restart ec3i_v3"
LIGHT_PRINT "服务已重启"


#改回原来的目录
mv $PASS_DIR $DIST_OUTDIR



LIGHT_PRINT "${SERVER_ADDR}前端已发布完毕"


#发布3DFMB
#3DFMB的目录
#DIR3DFMB=../3DFMB

#重命名
#mv $DIR3DFMB/index.html $DIR3DFMB/index2.html

#3DFMB上传至远程服务器
#COPY_TO_REMOTE  "${DIR3DFMB}/**"  "${DEPLOY_PATH}/${WEB_DIR}" 
#LIGHT_PRINT "已将3DFMB上传至服务器"

#重命名回来
#mv $DIR3DFMB/index2.html $DIR3DFMB/index.html

#LIGHT_PRINT "3DFMB已经发布完毕"


#处理中文乱码的问题
#REMOTE_CMD "convmv -f GBK -t UTF-8 -r --notest ${DEPLOY_PATH}/${WEB_DIR}"
#LIGHT_PRINT "中文编码转换完成"

#发布成功
#LIGHT_PRINT "发布成功"

exit 0