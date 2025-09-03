using Microsoft.AspNetCore.Mvc;
using Nebula.Next.Common.RedisCommon;
using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Dtos.Projects;
using XPlatform.WebApi.Enums;
using XPlatform.WebApi.IServices;

namespace XPlatform.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectService _projectService;
        private Log _log;

        public ProjectController(IProjectService projectService, Log log)
        {
            _projectService = projectService;
            _log = log;
        }

        /// <summary>
        /// 获取项目详情
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] GetProjectDetailInput input)
        {
            var res = new ResOutput<ProjectDetailDto>
            {
                Code = BusinessCode.Normal
            };
            try
            { 
                return Ok(await _projectService.GetAsync(input));
            }
            catch (Exception ex)
            {
                res.Code = BusinessCode.Expection;
                res.Msg=ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }

        /// <summary>
        /// 删除项目
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] DeleteProjectDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _projectService.DeleteAsync(input));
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
        /// 新增项目
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProjectDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _projectService.CreateAsync(input));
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
        /// 更新项目
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateProjectDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _projectService.UpdateAsync(input));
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
        /// 获取项目集合
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Route("all")]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] GetProjectInput input)
        {
            var res = new ResOutput<PagedResultDto<ProjectDto>>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _projectService.GetAllAsync(input));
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
        /// 获取项目选项
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Route("options")]
        [HttpGet]
        public async Task<IActionResult> GetProjectOptions([FromQuery] GetProjectOptionInput input)
        {
            var res = new ResOutput<List<OptionDto>>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _projectService.GetProjectOptions(input));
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
        /// 获取项目新增方式
        /// </summary>
        /// <param name="projectId"></param>
        /// <returns></returns>
        [Route("info")]
        [HttpGet]
        public async Task<IActionResult> GetProjectInfo([FromQuery] string projectId)
        {
            var res = new ResOutput<string>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _projectService.GetProjectInfo(projectId));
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
        /// 生成项目副本
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Route("copy")]
        [HttpPost]
        public async Task<IActionResult> CopyProject([FromBody] CopyProjectDto input)
        {
            var res = new ResOutput<bool>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _projectService.CopyProject(input));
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
        /// 下载文件
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("download")]
        public async Task<IActionResult> DownLoadFile(string fileName)
        {
            try
            {
                var fileData = await System.IO.File.ReadAllBytesAsync(System.IO.Path.Combine("Files", fileName));
                return File(fileData, "application/octet-stream");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 根据名称获取项目
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("name")]
        public async Task<IActionResult> GetByName([FromQuery]string name)
        {
            var res = new ResOutput<ProjectDetailDto>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                return Ok(await _projectService.GetByNameAsync(name));
            }
            catch (Exception ex)
            {
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
                _log.AddError(ex.Message, ex);
            }
            return Ok(res);
        }
    }
}
