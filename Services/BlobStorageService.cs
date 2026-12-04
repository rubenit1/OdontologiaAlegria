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
    // Marketing desactivado (26/11/2026); ver MarketingController.cs.
#if MARKETING
    Task<string> SubirBannerMarketingAsync(IFormFile archivo);
#endif
}

public sealed class BlobStorageService : IBlobStorageService
{
    private readonly BlobServiceClient _blobServiceClient;
    private readonly string _containerName;

    public BlobStorageService(IConfiguration configuration)
    {
        var connectionString = configuration["AzureStorage:ConnectionString"];
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Azure Storage connection string no configurada.");

        _containerName = configuration["AzureStorage:ContainerName"] ?? "radiografiaalegria";

        _blobServiceClient = new BlobServiceClient(connectionString);
    }

    public async Task<string> SubirRadiografiaAsync(IFormFile archivo, int exploracionId, string categoria)
    {
        if (archivo is null || archivo.Length == 0)
            throw new ArgumentException("El archivo está vacío.");

        const long maxSizeBytes = 10 * 1024 * 1024;
        if (archivo.Length > maxSizeBytes)
            throw new ArgumentException("El archivo excede el tamaño máximo de 10 MB.");

        // Validar por magic bytes (igual que banners — ignora extensión y Content-Type del cliente)
        var header = new byte[12];
        using (var peek = archivo.OpenReadStream())
            await peek.ReadAsync(header);

        string? detectedMime = null;
        string? detectedExt  = null;

        foreach (var (magic, offset, mime, ext) in _allowedTypes)
        {
            if (header.Skip(offset).Take(magic.Length).SequenceEqual(magic))
            {
                if (mime == "image/webp")
                {
                    var webpMark = new byte[] { 0x57, 0x45, 0x42, 0x50 };
                    if (!header.Skip(8).Take(4).SequenceEqual(webpMark)) continue;
                }
                detectedMime = mime;
                detectedExt  = ext;
                break;
            }
        }

        if (detectedMime is null)
            throw new ArgumentException("Tipo de archivo no permitido. Solo se aceptan JPEG, PNG, GIF o WebP.");

        var timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd-HHmmss");
        var guid = Guid.NewGuid().ToString("N")[..8];
        var blobName = $"exploracion-{exploracionId}/{categoria.ToLower()}-{timestamp}-{guid}{detectedExt}";

        var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
        await containerClient.CreateIfNotExistsAsync(PublicAccessType.None);

        var blobClient = containerClient.GetBlobClient(blobName);
        using var stream = archivo.OpenReadStream();
        await blobClient.UploadAsync(stream, new BlobHttpHeaders { ContentType = detectedMime });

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

    // Magic bytes de tipos de imagen permitidos (sin SVG — riesgo XSS)
    private static readonly (byte[] Magic, int Offset, string Mime, string Ext)[] _allowedTypes =
    [
        (new byte[] { 0xFF, 0xD8, 0xFF },                               0, "image/jpeg", ".jpg"),
        (new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }, 0, "image/png",  ".png"),
        (new byte[] { 0x47, 0x49, 0x46, 0x38 },                         0, "image/gif",  ".gif"),
        (new byte[] { 0x52, 0x49, 0x46, 0x46 },                         0, "image/webp", ".webp"), // RIFF header; WEBP at offset 8 validated below
    ];

    // Marketing desactivado por decisión de Rubén (26/11/2026): el módulo no se usará más.
    // Se conserva el código sin compilar. Para reactivarlo, definir el símbolo MARKETING en el .csproj.
#if MARKETING
    public async Task<string> SubirBannerMarketingAsync(IFormFile archivo)
    {
        const string bannerContainer = "marketing-banners";
        const long maxSize = 5 * 1024 * 1024; // 5 MB

        if (archivo is null || archivo.Length == 0)
            throw new ArgumentException("El archivo está vacío.");

        if (archivo.Length > maxSize)
            throw new ArgumentException("El banner no puede superar 5 MB.");

        // Leer encabezado para validar magic bytes
        var header = new byte[12];
        using (var peek = archivo.OpenReadStream())
            await peek.ReadAsync(header);

        string? detectedMime = null;
        string? detectedExt  = null;

        foreach (var (magic, offset, mime, ext) in _allowedTypes)
        {
            if (header.Skip(offset).Take(magic.Length).SequenceEqual(magic))
            {
                // Para WebP verificar que bytes 8-11 sean "WEBP"
                if (mime == "image/webp")
                {
                    var webpMark = new byte[] { 0x57, 0x45, 0x42, 0x50 };
                    if (!header.Skip(8).Take(4).SequenceEqual(webpMark)) continue;
                }
                detectedMime = mime;
                detectedExt  = ext;
                break;
            }
        }

        if (detectedMime is null)
            throw new ArgumentException("Tipo de archivo no permitido. Solo se aceptan JPEG, PNG, GIF o WebP.");

        // Nombre completamente aleatorio — se descarta el nombre original
        var blobName = $"banners/{Guid.NewGuid():N}{detectedExt}";

        // Contenedor privado — public access está deshabilitado a nivel de storage account
        var containerClient = _blobServiceClient.GetBlobContainerClient(bannerContainer);
        await containerClient.CreateIfNotExistsAsync(PublicAccessType.None);

        var blobClient = containerClient.GetBlobClient(blobName);
        using var stream = archivo.OpenReadStream();
        await blobClient.UploadAsync(stream, new BlobHttpHeaders { ContentType = detectedMime });

        // SAS de solo lectura válido 2 años — suficiente para cualquier campaña de email
        var sas = new BlobSasBuilder
        {
            BlobContainerName = bannerContainer,
            BlobName          = blobName,
            Resource          = "b",
            StartsOn          = DateTimeOffset.UtcNow.AddMinutes(-5),
            ExpiresOn         = DateTimeOffset.UtcNow.AddYears(2)
        };
        sas.SetPermissions(BlobSasPermissions.Read);

        return blobClient.GenerateSasUri(sas).ToString();
    }
#endif
}

// Stub para entorno local sin Azure Storage configurado.
// Los endpoints de lectura funcionan; upload/download lanzan NotSupportedException.
public sealed class NullBlobStorageService : IBlobStorageService
{
    public Task<string> SubirRadiografiaAsync(IFormFile archivo, int exploracionId, string categoria)
        => throw new NotSupportedException("Azure Blob Storage no está configurado en este entorno.");

    public Task<string> ObtenerUrlTemporalAsync(string blobName)
        => Task.FromResult(string.Empty);

    public Task<(Stream Content, string ContentType)> DescargarRadiografiaAsync(string blobName)
        => throw new NotSupportedException("Azure Blob Storage no está configurado en este entorno.");

    public Task EliminarRadiografiaAsync(string blobName)
        => Task.CompletedTask;

    // Marketing desactivado (26/11/2026); ver MarketingController.cs.
#if MARKETING
    public Task<string> SubirBannerMarketingAsync(IFormFile archivo)
        => throw new NotSupportedException("Azure Blob Storage no está configurado en este entorno.");
#endif
}