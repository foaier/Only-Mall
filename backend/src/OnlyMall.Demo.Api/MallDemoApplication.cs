using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using OnlyMall.Application.JavaCompat.Demo.demo.config;
using OnlyMall.Application.JavaCompat.Demo.demo.service;
using OnlyMall.Infrastructure.JavaCompat.Demo.demo.config;
using OnlyMall.Infrastructure.JavaCompat.Demo.demo.service.impl;
using OnlyMall.Shared.Log;

namespace OnlyMall.Demo.Api;

public class MallDemoApplication
{
    public static void main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        OnlyMall.Infrastructure.Persistence.SpringEnvironment.Apply(builder.Configuration, "mall-demo");
        OnlyMall.Shared.Web.SpringServlet.ConfigurePort(builder, 8082);
        LogstashAppender.Configure(builder.Services, builder.Configuration, "mall-demo");
        OnlyMall.Infrastructure.Persistence.PersistenceServiceCollectionExtensions.AddOnlyMallPersistence(builder.Services, builder.Configuration);
        OnlyMall.Shared.Config.RedisServiceCollectionExtensions.AddOnlyMallRedis(builder.Services, builder.Configuration);
        RestTemplateServiceCollectionExtensions.AddDemoRestTemplate(builder.Services, builder.Configuration);
        builder.Services.AddScoped<DemoService, DemoServiceImpl>();
        builder.Services.AddSingleton<RestTemplateConfig>();
        builder.Services.AddMemoryCache();
        builder.Services.AddScoped<SecurityConfig>();
        builder.Services.AddScoped<DemoUserDetailsService>();
        // Demo scans com.macro.mall.demo only. The common controller advice that
        // converts SQL syntax errors to a 200 response belongs to the other hosts.
        builder.Services.AddExceptionHandler<OnlyMall.Shared.Web.SpringBootError>();
        builder.Services.AddProblemDetails();
        builder.Services.AddEndpointsApiExplorer();
        var demoOpenApi = new SpringDocConfig();
        builder.Services.AddSwaggerGen(options =>
        {
            var metadata = demoOpenApi.mallAdminOpenAPI();
            options.SwaggerDoc("mall-demo", new Microsoft.OpenApi.Models.OpenApiInfo
            {
                Title = metadata.title,
                Description = metadata.description,
                Version = metadata.version,
                License = new Microsoft.OpenApi.Models.OpenApiLicense
                {
                    Name = metadata.licenseName,
                    Url = new Uri(metadata.licenseUrl)
                }
            });
            options.AddSecurityDefinition(metadata.securitySchemeName, new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Name = metadata.securitySchemeName,
                Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                Scheme = metadata.scheme,
                BearerFormat = metadata.bearerFormat,
                In = Microsoft.OpenApi.Models.ParameterLocation.Header
            });
            options.DocumentFilter<SpringDocDocumentFilter>();
            options.OperationFilter<JavaRequestMediaTypeOperationFilter>();
            options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
            {
                {
                    new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                    {
                        Reference = new Microsoft.OpenApi.Models.OpenApiReference
                        {
                            Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                            Id = metadata.securitySchemeName
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });
        builder.Services.AddControllers(options =>
        {
            OnlyMall.Shared.Web.JavaMvcBinding.Configure(options, servletExceptionResponse: false);
        })
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
                options.JsonSerializerOptions.Converters.Add(new OnlyMall.Shared.Serialization.JavaDateTimeJsonConverter());
            })
            .ConfigureApiBehaviorOptions(options =>
            {
                options.SuppressMapClientErrors = true;
                options.InvalidModelStateResponseFactory = OnlyMall.Shared.Web.SpringBootError.InvalidRequest;
            });
        var app = builder.Build();
        OnlyMall.Shared.Web.SpringServlet.Configure(app, "mall-demo");
        app.UseExceptionHandler();
        app.UseStatusCodePages(OnlyMall.Shared.Web.SpringBootError.WriteStatus);
        using (var scope = app.Services.CreateScope())
            scope.ServiceProvider.GetRequiredService<SecurityConfig>().filterChain(app);
        var views = new Dictionary<string, string>(StringComparer.Ordinal);
        demoOpenApi.addViewControllers(views);
        app.UseMiddleware<OnlyMall.Infrastructure.Web.SpringOperationsMiddleware>("mall-demo", views);
        app.UseMiddleware<OnlyMall.Shared.Web.JavaRequestParamMiddleware>();
        app.UseWhen(OnlyMall.Infrastructure.Web.SpringOperationsMiddleware.IsRenderingDocument,
            docs => docs.UseSwagger(options => options.RouteTemplate = "v3/api-docs/{documentName}"));
        app.MapControllers();
        app.Run();
    }
}
