#!/bin/bash
set -xe

#服务器地址
SERVER_ADDR=192.168.1.163
#服务器端口
SERVER_PORT=22
#服务器用户名
SERVER_UNAME=root
#服务器密码
SERVER_PWD=qwe#1234
#部署的目录
DEPLOY_PATH=/home/eap/service
#程序目录名
EXE_DIR=XPlatform
#可执行文件的名称
EXE_NAME=XPlatform.WebApi.dll
#编译结果目录
RELEASE_OUTDIR=./bin/Release/net7.0/$EXE_DIR
#PLINK.exe
PLINK=../tools/ci/plink.exe
#PSCP.exe
PSCP=../tools/ci/pscp.exe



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

#删除文件夹下的XPlatform.xml
if test -e ./XPlatform.xml
then
    rm ./XPlatform.xml
else
    echo '无需删除./xplatform.xml'
fi


#清理缓存
dotnet clean
LIGHT_PRINT "清理完毕"

#还原
#dotnet restore
#LIGHT_PRINT "nuget已经还原"


#删除本地编译后的目录
#rm -rf $RELEASE_OUTDIR
#LIGHT_PRINT "已清除上次编译结果"

#本地构建发布#
dotnet publish -c Release -f net7.0 -r linux-x64 --self-contained true  -o $RELEASE_OUTDIR
LIGHT_PRINT "本地后台构建完毕"

#停止服务
REMOTE_CMD "systemctl stop xplatform"
LIGHT_PRINT "服务已停止"


#删除远程服务的目录
REMOTE_CMD "rm -rf ${DEPLOY_PATH}/${EXE_DIR}"
LIGHT_PRINT "后台远程目录已删除"


#将本地文件拷贝到远程服务
COPY_TO_REMOTE $RELEASE_OUTDIR  $DEPLOY_PATH
LIGHT_PRINT "已将本地编译结果上传至服务器"


#修改可执行程序权限
REMOTE_CMD "chmod -R 755 ${DEPLOY_PATH}/${EXE_DIR}/${EXE_NAME}"
LIGHT_PRINT "可执行权限已修改完毕"


#开启服务
REMOTE_CMD "systemctl start xplatform"
LIGHT_PRINT "服务已开启"


#重启服务
REMOTE_CMD "systemctl start xplatform"
LIGHT_PRINT "服务已重启"


LIGHT_PRINT "${SERVER_ADDR}后台已发布完毕"

exit 0