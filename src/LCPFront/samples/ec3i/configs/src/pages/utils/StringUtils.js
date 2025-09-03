export default {
  /**
   * 判断是否null
   * @param data
   */
  isEmptyOrNull(data) {
    return data == "" || data == undefined || data == null ? true : false;
  },
};
