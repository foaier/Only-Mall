using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace OnlyMall.Demo.Api;

public sealed class JavaRequestMediaTypeOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (operation.RequestBody is null || operation.RequestBody.Content.ContainsKey("multipart/form-data")) return;
        if (!operation.RequestBody.Content.TryGetValue("application/json", out var jsonContent)) return;
        operation.RequestBody.Content = new Dictionary<string, OpenApiMediaType> { ["application/json"] = jsonContent };
    }
}
