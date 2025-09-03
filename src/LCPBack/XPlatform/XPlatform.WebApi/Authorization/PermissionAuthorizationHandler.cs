using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Threading.Tasks;
using XPlatform.WebApi.Services;

namespace XPlatform.WebApi
{
    /// <summary>
    /// 权限验证策略鉴别
    /// </summary>
    internal class PermissionAuthorizationHandler : AuthorizationHandler<PolicyRequirement>
    {
        

        public PermissionAuthorizationHandler()
        {
  
        }
        /// <summary>
        /// 相当于授权验证过滤器,不过和过滤器还是有区别, context中不带有完整HttpContext 使用时注意
        /// </summary>
        /// <param name="context">HandlerContext</param>
        /// <param name="requirement">AddPolicy("Permission"时传入的参数</param>
        /// <returns></returns>
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PolicyRequirement requirement)
        {
            var routeValues = (context.Resource as HttpContext).Request.RouteValues;
            var controllerName = routeValues["controller"].ToString();
            var actionName = routeValues["action"].ToString();
            // 是否经过登录验证
            var isAuthenticated = context.User.Identity.IsAuthenticated;
            //Token里带的UserPermission
            var userPermission = context.User.Claims.SingleOrDefault(c => c.Type == CustomClaimTypes.UserPermission)?.Value.Split(',');

            /***var userName = context.User.Claims.SingleOrDefault(c => c.Type == CustomClaimTypes.UserID)?.Value;*/

            if (isAuthenticated && userPermission.Contains($"{controllerName}_{actionName}"))
            {
                /*** _logger.LogInformation($"Now: {age} requirement :{ requirement.Age}");*/
                context.Succeed(requirement);
            }
            else context.Fail();
            return Task.CompletedTask;
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public class PolicyRequirement : IAuthorizationRequirement
    {

    }
}

