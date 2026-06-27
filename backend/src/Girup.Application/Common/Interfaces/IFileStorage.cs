namespace Girup.Application.Common.Interfaces;

/// <summary>
/// Porta de armazenamento de arquivos (XMLs de NF-e, fotos, etc.).
/// Implementada na Infraestrutura via MinIO (compatível com S3).
/// </summary>
public interface IFileStorage
{
    Task<string> SaveAsync(string bucket, string objectName, Stream content, string contentType, CancellationToken ct = default);
    Task<Stream> GetAsync(string bucket, string objectName, CancellationToken ct = default);
}
