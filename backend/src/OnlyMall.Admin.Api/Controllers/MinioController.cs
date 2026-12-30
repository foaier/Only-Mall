using OnlyMall.Shared.Log;
using OnlyMall.Admin.Api.Storage;
using Microsoft.AspNetCore.Mvc;
using Minio.DataModel.Args;
using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Shared.Api;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("minio")]
public sealed class MinioController(IConfiguration configuration, ILogger<MinioController> logger) : ControllerBase
{
    private string endpoint => configuration["minio:endpoint"] ?? "http://localhost:9000";
    private string bucketName => configuration["minio:bucketName"] ?? "mall";
    private string accessKey => configuration["minio:accessKey"] ?? "minioadmin";
    private string secretKey => configuration["minio:secretKey"] ?? "minioadmin";

    [HttpPost("upload")]
    [OperationSummary("文件上传")]
    [Consumes("multipart/form-data")]
    public async Task<CommonResult<MinioUploadDto>> upload(IFormFile file)
    {
        var cancellationToken = HttpContext.RequestAborted;
        try
        {
            var store = new JavaMinioClient(endpoint, bucketName, accessKey, secretKey);
            var (client, missing) = await store.OpenForUploadAsync(cancellationToken);
            using var minioClient = client;
            if (!missing && await minioClient.BucketExistsAsync(new BucketExistsArgs().WithBucket(bucketName), cancellationToken))
            {
                logger.LogInformation("存储桶已经存在！");
            }
            else
            {
                await minioClient.MakeBucketAsync(new MakeBucketArgs().WithBucket(bucketName), cancellationToken);
                var policy = createBucketPolicyConfigDto(bucketName);
                var json = JsonSerializer.Serialize(policy, new JsonSerializerOptions
                {
                    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });
                await minioClient.SetPolicyAsync(new SetPolicyArgs().WithBucket(bucketName).WithPolicy(json), cancellationToken);
            }

            // Java builds the bucket first, then rejects a missing MIME type in PutObjectArgs.
            var name = file.FileName;
            var objectName = DateTime.Now.ToString("yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture) + "/" + (name ?? "null");
            await store.PutAsync(minioClient, objectName, file, cancellationToken);
            logger.LogInformation("文件上传成功!");
            return CommonResult<MinioUploadDto>.success(new MinioUploadDto
            {
                name = name,
                url = endpoint + "/" + bucketName + "/" + objectName
            });
        }
        catch (Exception error)
        {
            logger.LogInformation("上传发生错误: {Reason}！", error.Message);
            return CommonResult<MinioUploadDto>.failed();
        }
    }

    private BucketPolicyConfigDto createBucketPolicyConfigDto(string bucketName)
    {
        var statement = BucketPolicyConfigDto.Statement.builder()
            .Effect("Allow").Principal("*").Action("s3:GetObject")
            .Resource($"arn:aws:s3:::{bucketName ?? "null"}/*.**").build();
        return BucketPolicyConfigDto.builder().Version("2012-10-17").Statement([statement]).build();
    }

    [HttpPost("delete")]
    [OperationSummary("文件删除")]
    public async Task<CommonResult<object>> delete([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] string objectName)
    {
        var cancellationToken = HttpContext.RequestAborted;
        try
        {
            if (string.IsNullOrEmpty(objectName)) return CommonResult<object>.failed();
            var store = new JavaMinioClient(endpoint, bucketName, accessKey, secretKey);
            await store.DeleteAsync(objectName, cancellationToken);
            return CommonResult<object>.success(null);
        }
        catch
        {
            return CommonResult<object>.failed();
        }
    }
}
