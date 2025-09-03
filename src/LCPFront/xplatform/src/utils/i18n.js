/**
 * Created by DingLiangLiang on 2020/4/9.
 */
'use strict';
import {createI18n} from 'vue-i18n'
const i18n=createI18n({
    locale:'zh',      //默认中文
    silentTranslationWarn: true,    //不输出找不到警告信息
    messages: {
        en: {
          default: 'default',
        },
        zh: {
          default: '默认',
        }
    },
})

export default i18n