using Microsoft.AspNetCore.Mvc;
using Nebula.Next.Common.RedisCommon;
using XPlatform.WebApi.Dtos.API;
using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Dtos.Projects;
using XPlatform.WebApi.Enums;
using XPlatform.WebApi.IServices;
using XPlatform.WebApi.Services;


namespace XPlatform.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiController : ControllerBase
    {
        private readonly IApiService _apiService;

        private readonly IApiCommonSettingsService  _apiCommonSettingsService;

        private readonly IApiTestInstanceService _apiTestInstanceService;

        private readonly IApiChooseService _apiChooseService;

        private readonly IInstanceChooseService _instanceChooseService;

        private readonly IInstanceTestHistService _instanceTestHistService;

        private readonly IApiGroupService _apiGroupService;

        private Log _log;

        public ApiController(
            IApiService apiService,
            IApiCommonSettingsService apiCommonSettingsService,
            IApiTestInstanceService apitTestInstanceService,
            IApiChooseService apiChooseService,
            IInstanceChooseService instanceChooseService,
            IInstanceTestHistService instanceTestHistService,
            Log log,
            IApiGroupService apiGroupService)
        {
            _apiService = apiService;
            _apiCommonSettingsService = apiCommonSettingsService;
            _apiTestInstanceService = apitTestInstanceService;
            _apiChooseService = apiChooseService;
            _instanceChooseService = instanceChooseService;
            _instanceTestHistService = instanceTestHistService;
            _apiGroupService = apiGroupService;
            _log = log;
        }

        #region 接口

        /// <summary>
        /// 新增接口 手动上传 无文件
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("manual")]
        public async Task<IActionResult> CreateManual([FromForm]CreateManualApiDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _apiService.CreateAsync(input));
            }
            catch (Exception ex)
            {
                res.Data = false;
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }

        /// <summary>
        /// 更新接口
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Update([FromForm] UpdateApiDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _apiService.UpdateAsync(input));
            }
            catch (Exception ex)
            {
                res.Data = false;
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }



        /// <summary>
        /// 获取api详情
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] GetApiDetailInput input)
        {
            var res = new ResOutput<ApiDetailDto>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _apiService.GetAsync(input));
            }
            catch (Exception ex)
            {
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }

        /// <summary>
        /// 获取api集合
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Route("all")]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] GetApisInput input)
        {
            var res = new ResOutput<List<ApiCollapseDto>>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                var apiChooseRes =await _apiChooseService.GetLastChooseAsync(input.ProjectId);
                var apiRes = await _apiService.GetAllAsync(input);
                if (apiChooseRes.Code == BusinessCode.Normal && apiRes.Code == BusinessCode.Normal)
                {
                    //循环查找选中的记录
                    apiChooseRes.Data.ForEach(cho =>
                    {
                        apiRes.Data.ForEach(tag => {
                            var api=tag.Details.FirstOrDefault(w=>w.Id==cho.ApiId);
                            if (api != null)
                            {
                                api.IsChecked = true;
                                api.Status = cho.TestStatus;
                            }
                        });
                    });
                    //循环查找组下面元素是否全选中，如全选中则组也选中
                    apiRes.Data.ForEach(tag =>
                    {
                        var checkedCount = tag.Details.Count(w => w.IsChecked);
                        if (tag.Details.Count == checkedCount)
                        {
                            tag.IsChecked = true;
                        }
                    });
                }
                return Ok(apiRes);
            }
            catch (Exception ex)
            {
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }

        /// <summary>
        /// 删除接口
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("multiDel")]
        public async Task<IActionResult> Delete([FromBody] List<DeleteApiDto> input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _apiService.DeleteAsync(input));
            }
            catch (Exception ex)
            {
                res.Data = false;
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }

        /// <summary>
        /// 根据openapi3.0链接地址创建接口
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("link")]
        public async Task<IActionResult> CreateApiByLink(CreateLinkApiDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _apiService.CreateApiByLinkAsync(input));
            }
            catch (Exception ex)
            {
                res.Data = false;
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }
        /// <summary>
        /// 根据openapi3.0文件创建接口
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("file")]
        public async Task<IActionResult> CreateApiByFile([FromForm]CreateFileApiDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _apiService.CreateApiByFileAsync(input));
            }
            catch (Exception ex)
            {
                res.Data = false;
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }
        /// <summary>
        /// 清空项目接口选择
        /// </summary>
        /// <param name="projectId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("clear")]
        public async Task<IActionResult> ClearApiChoose(string projectId)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _apiChooseService.ClearApiChoose(projectId));
            }
            catch (Exception ex)
            {
                res.Data = false;
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }
        #endregion

        #region 设置

        /// <summary>
        /// 保存通用设置
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("settings")]
        public async Task<IActionResult> SaveCommonSettings([FromBody] SaveCommonSettingsDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _apiCommonSettingsService.SaveCommonSettingsAsync(input));
            }
            catch (Exception ex)
            {
                res.Data = false;
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }
        /// <summary>
        /// 获取通用设置
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="apiGroupId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("settings")]
        public async Task<IActionResult> GetCommonSettings([FromQuery] string projectId,string apiGroupId)
        {
            var res = new ResOutput<SettingsDetailDto>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _apiCommonSettingsService.GetSettingsDetail(projectId,apiGroupId));
            }
            catch (Exception ex)
            {
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }



        /// <summary>
        /// 验证token
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("token")]
        public async Task<IActionResult> GetToken([FromBody] GetTokenInput input)
        {
            var res = new ResOutput<SettingsDetailDto>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _apiCommonSettingsService.GetTokenAsync(input));
            }
            catch (Exception ex)
            {
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }
        /// <summary>
        /// 创建接口选择历史
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("choosehist")]
        public async Task<IActionResult> CreateApiChooseHist([FromBody] CreateApiChooseHistDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _apiChooseService.CreateAsync(input));
            }
            catch (Exception ex)
            {
                res.Data = false;
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }

        /// <summary>
        /// 获取接口响应
        /// </summary>
        /// <param name="apiId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("response")]
        public async Task<IActionResult> GetApiResponse([FromQuery] string apiId)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _apiService.GetApiResponseAsync(apiId));
            }
            catch (Exception ex)
            {
                res.Data = false;
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }

        #endregion

        #region 测试实例

        /// <summary>
        /// 创建测试用例
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("testinstance")]
        public async Task<IActionResult> CreateTestInstance([FromForm] CreateApiTestInstanceDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _apiTestInstanceService.CreateAsync(input));
            }
            catch (Exception ex)
            {
                res.Data = false;
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }

        /// <summary>
        /// 获取测试实例详情
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("testinstance")]
        public async Task<IActionResult> GetTestInstance([FromQuery] GetApiTestInstanceDetailInput input)
        {
            var res = new ResOutput<ApiTestInstanceDetailDto>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _apiTestInstanceService.GetAsync(input));
            }
            catch (Exception ex)
            {
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }

        /// <summary>
        /// 获取测试实例
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("testinstance/all")]
        public async Task<IActionResult> GetAllTestInstance([FromQuery] GetApiTestInstanceInput input)
        {
            var res = new ResOutput<ApiTestInstanceDto>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _apiTestInstanceService.GetAllAsync(input));
            }
            catch (Exception ex)
            {
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }

        /// <summary>
        /// 更新测试实例
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("testinstance")]
        public async Task<IActionResult> UpdateTestInstance([FromForm] UpdateApiTestInstanceDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _apiTestInstanceService.UpdateAsync(input));
            }
            catch (Exception ex)
            {
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }

        /// <summary>
        /// 删除测试实例
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("testinstance")]
        public async Task<IActionResult> DeleteTestInstance([FromQuery] DeleteApiTestInstanceDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _apiTestInstanceService.DeleteAsync(input));
            }
            catch (Exception ex)
            {
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }

        /// <summary>
        /// 获取最新测试实例选择
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("testinstance/lastchoose")]
        public async Task<IActionResult> GetLastChoose([FromQuery] GetLastInstanceChooseDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _instanceChooseService.GetLastInstanceChoose(input));
            }
            catch (Exception ex)
            {
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }

        /// <summary>
        /// 清空项目接口选择
        /// </summary>
        /// <param name="projectId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("testinstance/clear")]
        public async Task<IActionResult> ClearInstanceChoose(string apiId)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _instanceChooseService.ClearInstanceChoose(apiId));
            }
            catch (Exception ex)
            {
                res.Data = false;
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }

        /// <summary>
        /// 测试实例测试
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("testinstance/test")]
        public async Task<IActionResult> InstanceTest([FromForm]InstanceTestDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _apiService.InstanceTestAsync(input));
            }
            catch (Exception ex)
            {
                res.Data = false;
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }

        /// <summary>
        /// 获取接口对应的测试实例信息
        /// </summary>
        /// <param name="apiIds"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("testinstance/instanceinfos")]
        public async Task<IActionResult> GetApiTestInstanceInfosAsync([FromBody] List<string> apiIds)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _apiTestInstanceService.GetApiTestInstanceInfosAsync(apiIds));
            }
            catch (Exception ex)
            {
                res.Data = false;
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }

        /// <summary>
        /// 创建测试实例对应的测试历史
        /// </summary>
        /// <param name="instanceId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("testinstance/hist")]
        public async Task<IActionResult> CreateTestHistory([FromBody] CreateInstanceTestHistDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _instanceTestHistService.CreateAsync(input));
            }
            catch (Exception ex)
            {
                res.Data = false;
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }

        /// <summary>
        /// 获取测试实例对应的测试历史
        /// </summary>
        /// <param name="instanceId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("testinstance/hist")]
        public async Task<IActionResult> GetTestHistory([FromQuery] string instanceId)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _instanceTestHistService.GetTestHistory(instanceId));
            }
            catch (Exception ex)
            {
                res.Data = false;
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }
        #endregion


        #region 接口分组
        /// <summary>
        /// 新增接口组
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("group")]
        public async Task<IActionResult> CreateApiGroup([FromForm] CreateApiGroupDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _apiGroupService.CreateAsync(input));
            }
            catch (Exception ex)
            {
                res.Data = false;
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }

        /// <summary>
        /// 更新接口组
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("group")]
        public async Task<IActionResult> UpdateApiGroup([FromForm] UpdateApiGroupDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _apiGroupService.UpdateAsync(input));
            }
            catch (Exception ex)
            {
                res.Data = false;
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }

        /// <summary>
        /// 获取接口组明细
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("group")]
        public async Task<IActionResult> GetApiGroup([FromQuery] GetApiGroupDetailInput input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _apiGroupService.GetAsync(input));
            }
            catch (Exception ex)
            {
                res.Data = false;
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }

        /// <summary>
        /// 获取所有接口组
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("group/all")]
        public async Task<IActionResult> GetApiGroups([FromQuery] GetApiGroupInput input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                var apiRes = await _apiGroupService.GetAllAsync(input);
                var apiChooseRes = await _apiChooseService.GetLastChooseAsync(input.ProjectId);
                if (apiChooseRes.Code == BusinessCode.Normal && apiRes.Code == BusinessCode.Normal)
                {
                    //循环查找选中的记录
                    apiChooseRes.Data.ForEach(cho =>
                    {
                        apiRes.Data.ForEach(group => {
                            group.ApiCollapses.ForEach(tag =>
                            {
                                var api = tag.Details.FirstOrDefault(w => w.Id == cho.ApiId);
                                if (api != null)
                                {
                                    api.IsChecked = true;
                                    api.Status = cho.TestStatus;
                                    api.HistInstanceCount = cho.InstanceCount;
                                    api.SuccessCount = cho.SuccessCount;
                                    api.FailCount=cho.FailCount;
                                }
                            });
                        });
                    });
                    //循环查找组下面元素是否全选中，如全选中则组也选中
                    apiRes.Data.ForEach(group => {
                        group.ApiCollapses.ForEach(tag =>
                        {
                            var checkApiCount = tag.Details.Count(w => w.IsChecked);
                            if (checkApiCount==tag.Details.Count)
                            {
                                tag.IsChecked = true;
                            }
                        });
                        var checkApiCollapseCount = group.ApiCollapses.Count(w => w.IsChecked);
                        if (checkApiCollapseCount == group.ApiCollapses.Count)
                        {
                            group.IsChecked = true;
                        }
                    });
                }
                return Ok(apiRes);
            }
            catch (Exception ex)
            {
                res.Data = false;
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }

        /// <summary>
        /// 删除接口组
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("group")]
        public async Task<IActionResult> DelApiGroup([FromBody] List<DeleteApiGroupDto> input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _apiGroupService.DeleteAsync(input));
            }
            catch (Exception ex)
            {
                res.Data = false;
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }

        /// <summary>
        /// 获取接口组选项
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("group/options")]
        public async Task<IActionResult> GetApiGroupOptions([FromQuery] GetApiGroupOptionInput input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _apiGroupService.GetApiGroupOptions(input));
            }
            catch (Exception ex)
            {
                res.Data = false;
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }

        #endregion
    }
}
