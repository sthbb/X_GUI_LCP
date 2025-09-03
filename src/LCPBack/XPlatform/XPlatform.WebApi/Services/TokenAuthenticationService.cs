
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Nebula.Next.Common.Model;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace XPlatform.WebApi.Services
{
    /// <summary>
    /// 验证用户名密码,并生成 JWT Token  
    /// </summary>

    public class TokenAuthenticationService
    {
        private readonly Token _tokenSettings;
        private readonly OpenAuth _oauthSettings;


        /// <summary>
        /// 增加注入的配置oauth SSO认证配置项
        /// </summary>
        /// <param name="settings"></param>
        /// <param name="oauthSettings"></param>
        public TokenAuthenticationService(IOptions<AppSettings> settings, IOptions<OpenAuth> oauthSettings)
        {
            _tokenSettings = settings.Value.Token;
            _oauthSettings = oauthSettings.Value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="permission"></param>
        /// <returns></returns>
        public string GetAuthenticatedForWinform(string uid, string permission)
        {
            var claims = new List<Claim>();
            //加入Token后就能在Controller 中使用 HttpContext.User?.Identity?.Name; 获取当前登录用户名
            claims.Add(new Claim(ClaimTypes.Name, uid));
            //在Token中添加 UserID
            claims.Add(new Claim(CustomClaimTypes.UserID, uid));
            //添加permission 用于API权限验证
            claims.Add(new Claim(CustomClaimTypes.UserPermission, permission));
            //添加Role 用于API Roles角色验证
            List<string> role = new List<string>("admin,user,Manager".Split(','));
            //for  [Authorize(Roles = "admin")]   
            foreach (var r in role)
            {
                claims.Add(new Claim(ClaimTypes.Role, r));
            }
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_tokenSettings.Secret));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            //TokenID
            claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
            //Token生成时间
            claims.Add(new Claim(JwtRegisteredClaimNames.Iat, DateTime.Now.ToString()));
            var jwtToken = new JwtSecurityToken(
               issuer: _tokenSettings.Issuer,
               audience: _tokenSettings.Audience,
               claims: claims.ToArray(),
               //Token 生效时间
               notBefore: DateTime.Now,
               //expires+ClockSkew 时间之后过期  
               expires: DateTime.Now.AddMinutes(_tokenSettings.AccessExpiration),
               signingCredentials: credentials);
            return new JwtSecurityTokenHandler().WriteToken(jwtToken);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="lang"></param>
        /// <returns></returns>
        public async Task<string> GetI18nFromPlatform(string lang)
        {
            string I18N_URL = _oauthSettings.I18N_URL;
            string APP_KEY = _oauthSettings.APP_KEY;
            string APP_SECRET = _oauthSettings.APP_SECRET;
            string CONTENT_TYPE = OpenAuth.CONTENT_TYPE;

            //没包含code,弹出错误
            if (string.IsNullOrWhiteSpace(lang))
            {
                string error = "lang can not be null";
                throw new ArgumentNullException(error);
            }

            //httpClient
            using HttpClient httpClient = new HttpClient();

            //请求的数据
            var reqData = new
            {
                lang,
                appKey = APP_KEY,
                appSecret = APP_SECRET
            };

            using StringContent jsonContent = new(
                     JsonConvert.SerializeObject(reqData),
                     Encoding.UTF8,
                     CONTENT_TYPE
                 );

            using HttpResponseMessage response = await httpClient.PostAsync(
                I18N_URL,
                jsonContent);

            if (!response.IsSuccessStatusCode)
            {
                string error1 = "bad request";
                throw new ArgumentNullException(error1);
            }

            //拿到i18n的结果
            var i8nResult = await response.Content.ReadAsStringAsync();

            //输送给前端
            return i8nResult;
        }


        /// <summary>
        /// 从配置文件读取OAuth登录的Url
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public string GetOpenAuthLoginUrl()
        {
            return _oauthSettings.LOGIN_URL ?? "";
        }


        /// <summary>
        /// 获取OpenAuth的Token
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public async Task<string> GetOpenAuthTokenAndInfo(string code)
        {

            string TOKEN_URL = _oauthSettings.TOKEN_URL;
            string APP_KEY = _oauthSettings.APP_KEY;
            string APP_SECRET = _oauthSettings.APP_SECRET;
            string CONTENT_TYPE = OpenAuth.CONTENT_TYPE;

            //httpClient
            using HttpClient httpClient = new HttpClient();

            //请求的数据
            var reqData = new
            {
                code,
                appKey = APP_KEY,
                appSecret = APP_SECRET
            };

            using StringContent jsonContent = new(
                     JsonConvert.SerializeObject(reqData),
                     Encoding.UTF8,
                     CONTENT_TYPE
                 );

            using HttpResponseMessage response = await httpClient.PostAsync(
                TOKEN_URL,
                jsonContent);

            if (!response.IsSuccessStatusCode)
            {
                string error1 = "bad request";
                throw new ArgumentNullException(error1);
            }

            //拿到token
            var token = await response.Content.ReadAsStringAsync();

            //输送给前端
            return token;
        }


    }
    /// <summary>
    /// 
    /// </summary>
    public static class CustomClaimTypes
    {
        /// <summary>
        /// 
        /// </summary>
        public const string UserID = "UserID";
        /// <summary>
        /// 
        /// </summary>
        public const string UserRole = "UserRole";
        /// <summary>
        /// 
        /// </summary>
        public const string UserPermission = "UserPermission";
    }
}
