using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using OnlyMall.Application.JavaCompat.Demo.demo.config;

namespace OnlyMall.Demo.Api;

public sealed class SpringDocDocumentFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        var metadata = new SpringDocConfig().mallAdminOpenAPI();
        swaggerDoc.ExternalDocs = new OpenApiExternalDocs
        {
            Description = metadata.externalDescription,
            Url = new Uri(metadata.externalUrl)
        };
    }
}
