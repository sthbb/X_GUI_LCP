using GraphQL;
using Newtonsoft.Json;
using XPlatform.WebApi.Dtos.API;
using XPlatform.WebApi.Models;

namespace XPlatform.WebApi.Utils
{
    public class FormDataParamsUtil
    {
        /// <summary>
        /// 处理表单参数
        /// </summary>
        /// <param name="configDataPath"></param>
        /// <param name="formDataParams"></param>
        public static async Task FormDataProcess(string configDataPath, List<FormDataParam> formDataParams)
        {
            if (formDataParams != null && formDataParams.Count > 0)
            {
                for (var i = 0; i < formDataParams.Count; i++)
                {
                    var p = formDataParams[i];
                    if (p.ParamType == CommonConstants.FORM_DATA_FILE && p.ParamFileValue != null)
                    {
                        var filePath = await SaveFile(p.ParamFileValue,configDataPath);
                        p.ParamValue = filePath.Replace(configDataPath + Path.DirectorySeparatorChar, "");
                        p.FileName = Path.GetFileName(filePath);
                    }
                    p.ParamFileValue = null;
                }
            }
        }

        /// <summary>
        /// 保存文件
        /// </summary>
        /// <param name="upFile"></param>
        /// <param name="configDataPath"></param>
        /// <param name="oldFilePath"></param>
        /// <returns></returns>
        private static async Task<string> SaveFile(IFormFile upFile,string configDataPath, string oldFilePath = null)
        {
            var upFilePath = Path.Combine(configDataPath, "upFiles");
            //不存在上传路径则创建
            if (!Directory.Exists(upFilePath))
            {
                Directory.CreateDirectory(upFilePath);
            }
            var dayFilePath = Path.Combine(upFilePath, DateTime.Now.ToString("yyyy-MM-dd"));
            if (!Directory.Exists(dayFilePath))
            {
                Directory.CreateDirectory(dayFilePath);
            }
            var fileName = Path.GetFileNameWithoutExtension(upFile.FileName) + "_" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + Path.GetExtension(upFile.FileName);
            var filePath = Path.Combine(dayFilePath, fileName);
            using (Stream fileStream = new FileStream(filePath, FileMode.Create))
            {
                await upFile.CopyToAsync(fileStream);
            }
            if (!string.IsNullOrWhiteSpace(oldFilePath))
            {
                File.Delete(Path.Combine(configDataPath, oldFilePath));
            }
            return filePath;
        }

        /// <summary>
        /// 处理历史文件，文件改变则删除历史图片
        /// </summary>
        /// <param name="configDataPath"></param>
        /// <param name="hisFormData"></param>
        /// <param name="currentFormData"></param>
        public static void ProcessHisFile(string configDataPath, string hisFormData, List<FormDataParam> currentFormData)
        {
            if (!string.IsNullOrWhiteSpace(hisFormData) && hisFormData != "null")
            {
                //历史图片路径
                var hisFilePaths = JsonConvert.DeserializeObject<List<FormDataParam>>(hisFormData)
                    .Where(w => w.ParamType == CommonConstants.FORM_DATA_FILE).Select(s => s.ParamValue).ToList();
                if (hisFilePaths.Count > 0)
                {
                    //当前图片路径
                    var curFilePaths = currentFormData.Where(w => w.FileName != null && w.FileName != "null").Select(s => s.ParamValue).ToList();
                    if (curFilePaths.Count == 0)
                    {
                        hisFilePaths.ForEach(op =>
                        {
                            File.Delete(Path.Combine(configDataPath, op));
                        });
                    }
                    else
                    {
                        //查询不存的历史图片路径
                        var notExistsFilePath = hisFilePaths.Where(w => !curFilePaths.Contains(w)).ToList();
                        notExistsFilePath.ForEach(op =>
                        {
                            File.Delete(Path.Combine(configDataPath, op));
                        });
                    }
                }
            }
        }
    }
}
