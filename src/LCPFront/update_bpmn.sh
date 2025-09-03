#!/bin/bash
set -xe

#当前目录
CURRENT_DIR=$(cd $(dirname $0); pwd)

#BPMN_DESIGN
BPMN_DESIGN_GIT=http://36.153.106.18:38008/EAP_Common/BPMDesign.git
BPMN_DESIGN_LOCAL=./packages/BPMDesign

#BPM_ENGINEE
BPM_ENGINEE_GIT=http://36.153.106.18:38008/EAP_Common/DesignEngine.git
BPM_ENGINEE_LOCAL=$BPMN_DESIGN_LOCAL/packages/DesignEngine

#BPMN_DESIGN
if test -e $BPMN_DESIGN_LOCAL
then
    cd $BPMN_DESIGN_LOCAL && git pull
else
    git clone $BPMN_DESIGN_GIT  $BPMN_DESIGN_LOCAL
fi


cd $CURRENT_DIR
echo "当前目录_:"$PWD


#BPM_ENGINEE
if test -e $BPM_ENGINEE_LOCAL
then
    cd $BPM_ENGINEE_LOCAL && git pull
else
    git clone $BPM_ENGINEE_GIT  $BPM_ENGINEE_LOCAL
fi

cd $CURRENT_DIR
