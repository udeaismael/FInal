using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Minio;
using Minio.DataModel.Args;

namespace RentalAPI.Infrastructure.Services;

public interface IStorageService
{
    Task<string> UploadAsync(Stream stream, string fileName, string contentType);
}

public class MinioStorageService(IConfiguration config, ILogger<MinioStorageService> logger) : IStorageService
{
    private readonly string _bucket = config["Minio:Bucket"] ?? "rentakey";
    private readonly string _endpoint = config["Minio:Endpoint"] ?? "localhost:9000";
    private readonly string _publicUrl = config["Minio:PublicUrl"] ?? "http://localhost:9000";

    private IMinioClient CreateClient()
    {
        return new MinioClient()
            .WithEndpoint(config["Minio:Endpoint"] ?? "localhost:9000")
            .WithCredentials(
                config["Minio:AccessKey"] ?? "minioadmin",
                config["Minio:SecretKey"] ?? "minioadmin")
            .WithSSL(false)
            .Build();
    }

    public async Task<string> UploadAsync(Stream stream, string fileName, string contentType)
    {
        using var client = CreateClient();
        // Ensure bucket exists
        var bucketExists = await client.BucketExistsAsync(new BucketExistsArgs().WithBucket(_bucket));
        if (!bucketExists)
        {
            await client.MakeBucketAsync(new MakeBucketArgs().WithBucket(_bucket));
            // Set public read policy
            var policy = $@"{{
                ""Version"": ""2012-10-17"",
                ""Statement"": [{{
                    ""Effect"": ""Allow"",
                    ""Principal"": {{""AWS"": [""*""]}},
                    ""Action"": [""s3:GetObject""],
                    ""Resource"": [""arn:aws:s3:::{_bucket}/*""]
                }}]
            }}";
            await client.SetPolicyAsync(new SetPolicyArgs().WithBucket(_bucket).WithPolicy(policy));
        }

        var objectName = $"properties/{Guid.NewGuid()}_{fileName}";
        await client.PutObjectAsync(new PutObjectArgs()
            .WithBucket(_bucket)
            .WithObject(objectName)
            .WithStreamData(stream)
            .WithObjectSize(stream.Length)
            .WithContentType(contentType));

        var url = $"{_publicUrl}/{_bucket}/{objectName}";
        logger.LogInformation("File uploaded to MinIO: {Url}", url);
        return url;
    }
}
