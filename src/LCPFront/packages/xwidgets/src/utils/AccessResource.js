export class AccessResource {
  // src/assets目录下面的资源
  static getAssetsResource(path) {
    const resources = import.meta.glob(`@/assets/**/*.*`, { eager: true });
    const staticResources = {};
    Object.keys(resources).forEach((key) => {
      const temp = key.split("/assets/");
      const name = temp.length === 2 ? temp[1].replace("/", "_") : "";
      if (name) {
        staticResources[name] = resources[key].default;
      }
    });
    if (path) {
      const temp = path.split("/assets/");
      const name = temp.length === 2 ? temp[1].replace("/", "_") : "";
      return staticResources[name] ? staticResources[name] : "";
    } else {
      return staticResources;
    }
  }
}
