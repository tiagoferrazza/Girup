using Girup.Application.Common.Interfaces;
using Minio;
using Minio.DataModel.Args;

namespace Girup.Infrastructure.Storage;

/// <summary>Armazenamento de arquivos sobre o MinIO (compatível com S3).</summary>
public class MinioFileStorage : IFileStorage
{
    private readonly IMinioClient _client;

    public MinioFileStorage(IMinioClient client) => _client = client;

    public async Task<string> SaveAsync(string bucket, string objectName, Stream content, string contentType, CancellationToken ct = default)
    {
        var exists = await _client.BucketExistsAsync(new BucketExistsArgs().WithBucket(bucket), ct);
        if (!exists)
            await _client.MakeBucketAsync(new MakeBucketArgs().WithBucket(bucket), ct);

        await _client.PutObjectAsync(new PutObjectArgs()
            .WithBucket(bucket)
            .WithObject(objectName)
            .WithStreamData(content)
            .WithObjectSize(content.Length)
            .WithContentType(contentType), ct);

        return $"{bucket}/{objectName}";
    }

    public async Task<Stream> GetAsync(string bucket, string objectName, CancellationToken ct = default)
    {
        var ms = new MemoryStream();
        await _client.GetObjectAsync(new GetObjectArgs()
            .WithBucket(bucket)
            .WithObject(objectName)
            .WithCallbackStream(s => s.CopyTo(ms)), ct);
        ms.Position = 0;
        return ms;
    }
}
