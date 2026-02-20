using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;

namespace Services;

public interface IBlobStorageService
{
    Task<string> SubirRadiografiaAsync(IFormFile archivo, int exploracionId, string categoria);
    Task<string> ObtenerUrlTemporalAsync(string blobName);
    Task<(Stream Content, string ContentType)> DescargarRadiografiaAsync(string blobName);
    Task EliminarRadiografiaAsync(string blobName);
}

public sealed class BlobStorageService : IBlobStorageService
{
    private readonly BlobServiceClient _blobServiceClient;
    private readonly string _containerName;

    public BlobStorageService(IConfiguration configuration)
    {
        var connectionString = configuration["AzureStorage:ConnectionString"]
            ?? throw new InvalidOperationException("Azure Storage connection string no configurada.");

        _containerName = configuration["AzureStorage:ContainerName"] ?? "radiografiaalegria";

        _blobServiceClient = new BlobServiceClient(connectionString);
    }

    public async Task<string> SubirRadiografiaAsync(IFormFile archivo, int exploracionId, string categoria)
    {
        // Validar archivo
        if (archivo is null || archivo.Length == 0)
            throw new ArgumentException("El archivo está vacío.");

        // Validar extensión
        var extensionesPermitidas = new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };
        var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();

        if (!extensionesPermitidas.Contains(extension))
            throw new ArgumentException($"Extensión no permitida. Use: {string.Join(", ", extensionesPermitidas)}");

        // Validar tamaño (máximo 10 MB)
        const long maxSizeBytes = 10 * 1024 * 1024;
        if (archivo.Length > maxSizeBytes)
            throw new ArgumentException("El archivo excede el tamaño máximo de 10 MB.");

        // Generar nombre único: exploracion-123/maxilar-2025-02-04-abc123.jpg
        var timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd-HHmmss");
        var guid = Guid.NewGuid().ToString("N")[..8];
        var blobName = $"exploracion-{exploracionId}/{categoria.ToLower()}-{timestamp}-{guid}{extension}";

        // Obtener container
        var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
        await containerClient.CreateIfNotExistsAsync(PublicAccessType.None);

        // Subir archivo
        var blobClient = containerClient.GetBlobClient(blobName);

        using (var stream = archivo.OpenReadStream())
        {
            await blobClient.UploadAsync(stream, new BlobHttpHeaders
            {
                ContentType = archivo.ContentType
            });
        }

        return blobName;
    }

    public async Task<string> ObtenerUrlTemporalAsync(string blobName)
    {
        if (string.IsNullOrWhiteSpace(blobName))
            return string.Empty;

        var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
        var blobClient = containerClient.GetBlobClient(blobName);

        // Verificar si existe
        if (!await blobClient.ExistsAsync())
            throw new FileNotFoundException($"Blob no encontrado: {blobName}");

        // Generar SAS token válido por 1 hora
        var sasBuilder = new BlobSasBuilder
        {
            BlobContainerName = _containerName,
            BlobName = blobName,
            Resource = "b",
            StartsOn = DateTimeOffset.UtcNow.AddMinutes(-5),
            ExpiresOn = DateTimeOffset.UtcNow.AddHours(1)
        };

        sasBuilder.SetPermissions(BlobSasPermissions.Read);

        var sasToken = blobClient.GenerateSasUri(sasBuilder);
        return sasToken.ToString();
    }

    public async Task<(Stream Content, string ContentType)> DescargarRadiografiaAsync(string blobName)
    {
        var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
        var blobClient = containerClient.GetBlobClient(blobName);

        var response = await blobClient.DownloadStreamingAsync();
        return (response.Value.Content, response.Value.Details.ContentType);
    }

    public async Task EliminarRadiografiaAsync(string blobName)
    {
        if (string.IsNullOrWhiteSpace(blobName))
            return;

        var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
        var blobClient = containerClient.GetBlobClient(blobName);

        await blobClient.DeleteIfExistsAsync();
    }
}