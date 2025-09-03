using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Nebula.Next.Common;
using Nebula.Next.Common.Model;
using Newtonsoft.Json;
using RSAExtensions;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using TNT.Engine;
using TNT.Engine.WebQuery;
using WebApiExtends.Logging;
using XPlatform.WebApi;
using XPlatform.WebApi.IServices;
using XPlatform.WebApi.Services;

public class Program
{
    public static void Main(string[] args)
    {
        var svrInfo = CommonStartup.InitServiceInfo(args[0], "EAP", "LCP", true);

        var host = CommonStartup.GetDefaultHost(svrInfo)
        .ConfigureWebHostDefaults(webBuilder =>
        {
            webBuilder
            .UseKestrel((host, options) =>
            {
                options.Configure(host.Configuration.GetSection("Kestrel"));
            })
            .ConfigureServices((host, services) =>
            {
                //添加默认服务
                AddDefaultServices(host, services, svrInfo);
                services.AddSingleton<WebQueryCenter>();//注入WebQuery处理中心
                services.AddScoped<IProjectService, ProjectService>();
                services.AddScoped<IApiService, ApiService>();
                services.AddScoped<IApiCommonSettingsService, ApiCommonSettingsService>();
                services.AddScoped<IApiTestInstanceService, ApiTestInstanceService>();
                services.AddScoped<IInstanceChooseService, InstanceChooseHistService>();
                services.AddScoped<IInstanceTestHistService, InstanceTestHistService>();
                services.AddScoped<IApiChooseService, ApiChooseService>();
                services.AddScoped<IApiGroupService, ApiGroupService>();
                services.AddHttpContextAccessor();
                services.AddScoped<TokenAuthenticationService>();
                services.AddHttpClient();

                services.AddControllers();
                // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
                services.AddEndpointsApiExplorer();
                services.AddSwaggerGen();


                //services.AddHostedService<LoadRedisConfig>();

                //EESQuery 同步
                //services.AddSingleton<EESQueryToRedis>();
                //添加跨域
                services.AddCors(options =>
                {
                    options.AddPolicy("cors", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
                });

            })
            .Configure(Configure);
        })
        .Build();
        WebQueryCenter center = host.Services.GetService<WebQueryCenter>();
        center.SetWebQuerySysName("EC3I");//与EES通信时设置为EES ，如果是服务于web版的EC3I,则需设置与EAP中导入redis的 SQL 栏位内容WEB_QUERY.SYS_NAME一致（通常是与系统名相同，即EC3I）
        host.Run();
    }

    static void Configure(IApplicationBuilder app)
    {
        //使用LogManager,方便普通类写日志
        app.UseLogManager();
        //if (env.IsDevelopment())
        //{//
        var svrInfo = app.ApplicationServices.GetService<ServiceInfo>();
        app.UseDeveloperExceptionPage();
        app.UseSwagger(c => {
            c.RouteTemplate = "swagger/{documentName}/swagger.json";
        });
        app.UseSwaggerUI();
        //}//
        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(svrInfo.Path.WWW)
        });
        app.UseCors("cors");
        //首页拦截器
        app.Use(async (ctx, next) =>
        {
            if (ctx.Request.Path == "" || ctx.Request.Path == "/")
            {
                ctx.Response.Redirect("index.html");
                await Task.FromResult(0);
            }
            else await next.Invoke();
        });
        app.UseRouting();
        //JWT 认证 相关  =>小区门禁
        app.UseAuthentication();
        //权限 验证 相关  =>自己家门钥匙
        app.UseAuthorization();
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
        });
        //启用代理
        //app.UseApiProxy()
        IdentityModelEventSource.ShowPII = true;

    }

    /// <summary>
    /// 生成非对称解密签名凭证
    /// </summary>
    /// <param name="rsaPublicKey"></param>
    /// <returns></returns>
    private static SigningCredentials GetPublicCreds(string rsaPublicKey)
    {
        var rsa = RSA.Create();
        byte[] publickey = Convert.FromBase64String(rsaPublicKey); //公钥
        rsa.ImportPkcs8PublicKey(publickey);
        var key = new RsaSecurityKey(rsa);
        var creds = new SigningCredentials(key, SecurityAlgorithms.RsaPKCS1);
        return creds;
    }

    static void AddDefaultServices(WebHostBuilderContext host, IServiceCollection services, ServiceInfo svrInfo)
    {

        //添加基本服务 载入配置
        var settings = services.AddBaseService(svrInfo, host.Configuration.GetSection("AppSettings"));

        //获取openAuthSection的配置项
        var openAuthSection = host.Configuration.GetSection("AppSettings").GetSection("OpenAuth");
        services.Configure<OpenAuth>(openAuthSection);
        var oauthSettings = openAuthSection.Get<OpenAuth>();

        //公钥
        string rsaPublicKey = oauthSettings.RSA_PUBLIC_KEY ?? string.Empty;
        //获取公钥
        var signingCredentials = GetPublicCreds(rsaPublicKey);



        //向TNT引擎设置数据库连接字符串 
        tnt.AddConnectInfo(settings.ConnStr.DataBase.Key, settings.ConnStr.DataBase.Value, settings.ConnStr.DataBase.Type);
        tnt.AddConnectInfo(settings.ConnStr.DataBase.IndexKey, settings.ConnStr.DataBase.IndexValue, settings.ConnStr.DataBase.IndexType);
        if (settings.ConnStr.DataBase.Type == TNT.Engine.Entity.TntDbType.ORACLE)
        {
            tnt.SetDateToDate();//统一设置日期保存数据格式（为了不同数据库统一日期格式，tnt默认是以字符串形式保存日期，但ORACLE 和POSTGRE如果数据库栏位是日期,则不能以字符串方式保存） 
        }
        services
         //配置日志文件地址及过滤器
         .AddLogManager(o =>
         {
             o.LogFilePath = svrInfo.Path.Log;
             o.LogFileLevel = settings.LogFileLevel;
         })
         //Swagger Settings
         .AddSwaggerGen(c =>
         {
             var securityScheme = new OpenApiSecurityScheme()
             {
                 Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
                 Name = "Authorization",
                 //参数添加在头部
                 In = ParameterLocation.Header,
                 //使用Authorize头部
                 Type = SecuritySchemeType.Http,
                 //内容为以 bearer开头
                 Scheme = "bearer",
                 BearerFormat = "JWT"
             };
             //把所有方法配置为增加bearer头部信息
             var securityRequirement = new OpenApiSecurityRequirement
                {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "bearerAuth"
                                }
                            },
                            new string[] {}
                        }
                };

             c.AddSecurityDefinition("bearerAuth", securityScheme);
             c.AddSecurityRequirement(securityRequirement);

             c.SwaggerDoc("v1", new OpenApiInfo { Title = "XPlatform.WebApi", Version = "v1" });
           
             //Use DocInclusionPredicate to show API
             c.DocInclusionPredicate((docName, apiDesc) =>
             {
                 if (!apiDesc.TryGetMethodInfo(out MethodInfo methodInfo)) return false;
                 var versions = methodInfo.DeclaringType
                                 .GetCustomAttributes(true)
                                 .OfType<ApiExplorerSettingsAttribute>()
                                 .Select(attr => attr.GroupName);
                 if (docName.ToLower() == "v1" && versions.FirstOrDefault() == null)
                 {
                     return true;//Those without ApiExplorerSettings will be displayed in v1
                 }
                 return versions.Any(v => v.ToString() == docName);
             });

             var file = Path.Combine(AppContext.BaseDirectory, "XPlatform.xml");
             var path = Path.Combine(AppContext.BaseDirectory, file);
             c.IncludeXmlComments(path, true);
             c.OrderActionsBy(o => o.RelativePath);
         }
         )
         .AddEndpointsApiExplorer()
        //通过注入HttpContext的访问器对象IHttpContextAccessor来获取当前的HttpContext
        .AddSingleton<IHttpContextAccessor, HttpContextAccessor>()
        //注册策略(Policy)过滤器
        .AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>()
        //关联特性(Attribute)标签与验证过滤器(AuthorizationHandler)
        .AddAuthorization(options =>
        {
            //参数1 和属性里的 Policy 名相对应[Authorize("Permission")], 参数2 Requirements对应AuthorizationHandler
            options.AddPolicy("Permission", policy => policy.AddRequirements(new PolicyRequirement()));
        })
        .AddAuthentication(x =>
        {
            x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(x =>
        {
            x.RequireHttpsMetadata = false;
            x.SaveToken = true;
            x.TokenValidationParameters = new TokenValidationParameters
            {
                //是否验证签名
                ValidateIssuerSigningKey = true,
                //IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(settings.Token.Secret)),
                IssuerSigningKey = signingCredentials.Key,
                //是否验证签发人 
                ValidateIssuer = true,
                ValidIssuer = settings.Token.Issuer,
                //是否验证接收者
                ValidateAudience = true,
                ValidAudience = settings.Token.Issuer,
                //用动态验证的方式，在重新登陆时，刷新token，旧token就强制失效了
                //要验证多用户时, 只使当前用户的旧有token失效, 而其他用户的Token依旧有效
                //AudienceValidator = (m, n, z) =>
                //{//
                //    //获取
                //    return m != null && TokenValidAudience.GetValid(m.FirstOrDefault())
                //}//,
                //是否验证过期
                ValidateLifetime = true,
                //当设置exp和nbf时有效 同时启用ClockSkew 总的Token有效时间 = JwtRegisteredClaimNames.Exp + ClockSkew
                ClockSkew = TimeSpan.FromSeconds(20)//缓冲时间 
            };
        });

        //替换创建控制器的类,控制器默认是有IControllerActivator创建的，替换成由容器创建
        //注意,替换的方法一定要在AddControllers之前。
        //services.Replace(ServiceDescriptor.Transient<IControllerActivator, ServiceBasedControllerActivator>());

        services.AddControllers()
        .AddNewtonsoftJson(o =>
        {
            var settings = o.SerializerSettings;
            //时间序列话格式
            settings.DateFormatHandling = DateFormatHandling.MicrosoftDateFormat;
            settings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
            //允许空值
            settings.NullValueHandling = NullValueHandling.Ignore;
            //样式不做转换
            settings.ContractResolver = null;
            // 忽略循环引用
            settings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            // 不使用驼峰
            //settings.ContractResolver = new DefaultContractResolver()
        });
    }
}