import Axios from '@/apis/customerAxios'
import storage from './localData'
import enEl from 'element-plus/dist/locale/en.mjs'
import cnEl from 'element-plus/dist/locale/zh-cn.mjs'
import koEl from 'element-plus/dist/locale/ko.mjs'
import cnVX from 'vxe-table/lib/locale/lang/zh-CN'
import enVX from 'vxe-table/lib/locale/lang/en-US'
import i18n from './i18n'

export default{
    
    lang: {
        en_US: "en_US",
        ko: "ko",
        zh_CN: "zh_CN",
        setEn() {
            this.setLanguage(this.en_US);
        },
        setCn() {
            this.setLanguage(this.zh_CN);
        },
        setKo() {
            this.setLanguage(this.ko);
        },
        setLanguage(lang) {
            let other = {};
            switch (lang) {
                case this.en_US:
                    other = Object.assign(enVX, enEl)
                    break;
                case this.ko:
                    other = Object.assign(enVX, koEl) //xeTable暂时没有韩语语言包，用英语代替
                    break;
                case this.zh_CN:
                default:
                    other = Object.assign(cnVX, cnEl)
                    break;
            }
            Axios.get('/Auth/GetI18n?lang=' + lang)
                .then(response => {
                    i18n.global.setLocaleMessage(lang, Object.assign(JSON.parse(response.data.Data), other));
                    i18n.global.locale = lang;
                    storage.lang.set(lang);
                });
        },
    },
}
