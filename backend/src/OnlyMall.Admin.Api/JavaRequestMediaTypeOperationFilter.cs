using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace OnlyMall.Admin.Api;

public sealed class JavaRequestMediaTypeOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (context.MethodInfo.DeclaringType?.Name == "PmsProductController"
            && context.MethodInfo.Name == "getList"
            && context.ApiDescription.RelativePath?.Contains("product/simpleList", StringComparison.OrdinalIgnoreCase) == true)
        {
            var keyword = operation.Parameters?.FirstOrDefault(parameter => parameter.In == ParameterLocation.Query && parameter.Name == "keyword");
            if (keyword is not null) keyword.Required = true;
        }
        if (operation.RequestBody is null || operation.RequestBody.Content.ContainsKey("multipart/form-data")) return;
        if (!operation.RequestBody.Content.TryGetValue("application/json", out var jsonContent)) return;
        operation.RequestBody.Content = new Dictionary<string, OpenApiMediaType> { ["application/json"] = jsonContent };
    }
}
