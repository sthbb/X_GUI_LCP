using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using XPlatform.WebApi.Dtos.API;
using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Enums;
using XPlatform.WebApi.Services;

namespace XPlatform.WebApi.Controllers
{
    /// <summary>
    /// 权限验证相关
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]/[Action]")]
    public class AuthController : ControllerBase
    {
        private readonly TokenAuthenticationService _authService;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="authService"></param>
        public AuthController(TokenAuthenticationService authService)
        {
            this._authService = authService;
        }

        /// <summary>
        /// 18n翻译
        /// </summary>
        /// <param name="lang"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult> GetI18n([FromQuery] string lang = "zh_CN")
        {
            var res = new ResOutput<string>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                //通过自定义的OAuth协议获取lang(多国语言)
                res.Data = await _authService.GetI18nFromPlatform(lang);
                //输送给前端
                return Ok(res);
            }
            catch (Exception ex)
            {
                res.Code = BusinessCode.Expection;
                res.Msg= ex.Message;
            }
            return Ok(res);
        }

        /// <summary>
        /// 从配置文件读取OAuth登录的Url
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetOpenAuthLoginUrl()
        {
            var res = new ResOutput<string>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                //获取登录的Url
                res.Data = _authService.GetOpenAuthLoginUrl();
                return Ok(res);
            }
            catch (Exception ex)
            {
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
            }
            return Ok(res);
        }

        /// <summary>
        /// 接入DNO登录部分
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult> OpenAuthenticate(string code)
        {
            var res = new ResOutput<string>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                //没包含code,弹出错误
                if (string.IsNullOrWhiteSpace(code))
                {
                    return BadRequest("code can not be null");
                }
                //通过自定义的OAuth协议获取tokenAndInfo
                res.Data = await _authService.GetOpenAuthTokenAndInfo(code);
                //输送给前端
                return Ok(res);
            }
            catch (Exception ex)
            {
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
            }
            return Ok(res);
        }

        /// <summary>
        ///第三方获取token测试
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Route("/api/auth/token")]
        public async Task<ActionResult> TestGetToken(TestGetTokenInput input)
        {
            var res = new ResOutput<TokenResDto>
            {
                Code = BusinessCode.Normal
            };
            try
            {
                if (input.AppKey != "a94d404d8ebd427" || input.AppSecret != "044340db3f6344a")
                {
                    res.Code = BusinessCode.Expection;
                    res.Msg = "appkey或appsercet不正确";
                    return Ok(res);
                }
                if (input.UserId != "admin" || input.Password != "1")
                { 
                    res.Code=BusinessCode.Expection;
                    res.Msg = "用户名或密码错误";
                    return Ok(res);
                }
                res.Data = new TokenResDto
                {
                    Token = "eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJJZCI6ImM1MjBlNDBmLWI4NzMtNGI1Yi04YTZlLTIzNDI1NmVlMGJhYiIsImh0dHA6Ly9zY2hlbWFzLnhtbHNvYXAub3JnL3dzLzIwMDUvMDUvaWRlbnRpdHkvY2xhaW1zL25hbWVpZGVudGlmaWVyIjoiYWRtaW4iLCJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoiQWRtaW5pc3RyYXRvciIsIk5hbWVFbiI6IiIsIkxhbmd1YWdlIjoiemhfQ04iLCJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9lbWFpbGFkZHJlc3MiOiIyMzM2NUBxcS5jb20iLCJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9tb2JpbGVwaG9uZSI6IiIsIk9yZ0lkIjoiMjJkMTgwMDItMWI3ZS00MzM0LThhNDktZWM2Zjc0YWMxNTJhIiwiT3JnTmFtZSI6IuaXoOmUoeiKr-S6q-S_oeaBr-enkeaKgOaciemZkOWFrOWPuCIsIk9yZ0Z1bGxOYW1lIjoiIiwiUm9sZUlkIjoiNTA2MjAyODktZmI4YS00M2E0LTkwN2MtNDRmOWYzZGU1N2EyOzNhMGJjNThiLWRkMDUtMzg2Yi03ZjFhLWZlNWJhODA4YTFjZTszYTBiYjBlNy1lMjFiLWZkNjUtZDRiZi0xYTk2YTg4Y2VjMDAiLCJSb2xlTmFtZSI6IueuoeeQhuWRmDtRQV_mtYvor5VfMDAzO1FBX-a1i-ivlV8wMDEiLCJodHRwOi8vc2NoZW1hcy5taWNyb3NvZnQuY29tL3dzLzIwMDgvMDYvaWRlbnRpdHkvY2xhaW1zL3JvbGUiOlsiSE9NRXwxIiwiUFJPSkVDVF9NQU5BR0VSfDEiLCJBUElfTUFOQUdFUnwxIl0sImV4cCI6MTY5NTc2ODQzMSwiaXNzIjoid3V4aXhpbnhpYW5nLmNvbSIsImF1ZCI6Ind1eGl4aW54aWFuZy5jb20ifQ.XOVk6JZVh2igAHxYVfMhB5Qbc7kZNL3qTDO6jRsVcGfhzuA_qUlfI6oIkQjKXc-h_8rXv1wwUs8qJalAwDvjyJ0fH7dIp0URx64xod9KP2wULrVE6qzuY70pTRa6wsMYDqVXPrbYr4_AIe5gB9RRqXVlGjp3heCsVchlyoMi94fHUF1YW1kl7AIdSgYIxVHy2vjj57M8hOY6d9Ke-a7EGT6joGga4UAiPn4ILtPmKD4ryPF2hv6_A4juNC7sgznP1OPnZw7na99EcQFxUGB4YerGEO8yrYGZI002DyNiP7Wnijysdzb9uz74pLtM1jUuFEA0o60yD4GUKRpOJbWD3Q",
                    ExpirationTime=3600
                };
                return Ok(res);
            }
            catch (Exception ex)
            {
                res.Code = BusinessCode.Expection;
                res.Msg = ex.Message;
            }
            return Ok(res);
        }

    }
}
