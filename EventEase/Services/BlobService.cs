using Azure.Storage.Blobs;
using EventEase.Services;




namespace EventEase.Services
{
   
    public class BlobService
    {
        private readonly BlobContainerClient _containerClient;

        public BlobService(IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("AzureBlobStorage");

            BlobServiceClient blobServiceClient =
                new BlobServiceClient(connectionString);

            _containerClient =
                blobServiceClient.GetBlobContainerClient("venue-images");

            //_containerClient.CreateIfNotExists();
            try
            {
                _containerClient.CreateIfNotExists();
            }
            catch
            {
            }
        }

        public async Task<string> UploadFileAsync(IFormFile file)
        {
            string fileName =
                Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

            BlobClient blobClient =
                _containerClient.GetBlobClient(fileName);

            using (var stream = file.OpenReadStream())
            {
                await blobClient.UploadAsync(stream, true);
            }

            return blobClient.Uri.ToString();
        }
    }
}