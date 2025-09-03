import { baseFormItemDefinition } from "@/registers/definitions";
export const Definition = {
    name: "CCheckBox",
    label: "CCheckBox", //程序的显示名称
    description: "复选框组件",
    containerMode: "none", //是否是容器组件 none | container | form | app
    scopedMode: "use", //是否创建自身数据域 use | create
    propsDefinition: {
        ...baseFormItemDefinition.propsDefinition,
        /**
         * 选项说明
         */
        option: {
            type: String, //类型
            required: false, //非必填
            default: () => null, //默认值
            edit: "input-text", //选择或表达式编辑器
            label: "选项说明", //名称
            description: "选项说明", //描述
            isExpression: true, // 是支持表达式
            isI18n: false, //是否支持多国语言
        },
        /**
         * 按钮模式
         * @values "default"|"button"
         */
        optionType: {
            type: String, //类型
            required: false, //非必填
            default: () => "default", //默认值
            options: [
                {
                    label: "默认",
                    value: "default",
                },
                {
                    label: "按钮",
                    value: "button",
                },
            ], //属性的选项

            edit: "input-options", //选择或表达式编辑器
            label: "按钮模式", //名称
            description: "按钮模式", //描述
            isExpression: true, // 是支持表达式
            isI18n: false, //是否支持多国语言
        },
        /**
         * 标识真值
         */
        trueValue: {
            type: [String, Number, Boolean], //类型
            required: false, //非必填
            default: () => true, //默认值
            edit: "input-text", //选择或表达式编辑器
            label: "标识真值", //名称
            description: "标识真值", //描述
            isExpression: true, // 是支持表达式
            isI18n: false, //是否支持多国语言
        },
        /**
         * 标识假值
         */
        falseValue: {
            type: [String, Number, Boolean], //类型
            required: false, //非必填
            default: () => false, //默认值
            edit: "input-text", //选择或表达式编辑器
            label: "标识假值", //名称
            description: "标识假值", //描述
            isExpression: true, // 是支持表达式
            isI18n: false, //是否支持多国语言
        }
    },
    //方法的定义
    methodsDefinition: {},
    //事件的定义
    eventsDefinition: {
        //支持的事件列表
        supports: [
            {
                name: "change",
                label: "值变化事件",
                description: "值变化事件",
            },
        ],
    },
};
