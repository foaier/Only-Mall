using Microsoft.AspNetCore.Http;
using OnlyMall.Application.JavaCompat.Admin.dto;
namespace OnlyMall.Application.JavaCompat.Admin.service;
public interface OssService
{
    OssPolicyResult policy();
    OssCallbackResult callback(HttpRequest request);
}
