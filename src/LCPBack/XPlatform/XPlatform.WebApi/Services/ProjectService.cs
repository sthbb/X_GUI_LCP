using GraphQL;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Options;
using Nebula.Next.Common.Extensions;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Newtonsoft.Json;
using System.Linq.Expressions;
using System.Security.Policy;
using System.Xml.Linq;
using TNT.Engine;
using TNT.Engine.Entity;
using TNT.Engine.Utilities;
using XPlatform.WebApi.Dtos.API;
using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Dtos.Projects;
using XPlatform.WebApi.Enums;
using XPlatform.WebApi.IServices;
using XPlatform.WebApi.Models;
using XPlatform.WebApi.Services.Base;
using XPlatform.WebApi.Utils;

namespace XPlatform.WebApi.Services
{
    public class ProjectService : BaseService,IProjectService
    {
        private readonly RedisKey _apiRedisKey = RedisKey.Cache_Project;

        public ProjectService(
            IHttpContextAccessor httpContextAccessor,
            Basic basic,
            IOptions<AppSettings> options,
            ServiceInfo serviceInfo,
            Log log) : base(httpContextAccessor,basic, options,serviceInfo, log)
        {
        }

        /// <summary>
        /// 创建项目
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task<ResOutput<bool>> CreateAsync(CreateProjectDto input)
        {
            var res = new ResOutput<bool> { 
                Code=BusinessCode.Normal,
                Data=true
            };
            //进行验证
            var validateRes = ValidateName(input.Name);
            if (validateRes)
            { 
                return AbnormalTaskRes(res, CommonConstants.NAME_EXISTS);
            }
            //将传进来的dto转换为实体
            var project = (Project)input;
            //当前时间
            var currentTime = DateTime.Now;
            project.ID = Guid.NewGuid().ToString();
            project.CREATE_TIME = currentTime;
            project.CREATE_USER = UserId;
            EventInfoSetting(project, OperateEvent.Create,currentTime);

            try
            {
                res.Data= tnt.Insert(project);
                //成功同步redis
                if (res.Data)
                {
                    _basic.SetRedis(_apiRedisKey, project.ID, JsonConvert.SerializeObject(project));
                }
            } 
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }
            
            return Task.FromResult(res); 
        }
        /// <summary>
        /// 删除项目
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task<ResOutput<bool>> DeleteAsync(DeleteProjectDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                var project = GetModel<Project>(_apiRedisKey, input.Id);
                if (project == null)
                {
                    return AbnormalTaskRes(res, CommonConstants.PROJECT_NOT_EXISTS);
                }
                project.IS_DELETE = true.ToString();
                EventInfoSetting(project, OperateEvent.Delete);
                res.Data = tnt.Update(project);
                if (res.Data)
                {
                    _basic.DelRedis(RedisKey.Cache_Project, project.ID);
                }

            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }

