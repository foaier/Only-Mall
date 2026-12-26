using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
namespace OnlyMall.Admin.Api;

public static class MallAdminApplication
{
    public static void main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        OnlyMall.Infrastructure.Persistence.PersistenceServiceCollectionExtensions.AddOnlyMallPersistence(builder.Services, builder.Configuration);
        var adminCors = new OnlyMall.Application.JavaCompat.Admin.config.GlobalCorsConfig();
        builder.Services.AddCors(options => options.AddDefaultPolicy(adminCors.corsFilter()));
        var adminOpenApi = new OnlyMall.Application.JavaCompat.Admin.config.SpringDocConfig();
        var adminOpenApiInfo = adminOpenApi.mallAdminOpenAPI();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("mall-admin", new Microsoft.OpenApi.Models.OpenApiInfo { Title = adminOpenApiInfo.title, Description = adminOpenApiInfo.description, Version = adminOpenApiInfo.version, License = new Microsoft.OpenApi.Models.OpenApiLicense { Name = adminOpenApiInfo.licenseName, Url = new Uri(adminOpenApiInfo.licenseUrl) } });
            options.AddSecurityDefinition(OnlyMall.Application.JavaCompat.Admin.config.SpringDocConfig.SECURITY_SCHEME_NAME, new Microsoft.OpenApi.Models.OpenApiSecurityScheme { Name = OnlyMall.Application.JavaCompat.Admin.config.SpringDocConfig.SECURITY_SCHEME_NAME, In = Microsoft.OpenApi.Models.ParameterLocation.Header, Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT" });
            options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement { [new Microsoft.OpenApi.Models.OpenApiSecurityScheme { Reference = new Microsoft.OpenApi.Models.OpenApiReference { Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme, Id = OnlyMall.Application.JavaCompat.Admin.config.SpringDocConfig.SECURITY_SCHEME_NAME } }] = Array.Empty<string>() });
            options.OperationFilter<JavaRequestMediaTypeOperationFilter>();
            options.DocumentFilter<AdminOpenApiDocumentFilter>();
        });
        OnlyMall.Shared.Config.RedisServiceCollectionExtensions.AddOnlyMallRedis(builder.Services, builder.Configuration);
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Security.security.util.JwtTokenUtil>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.dao.UmsAdminRoleRelationDao,
            OnlyMall.Infrastructure.JavaCompat.Admin.dao.UmsAdminRoleRelationDaoImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.dao.UmsRoleDao,
            OnlyMall.Infrastructure.JavaCompat.Admin.dao.UmsRoleDaoImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.UmsAdminCacheService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.UmsAdminCacheServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.UmsAdminService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.UmsAdminServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.UmsResourceService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.UmsResourceServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.UmsRoleService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.UmsRoleServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.UmsMenuService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.UmsMenuServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.PmsProductService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.PmsProductServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.OmsOrderService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.OmsOrderServiceImpl>();
        var ossClientSettings = new OnlyMall.Application.JavaCompat.Admin.config.OssConfig(builder.Configuration).ossClient();
        builder.Services.AddSingleton(ossClientSettings);
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.OssService, OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.OssServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.dao.CmsPrefrenceAreaProductRelationDao,
            OnlyMall.Infrastructure.JavaCompat.Admin.dao.CmsPrefrenceAreaProductRelationDaoImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.dao.CmsSubjectProductRelationDao,
            OnlyMall.Infrastructure.JavaCompat.Admin.dao.CmsSubjectProductRelationDaoImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.dao.OmsOrderDao,
            OnlyMall.Infrastructure.JavaCompat.Admin.dao.OmsOrderDaoImpl>();
        builder.Services.AddScoped<OnlyMall.Infrastructure.JavaCompat.Admin.dao.OmsOrderDaoImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.dao.OmsOrderOperateHistoryDao,
            OnlyMall.Infrastructure.JavaCompat.Admin.dao.OmsOrderOperateHistoryDaoImpl>();
        builder.Services.AddScoped<OnlyMall.Infrastructure.JavaCompat.Admin.dao.OmsOrderOperateHistoryDaoImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.dao.PmsMemberPriceDao,
            OnlyMall.Infrastructure.JavaCompat.Admin.dao.PmsMemberPriceDaoImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.dao.PmsProductAttributeValueDao,
            OnlyMall.Infrastructure.JavaCompat.Admin.dao.PmsProductAttributeValueDaoImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.dao.PmsProductDao,
            OnlyMall.Infrastructure.JavaCompat.Admin.dao.PmsProductDaoImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.dao.PmsProductFullReductionDao,
            OnlyMall.Infrastructure.JavaCompat.Admin.dao.PmsProductFullReductionDaoImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.dao.PmsProductLadderDao,
            OnlyMall.Infrastructure.JavaCompat.Admin.dao.PmsProductLadderDaoImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.dao.PmsProductVertifyRecordDao,
            OnlyMall.Infrastructure.JavaCompat.Admin.dao.PmsProductVertifyRecordDaoImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.config.MallSecurityConfig>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Security.security.component.DynamicSecurityService>(provider =>
            provider.GetRequiredService<OnlyMall.Application.JavaCompat.Admin.config.MallSecurityConfig>().dynamicSecurityService());
        var ignoredUrls = new OnlyMall.Application.JavaCompat.Security.security.config.IgnoreUrlsConfig();
        ignoredUrls.setUrls(builder.Configuration.GetSection("secure:ignored:urls").Get<List<string>>() ?? []);
        builder.Services.AddSingleton(ignoredUrls);
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Security.security.component.DynamicSecurityMetadataSource>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Security.security.component.DynamicAuthorizationManager>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Security.security.component.RestAuthenticationEntryPoint>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Security.security.component.RestfulAccessDeniedHandler>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Security.security.component.JwtAuthenticationTokenFilter>(provider =>
            new OnlyMall.Application.JavaCompat.Security.security.component.JwtAuthenticationTokenFilter(
                provider.GetRequiredService<OnlyMall.Application.JavaCompat.Security.security.util.JwtTokenUtil>(),
                username => Task.FromResult<OnlyMall.Application.JavaCompat.Security.security.util.UserDetails?>(
                    provider.GetRequiredService<OnlyMall.Application.JavaCompat.Admin.config.MallSecurityConfig>().userDetailsService()(username)),
                provider.GetRequiredService<IConfiguration>()));
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.OmsOrderSettingService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.OmsOrderSettingServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.PmsProductAttributeCategoryService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.PmsProductAttributeCategoryServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.dao.PmsProductAttributeCategoryDao,
            OnlyMall.Infrastructure.JavaCompat.Admin.dao.PmsProductAttributeCategoryDaoImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.OmsCompanyAddressService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.OmsCompanyAddressServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.OmsOrderReturnReasonService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.OmsOrderReturnReasonServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.CmsPrefrenceAreaService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.CmsPrefrenceAreaServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.CmsSubjectService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.CmsSubjectServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.dao.OmsOrderReturnApplyDao,
            OnlyMall.Infrastructure.JavaCompat.Admin.dao.OmsOrderReturnApplyDaoImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.OmsOrderReturnApplyService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.OmsOrderReturnApplyServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.dao.PmsProductAttributeDao,
            OnlyMall.Infrastructure.JavaCompat.Admin.dao.PmsProductAttributeDaoImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.PmsProductAttributeService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.PmsProductAttributeServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.dao.PmsSkuStockDao,
            OnlyMall.Infrastructure.JavaCompat.Admin.dao.PmsSkuStockDaoImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.PmsSkuStockService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.PmsSkuStockServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.dao.PmsProductCategoryDao,
            OnlyMall.Infrastructure.JavaCompat.Admin.dao.PmsProductCategoryDaoImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.dao.PmsProductCategoryAttributeRelationDao,
            OnlyMall.Infrastructure.JavaCompat.Admin.dao.PmsProductCategoryAttributeRelationDaoImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.PmsProductCategoryService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.PmsProductCategoryServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.dao.SmsCouponDao,
            OnlyMall.Infrastructure.JavaCompat.Admin.dao.SmsCouponDaoImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.dao.SmsCouponProductRelationDao,
            OnlyMall.Infrastructure.JavaCompat.Admin.dao.SmsCouponProductRelationDaoImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.dao.SmsCouponProductCategoryRelationDao,
            OnlyMall.Infrastructure.JavaCompat.Admin.dao.SmsCouponProductCategoryRelationDaoImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.SmsCouponService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.SmsCouponServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.SmsCouponHistoryService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.SmsCouponHistoryServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.SmsHomeBrandService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.SmsHomeBrandServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.SmsHomeRecommendProductService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.SmsHomeRecommendProductServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.SmsHomeNewProductService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.SmsHomeNewProductServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.SmsHomeRecommendSubjectService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.SmsHomeRecommendSubjectServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.SmsHomeAdvertiseService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.SmsHomeAdvertiseServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.SmsFlashPromotionService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.SmsFlashPromotionServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.UmsMemberLevelService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.UmsMemberLevelServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.dao.SmsFlashPromotionProductRelationDao,
            OnlyMall.Infrastructure.JavaCompat.Admin.dao.SmsFlashPromotionProductRelationDaoImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.SmsFlashPromotionProductRelationService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.SmsFlashPromotionProductRelationServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.SmsFlashPromotionSessionService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.SmsFlashPromotionSessionServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.UmsResourceCategoryService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.impl.UmsResourceCategoryServiceImpl>();
        builder.Services.AddScoped<OnlyMall.Application.JavaCompat.Admin.service.PmsBrandService,
            OnlyMall.Infrastructure.JavaCompat.Admin.service.PmsBrandServiceImpl>();

        builder.Services.AddSingleton<OnlyMall.Shared.Exception.GlobalExceptionHandler>();
        builder.Services.AddExceptionHandler<OnlyMall.Shared.Exception.GlobalExceptionHandler>();
        builder.Services.AddProblemDetails();
        builder.Services.AddScoped<OnlyMall.Shared.Log.WebLogAspect>();
        builder.Services.AddControllers(options =>
        {
            options.Filters.AddService<OnlyMall.Shared.Log.WebLogAspect>();
        })
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
                options.JsonSerializerOptions.Converters.Add(new OnlyMall.Shared.Serialization.JavaDateTimeJsonConverter());
            })
            .ConfigureApiBehaviorOptions(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var missingRequiredQueryParameter = context.ModelState.Values
                    .SelectMany(value => value.Errors)
                    .Any(error => error.ErrorMessage.StartsWith("A value for the '", StringComparison.Ordinal));
                if (missingRequiredQueryParameter)
                {
                    var statusCode = string.Equals(context.HttpContext.Request.Path.Value, "/flashSession/selectList", StringComparison.OrdinalIgnoreCase)
                        && !context.HttpContext.Request.Query.ContainsKey("flashPromotionId")
                        ? StatusCodes.Status500InternalServerError
                        : StatusCodes.Status400BadRequest;
                    return new Microsoft.AspNetCore.Mvc.ObjectResult(
                        OnlyMall.Shared.Api.CommonResult<object?>.unauthorized(
                            "Full authentication is required to access this resource")) { StatusCode = statusCode };
                }

                return new Microsoft.AspNetCore.Mvc.ObjectResult(
                    context.HttpContext.RequestServices.GetRequiredService<OnlyMall.Shared.Exception.GlobalExceptionHandler>()
                        .handleValidException(context.ModelState))
                { StatusCode = StatusCodes.Status200OK };
            };
        });

        var app = builder.Build();
        app.UseExceptionHandler();
        app.UseMiddleware<OnlyMall.Shared.Web.JavaRequestParamMiddleware>();
        app.UseCors();
        app.Use(async (context, next) =>
        {
            if (HttpMethods.IsGet(context.Request.Method) && context.Request.Path == "/swagger-ui/")
            {
                context.Response.Redirect(adminOpenApi.addViewControllers());
                return;
            }
            await next();
        });
        app.MapGet("/swagger-ui.html", () => Results.Redirect("/swagger-ui/index.html"));
        app.UseSwagger(options => options.RouteTemplate = "v3/api-docs/{documentName}");
        app.UseSwaggerUI(options => { options.RoutePrefix = "swagger-ui"; options.SwaggerEndpoint("/v3/api-docs/mall-admin", "mall-admin"); });
        app.UseMiddleware<OnlyMall.Admin.Api.AdminSecurityMiddleware>();

        app.MapControllers();

        app.Run();
    }
}
public sealed class AdminOpenApiDocumentFilter : Swashbuckle.AspNetCore.SwaggerGen.IDocumentFilter
{
    public void Apply(OpenApiDocument document, Swashbuckle.AspNetCore.SwaggerGen.DocumentFilterContext context)
    {
        var info = new OnlyMall.Application.JavaCompat.Admin.config.SpringDocConfig().mallAdminOpenAPI();
        document.ExternalDocs = new OpenApiExternalDocs { Description = info.externalDescription, Url = new Uri(info.externalUrl) };
    }
}
