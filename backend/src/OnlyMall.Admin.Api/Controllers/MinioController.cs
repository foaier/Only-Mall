using Microsoft.AspNetCore.Mvc;
using Minio;
using Minio.DataModel.Args;
using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Shared.Api;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("minio")]
public sealed class MinioController(IConfiguration configuration) : ControllerBase
{
    private string endpoint => configuration["minio:endpoint"] ?? "http://localhost:9000";
    private string bucketName => configuration["minio:bucketName"] ?? "mall";
    private string accessKey => configuration["minio:accessKey"] ?? "minioadmin";
    private string secretKey => configuration["minio:secretKey"] ?? "minioadmin";

    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    public async Task<CommonResult<MinioUploadDto>> upload(IFormFile file, CancellationToken cancellationToken)
    {
        try
        {
            var minioClient = createClient();
            var exists = await minioClient.BucketExistsAsync(new BucketExistsArgs().WithBucket(bucketName), cancellationToken);
            if (!exists)
            {
                await minioClient.MakeBucketAsync(new MakeBucketArgs().WithBucket(bucketName), cancellationToken);
                var policy = createBucketPolicyConfigDto(bucketName);
                var json = JsonSerializer.Serialize(policy, new JsonSerializerOptions
                {
                    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });
                await minioClient.SetPolicyAsync(new SetPolicyArgs().WithBucket(bucketName).WithPolicy(json), cancellationToken);
            }

            var name = file.FileName;
            var objectName = DateTime.Now.ToString("yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture) + "/" + name;
            await using var stream = file.OpenReadStream();
            await minioClient.PutObjectAsync(new PutObjectArgs()
                .WithBucket(bucketName)
                .WithObject(objectName)
                .WithStreamData(stream)
                .WithObjectSize(file.Length)
                .WithContentType(file.ContentType), cancellationToken);
            return CommonResult<MinioUploadDto>.success(new MinioUploadDto
            {
                name = name,
                url = endpoint.TrimEnd('/') + "/" + bucketName + "/" + objectName
            });
        }
        catch
        {
            return CommonResult<MinioUploadDto>.failed();
        }
    }

    private BucketPolicyConfigDto createBucketPolicyConfigDto(string bucketName)
        => new()
        {
            Version = "2012-10-17",
            Statement =
            [
                new BucketPolicyConfigDto.BucketPolicyStatement
                {
                    Effect = "Allow",
                    Principal = "*",
                    Action = "s3:GetObject",
                    Resource = $"arn:aws:s3:::{bucketName}/*.**"
                }
            ]
        };

    [HttpPost("delete")]
    public async Task<CommonResult<object>> delete([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] string objectName, CancellationToken cancellationToken)
    {
        try
        {
            var minioClient = createClient();
            await minioClient.RemoveObjectAsync(new RemoveObjectArgs().WithBucket(bucketName).WithObject(objectName), cancellationToken);
            return CommonResult<object>.success(null);
        }
        catch
        {
            return CommonResult<object>.failed();
        }
    }

    private IMinioClient createClient()
    {
        var uri = new Uri(endpoint);
        return new MinioClient().WithEndpoint(uri).WithCredentials(accessKey, secretKey).Build();
    }
}