            return Task.FromResult(res);
        }

        /// <summary>
        /// 获取项目列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task<ResOutput<PagedResultDto<ProjectDto>>> GetAllAsync(GetProjectInput input)
        {
            var res = new ResOutput<PagedResultDto<ProjectDto>>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                //先获取缓存数据中的项目
                var projectEnumerables = _basic.RedisValEnumerable<Project>(_apiRedisKey);
                Expression<Func<Project, bool>> redisFilter = w =>true;
                if (!string.IsNullOrWhiteSpace(input.Key))
                {
                    redisFilter = redisFilter.And(w => w.NAME.Contains(input.Key));
                }
                if (input.AddMode.HasValue)
                {
                    redisFilter = redisFilter.And(w => w.ADD_MODE==input.AddMode);
                }

                if (projectEnumerables.Any(redisFilter.Compile()))
                {
                    var datas = projectEnumerables.Where(redisFilter.Compile()).OrderByDescending(o => o.CREATE_TIME).Skip((input.CurrentPage - 1) * input.PageSize).Take(input.PageSize).Select(s => (ProjectDto)s).ToList();
                    res.Data = new PagedResultDto<ProjectDto>
                    {
                        Datas = datas,
                        Total = datas.Count,
                    };
                    return Task.FromResult(res);
                }
                //如果redis查询数量为0则继续查数据库
                var dbFilters = new List<ValueTuple<string, OperatorType, object>>() {
                    ("IS_DELETE",OperatorType.Equal, false.ToString())
                };
                if (!string.IsNullOrWhiteSpace(input.Key))
                {
                    dbFilters.Add(("NAME", OperatorType.Like, input.Key));
                }
                if (input.AddMode.HasValue)
                {
                    dbFilters.Add(("ADD_MODE", OperatorType.Equal, input.AddMode));
                }
                var pageData = tnt.SelectByPageByOperator<Project>(input.CurrentPage,input.PageSize,new List<(string, string)> { ("CREATE_TIME", "DESC") },dbFilters.ToArray());
                res.Data = new PagedResultDto<ProjectDto> { 
                    Datas = pageData.data.Select(s => (ProjectDto)s).ToList(),
                    Total = pageData.total,
                };
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }
            return Task.FromResult(res);
        }

        /// <summary> 
        /// 获取项目详情
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task<ResOutput<ProjectDetailDto>> GetAsync(GetProjectDetailInput input)
        {
            var res = new ResOutput<ProjectDetailDto>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                var project = GetModel<Project>(_apiRedisKey, input.Id);
                if (project == null)
                {
                    return AbnormalTaskRes(res, CommonConstants.PROJECT_NOT_EXISTS);
                }
                res.Data = (ProjectDetailDto)project;
                return Task.FromResult(res);
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }

            return Task.FromResult(res);
        }

        /// <summary>
        /// 更新项目
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task<ResOutput<bool>> UpdateAsync(UpdateProjectDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal,
                Data = true
            };
            var project = GetModel<Project>(_apiRedisKey, input.Id);
            if (project == null)
            {
                return AbnormalTaskRes(res, CommonConstants.PROJECT_NOT_EXISTS);
            }
            //进行验证
            var validateRes = ValidateName(input.Name,input.Id);
            if (validateRes)
            {
                return AbnormalTaskRes(res, CommonConstants.NAME_EXISTS);
            }
            //赋值修改
            project.NAME = input.Name;
            project.SERVER_PROXY = input.ServerProxy;
            project.DATASOURCE_NAME = input.DataSourceName;
            project.DATASOURCE_DESC = input.DataSourceDesc;
            project.END_POINT = input.EndPoint;
            project.BUCKET=input.Bucket;
            project.IS_OSS_CONFIG = input.IsOssConfig;
            project.ADD_MODE = input.AddMode;
            EventInfoSetting(project, OperateEvent.Update);
            try
            {
                res.Data = tnt.Update(project);
                //成功同步redis
                if (res.Data)
                {
                    _basic.SetRedis(_apiRedisKey, project.ID, JsonConvert.SerializeObject(project));
                }
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }

            return Task.FromResult(res);
        }

        /// <summary>
        /// 判断项目名是否重复
        /// </summary>
        /// <param name="name"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        private bool ValidateName(string name, string id = null)
        {
            //先获取缓存数据中的项目
            var projectEnumerables = _basic.RedisValEnumerable<Project>(_apiRedisKey);
            Expression<Func<Project, bool>> redisFilter = w => w.NAME==name &&w.IS_DELETE==false.ToString();
            if (!string.IsNullOrWhiteSpace(id))
            {
                redisFilter = redisFilter.And(w => w.ID != id);
            }
            if (projectEnumerables.Any(redisFilter.Compile()))
            {
                return true;
            }
            //如果redis不存在继续查数据库
            var dbFilter = new List<ValueTuple<string, OperatorType, object>>
            {
                ("NAME", OperatorType.Equal, name),
                ("IS_DELETE", OperatorType.Equal, false.ToString())
            };
            if (!string.IsNullOrWhiteSpace(id))
            {
                dbFilter.Add(("ID", OperatorType.NotEqual, id));
            }
            return tnt.SelectByOperator<Project>(dbFilter.ToArray()).Any();
        }

        /// <summary>
        /// 获取项目下拉列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task<ResOutput<List<OptionDto>>> GetProjectOptions(GetProjectOptionInput input)
        {
            var res = new ResOutput<List<OptionDto>>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                //先获取缓存数据中的项目
                var projectEnumerables = _basic.RedisValEnumerable<Project>(_apiRedisKey);
                Expression<Func<Project, bool>> redisFilter = w => true;
                if (!string.IsNullOrWhiteSpace(input.Key))
                {
                    redisFilter = redisFilter.And(w => w.NAME.Contains(input.Key));
                }
                if (projectEnumerables.Any(redisFilter.Compile()))
                {
                    res.Data = projectEnumerables.Where(redisFilter.Compile()).OrderByDescending(o=>o.CREATE_TIME).Select(s => new OptionDto
                    {
                        Label = s.NAME,
                        Value = s.ID
                    }).ToList();
                    return Task.FromResult(res);
                }
                //如果redis查询数量为0则继续查数据库
                var dbFilters = new List<ValueTuple<string, OperatorType, object>>() {
                    ("IS_DELETE",OperatorType.Equal, false.ToString())
                };
                if (!string.IsNullOrWhiteSpace(input.Key))
                {
                    dbFilters.Add(("NAME", OperatorType.Like, input.Key));
                }
                res.Data = tnt.SelectByOperator<Project>(dbFilters.ToArray()).OrderByDescending(o=>o.CREATE_TIME).Select(s => new OptionDto { 
                    Label = s.NAME,
                    Value = s.ID
                }).ToList();
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }
            return Task.FromResult(res);
        }

        /// <summary>
        /// 获取项目基本信息
        /// </summary>
        /// <param name="projectId"></param>
        /// <returns></returns>
        public Task<ResOutput<ProjectInfoDto>> GetProjectInfo(string projectId)
        {
            var res = new ResOutput<ProjectInfoDto>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                var project = GetModel<Project>(_apiRedisKey, projectId);
                if (project == null)
                {
                    return AbnormalTaskRes(res, CommonConstants.PROJECT_NOT_EXISTS);
                }
                res.Data = (ProjectInfoDto)project;
                return Task.FromResult(res);
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }

            return Task.FromResult(res);
        }


        /// <summary>
        /// 创建项目副本
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task<ResOutput<bool>> CopyProject(CopyProjectDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal,
                Data = true
            };
            //获取项目
            var project = GetModel<Project>(_apiRedisKey,input.ProjectId);
            if (project == null)
            {
                return AbnormalTaskRes(res, CommonConstants.PROJECT_NOT_EXISTS);
            }
            //进行验证
            var validateRes = ValidateName(input.CopyName);
            if (validateRes)
            {
                return AbnormalTaskRes(res, CommonConstants.NAME_EXISTS);
            }
            var currentTime = DateTime.Now;
            //赋值修改
            project.ID = Guid.NewGuid().ToString();
            project.NAME = input.CopyName;
            project.CREATE_TIME = currentTime;
            project.CREATE_USER = UserId;
            EventInfoSetting(project, OperateEvent.Create);
            var transHelper = new TransactionHelper();
            transHelper.AddInsertTrans(project);
            var projectIdField = "PROJECT_ID";
            //获取项目对应的接口组
            var apiGroups = _basic.RedisValEnumerable<ApiGroup>(RedisKey.Cache_ApiGroup).Where(w=>w.PROJECT_ID== input.ProjectId).ToList();
            if (apiGroups.Count == 0)
            {
                apiGroups = tnt.Select<ApiGroup>((projectIdField, input.ProjectId));
            }
            //获取项目对应的接口
            var apisEnumerable = _basic.RedisValEnumerable<Api>(RedisKey.Cache_ApiList).Where(w => w.PROJECT_ID == input.ProjectId);
            if (!apisEnumerable.Any())
            {
                apisEnumerable = tnt.Select<Api>((projectIdField, input.ProjectId));
            }
            //获取项目对应的测试实例
            var apiTestInstancesEnumerable= _basic.RedisValEnumerable<ApiTestInstance>(RedisKey.Cache_ApiTestInstance).Where(w => w.PROJECT_ID == input.ProjectId);
            if (!apiTestInstancesEnumerable.Any())
            {
                apiTestInstancesEnumerable= tnt.Select<ApiTestInstance>((projectIdField, input.ProjectId));
            }
            var addApis = new List<Api>();
            var addApiTestInstances=new List<ApiTestInstance>();
            var addCommonSettings = new List<ApiCommonSettings>();
            //获取通用设置
            var commonSettingsEnumerable=_basic.RedisValEnumerable<ApiCommonSettings>(RedisKey.Cache_ApiCommonSettingsList).Where(w=>w.PROJECT_ID==input.ProjectId);
            if (!commonSettingsEnumerable.Any())
            {
                commonSettingsEnumerable= tnt.Select<ApiCommonSettings>((projectIdField, input.ProjectId));
            }
            //获取项目通用设置
            var projectCommonSettings=commonSettingsEnumerable.FirstOrDefault(w=>w.API_GROUP_ID==CommonConstants.ALL);
            if (projectCommonSettings != null)
            {
                projectCommonSettings.ID=Guid.NewGuid().ToString();
                projectCommonSettings.PROJECT_ID = project.ID;
                transHelper.AddInsertTrans(projectCommonSettings);
                addCommonSettings.Add(projectCommonSettings);
            }
            
            //循环接口组创建新的接口组副本
            apiGroups.ForEach(apiGroup =>
            {
                var hisGroupId=apiGroup.ID;
                //获取该组对应的接口
                var groupApis = apisEnumerable.Where(w => w.API_GROUP_ID == apiGroup.ID).ToList();
                addApis.AddRange(groupApis);
                apiGroup.ID = Guid.NewGuid().ToString();
                apiGroup.PROJECT_ID = project.ID;
                apiGroup.CREATE_TIME = currentTime;
                apiGroup.CREATE_USER = UserId;
                EventInfoSetting(apiGroup, OperateEvent.Create,currentTime);
                transHelper.AddInsertTrans(apiGroup);
                //查询组对应的通用设置
                var groupCommonSettings = commonSettingsEnumerable.FirstOrDefault(w => w.API_GROUP_ID == hisGroupId);
                if (groupCommonSettings != null)
                {
                    groupCommonSettings.ID=Guid.NewGuid().ToString() ;
                    groupCommonSettings.PROJECT_ID = project.ID;
                    groupCommonSettings.API_GROUP_ID = apiGroup.ID;
                    transHelper.AddInsertTrans(groupCommonSettings);
                    addCommonSettings.Add(groupCommonSettings);
                }
                //创建组对应的接口
                groupApis.ForEach(ga =>
                {
                    //获取接口对应的测试实例
                    var apiTestInstances= apiTestInstancesEnumerable.Where(w=>w.API_ID==ga.ID).ToList();
                    addApiTestInstances.AddRange(apiTestInstances);
                    ga.ID= Guid.NewGuid().ToString();
                    ga.PROJECT_ID = project.ID;
                    ga.API_GROUP_ID=apiGroup.ID;
                    ga.CREATE_TIME = currentTime;
                    ga.CREATE_USER = UserId;
                    EventInfoSetting(ga, OperateEvent.Create,currentTime);
                    transHelper.AddInsertTrans(ga);
                    //创建对应接口的测试实例
                    apiTestInstances.ForEach(t =>
                    {
                        t.ID= Guid.NewGuid().ToString();
                        t.API_ID = ga.ID;
                        t.PROJECT_ID= project.ID;
                        t.API_GROUP_ID= apiGroup.ID;
                        t.CREATE_TIME = currentTime;
                        t.CREATE_USER = UserId;
                        EventInfoSetting(t, OperateEvent.Create, currentTime);
                        transHelper.AddInsertTrans(t);
                    });

                });
            });


            try
            {
                res.Data = transHelper.RunTransaction()>0;
                //成功同步redis
                if (res.Data)
                {
                    _basic.SetRedis(_apiRedisKey, project.ID, JsonConvert.SerializeObject(project));
                    apiGroups.ForEach(g =>
                    {
                        _basic.SetRedis(RedisKey.Cache_ApiGroup, g.ID, JsonConvert.SerializeObject(g));
                    });
                    addCommonSettings.ForEach(c =>
                    {
                        _basic.SetRedis(RedisKey.Cache_ApiCommonSettingsList, c.ID, JsonConvert.SerializeObject(c));
                    });
                    addApis.ForEach(a =>
                    {
                        _basic.SetRedis(RedisKey.Cache_ApiList, a.ID, JsonConvert.SerializeObject(a));
                    });
                    addApiTestInstances.ForEach(t =>
                    {
                        _basic.SetRedis(RedisKey.Cache_ApiTestInstance, t.ID, JsonConvert.SerializeObject(t));
                    });

                }
            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }

            return Task.FromResult(res);
        }

        /// <summary> 
        /// 根据名称获取项目详情
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public Task<ResOutput<ProjectDetailDto>> GetByNameAsync(string name)
        {
            var res = new ResOutput<ProjectDetailDto>
            {
                Code = BusinessCode.Normal,
            };
            try
            {
                var project = _basic.RedisValEnumerable<Project>(RedisKey.Cache_Project).FirstOrDefault(w => w.NAME == name);
                if (project != null)
                {
                    res.Data = (ProjectDetailDto)project;
                    return Task.FromResult(res);
                }
                project = tnt.Select<Project>(("IS_DELETE", false.ToString()), ("NAME", name)).FirstOrDefault();
                if (project == null)
                {
                    return AbnormalTaskRes(res, CommonConstants.PROJECT_NOT_EXISTS);
                }
                res.Data = (ProjectDetailDto)project;
                return Task.FromResult(res);

            }
            catch (Exception ex)
            {
                ResSettingError(res, ex, msg: ex.Message);
            }

            return Task.FromResult(res);
        }
    }
}
