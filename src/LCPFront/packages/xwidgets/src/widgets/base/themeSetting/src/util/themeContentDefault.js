export class ThemeContentDefault {
  static selectList = [
    { label: "c_option_1", value: 1 },
    { label: "c_option_2", value: 2 },
  ];
  static checkboxList = [
    { label: "c_option_1", value: "c_option_1" },
    { label: "c_option_2", value: "c_option_2" },
    { label: "c_option_3", value: "c_option_3" }
  ];
  static disabledDate = (time) => {
    return time.getTime() > Date.now();
  };
  static shortcuts = [
    {
      text: "Today",
      value: new Date(),
    },
    {
      text: "Yesterday",
      value: () => {
        const date = new Date();
        date.setTime(date.getTime() - 3600 * 1000 * 24);
        return date;
      },
    },
    {
      text: "A week ago",
      value: () => {
        const date = new Date();
        date.setTime(date.getTime() - 3600 * 1000 * 24 * 7);
        return date;
      },
    },
  ];
  static buttons = [
    {
        type:'primary',
        label:'primary_color',
        icon:'',
        disabled:false,
    },
    {
        type:'success',
        label:'success_color',
        icon:'',
        disabled:false,
    },
    {
        type:'info',
        label:'info_color',
        icon:'',
        disabled:false,
    },
    {
        type:'warning',
        label:'warn_color',
        icon:'',
        disabled:false,
    },
    {
        type:'danger',
        label:'danger_color',
        icon:'',
        disabled:false,
    },
    {
        type:'default',
        label:'tb_menu_icon',
        icon:'Edit',
        disabled:false,
    },
    {
        type:'default',
        label:'tb_menu_disabled',
        icon:'',
        disabled:true,
    },
  ]
  static columns = [
    {
        prop:'date',
        label:'tb_menu_date',
        fixed:true,
        width:150
    },
    {
        prop:'name',
        label:'name',
        fixed:false,
    },
    {
        prop:'state',
        label:'state',
        fixed:false,
    },
    {
        prop:'city',
        label:'city',
        fixed:false,
    },
    {
        prop:'address',
        label:'address',
        fixed:false,
    },
    {
        prop:'zip',
        label:'zip',
        fixed:false,
        width:120
    },
    {
        prop:'Operations',
        label:'a_action',
        fixed:"right",
        width:100
    }
  ]
  static tableData = [
    {
      date: "2016-05-03",
      name: "Tom",
      state: "California",
      city: "Los Angeles",
      address: "No. 189, Grove St, Los Angeles",
      zip: "CA 90036",
      tag: "Home",
      id:1
    },
    {
      date: "2016-05-02",
      name: "Tom",
      state: "California",
      city: "Los Angeles",
      address: "No. 189, Grove St, Los Angeles",
      zip: "CA 90036",
      tag: "Office",
      id:2
    },
    {
      date: "2016-05-04",
      name: "Tom",
      state: "California",
      city: "Los Angeles",
      address: "No. 189, Grove St, Los Angeles",
      zip: "CA 90036",
      tag: "Home",
      id:3
    },
    {
      date: "2016-05-01",
      name: "Tom",
      state: "California",
      city: "Los Angeles",
      address: "No. 189, Grove St, Los Angeles",
      zip: "CA 90036",
      tag: "Office",
      id:4
    },
    {
      date: "2016-09-01",
      name: "Tick",
      state: "California",
      city: "Beijing",
      address: "No. 189, Zhaoyang St, Los Angeles",
      zip: "CA 90036",
      tag: "Office",
      id:5
    }
  ];
}
