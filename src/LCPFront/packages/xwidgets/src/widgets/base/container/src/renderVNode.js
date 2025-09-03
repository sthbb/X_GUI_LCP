import { h, defineComponent } from "vue"
export default defineComponent({
    props:{
        type:String,
        default:'div'
    },
    setup(props, { slots }) {
        const slot = slots.default ? slots.default?.() : []
        // return () => {
        //     return h(props.type, null, [
        //         slot.map((item) => {
        //             return h('div',{class:'c-container-body'}, item);
        //         })
        //     ])
        // }
        return ()=>h(props.type,null,slot)
    }
})
