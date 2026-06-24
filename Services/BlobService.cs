using Azure.Storage.Blobs;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace EventEase.Services
{
    public class BlobService : IBlobService
    {
        private readonly BlobContainerClient _containerClient;
        private readonly bool _isValid;

        public BlobService(IConfiguration config)
        {
            try
            {
                var connectionString = config["AzureBlobStorage:ConnectionString"];
                var containerName = config["AzureBlobStorage:ContainerName"];

                _containerClient = new BlobContainerClient(connectionString, containerName);
                _containerClient.CreateIfNotExists();
                _isValid = true;
            }
            catch
            {
                _isValid = false;
            }
        }

        public async Task<string> UploadFileAsync(IFormFile file)
        {
            if (!_isValid)
                throw new InvalidOperationException("Azure Blob Storage not configured properly.");

            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var blobClient = _containerClient.GetBlobClient(fileName);

            using var stream = file.OpenReadStream();
            await blobClient.UploadAsync(stream, overwrite: true);

            return blobClient.Uri.ToString();
        }

        public async Task DeleteFileAsync(string blobUrl)
        {
            if (!_isValid) return;

            var blobName = Path.GetFileName(new Uri(blobUrl).AbsolutePath);
            var blobClient = _containerClient.GetBlobClient(blobName);
            await blobClient.DeleteIfExistsAsync();
        }
    }
}
