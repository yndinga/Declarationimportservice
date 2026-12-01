namespace DeclarationImportationService.Application.Interfaces;

/// <summary>Service de stockage d'objets compatible MinIO/S3.</summary>
public interface IObjectStorageService
{
    Task UploadAsync(string bucketName, string objectName, Stream data, string? contentType = null, CancellationToken cancellationToken = default);
    Task<Stream> GetObjectAsync(string bucketName, string objectName, CancellationToken cancellationToken = default);
    Task DeleteAsync(string bucketName, string objectName, CancellationToken cancellationToken = default);
    Task<string> GetPresignedUrlAsync(string bucketName, string objectName, int expiresInSeconds = 3600, bool forUpload = false, CancellationToken cancellationToken = default);
    Task EnsureBucketExistsAsync(string bucketName, CancellationToken cancellationToken = default);
}
