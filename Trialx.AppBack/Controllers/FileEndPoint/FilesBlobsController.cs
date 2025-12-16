using Asp.Versioning;
using Azure.Storage.Blobs;
using Azure.Storage.Sas;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Trialx.AppInfra.FileHelper;
using Trialx.DomainLogic.ResponcesSec;

namespace Trialx.AppBack.Controllers.FileEndPoint
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/files")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ApiController]
    public class FilesBlobsController : ControllerBase
    {
        private readonly AzureSetting _azureOption;
        private readonly IFileStorage _fileStorage;

        public FilesBlobsController(IOptions<AzureSetting> azureOption,
            IFileStorage fileStorage)
        {
            _azureOption = azureOption.Value;
            _fileStorage = fileStorage;
        }

        [HttpGet("download/{container}/{file}/{nameOriginal}")]
        public async Task<IActionResult> Download(string container, string file, string nameOriginal)
        {
            var blobContainer = new BlobContainerClient(_azureOption.AzureStorage, container);
            var blob = blobContainer.GetBlobClient(file);

            if (!await blob.ExistsAsync())
                return NotFound();

            var download = await blob.DownloadContentAsync();
            var content = download.Value.Content.ToArray();
            var mime = GetMimeTypeExtended(file);

            return File(content, mime, nameOriginal);
        }

        [HttpGet("url-preview/{container}/{file}/{nameOriginal}")]
        public async Task<IActionResult> GetPreviewUrlSas(string container, string file, string nameOriginal)
        {
            var mime = GetMimeTypeExtended(file);

            var sasUrl = await _fileStorage.GetBlobSasUrlAsync(file, container, TimeSpan.FromMinutes(2), false);
            if (sasUrl == null)
                return NotFound();

            return Ok(new
            {
                Url = sasUrl,
                Nombre = nameOriginal,
                Mime = mime
            });
        }

        [HttpGet("url-descarga/{container}/{file}/{nameOriginal}")]
        public async Task<IActionResult> GetDownloadUrl(string container, string file, string nameOriginal)
        {
            var mime = GetMimeTypeExtended(file);

            var sasUrl = await _fileStorage.GetBlobSasUrlAsync(file, container, TimeSpan.FromMinutes(2), true, nameOriginal);
            if (sasUrl == null)
                return NotFound();

            return Ok(new
            {
                Url = sasUrl,
                Nombre = nameOriginal,
                Mime = mime
            });
        }

        private string GenerateSasUrl(BlobClient blobClient, TimeSpan duration)
        {
            var sasBuilder = new BlobSasBuilder
            {
                BlobContainerName = blobClient.BlobContainerName,
                BlobName = blobClient.Name,
                Resource = "b",
                ExpiresOn = DateTimeOffset.UtcNow.Add(duration)
            };

            sasBuilder.SetPermissions(BlobSasPermissions.Read);

            var uri = blobClient.GenerateSasUri(sasBuilder);
            return uri.ToString();
        }

        private static string GetMimeTypeExtended(string file)
        {
            var ext = Path.GetExtension(file)?.ToLowerInvariant();

            return ext switch
            {
                ".pdf" => "application/pdf",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".doc" => "application/msword",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".xls" => "application/vnd.ms-excel",
                ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
                ".ppt" => "application/vnd.ms-powerpoint",
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".gif" => "image/gif",
                ".txt" => "text/plain",
                ".csv" => "text/csv",
                ".mp3" => "audio/mpeg",
                ".mp4" => "video/mp4",
                ".zip" => "application/zip",
                _ => "application/octet-stream"
            };
        }
    }
}