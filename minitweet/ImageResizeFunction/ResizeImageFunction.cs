using Azure.Storage.Blobs;
using Azure.Storage.Queues.Models;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Host;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using System;
using System.IO;
using System.Threading.Tasks;

namespace ImageResizeFunction
{
    public class ResizeImageFunction
    {
        private readonly ILogger<ResizeImageFunction> logger;

        public ResizeImageFunction(ILogger<ResizeImageFunction> logger)
        {
            this.logger = logger;
        }
        [FunctionName("ResizeImageFunction")]
        public async Task Run([QueueTrigger("image-processing-queue", Connection = "StorageConnection")]string queueMessage)
        {
            var message = JsonConvert.DeserializeObject<ImageProcessMessage>(queueMessage);

            var blobServiceClient = new BlobServiceClient(Environment.GetEnvironmentVariable("AzureWebJobsStorage"));
            var container = blobServiceClient.GetBlobContainerClient(message.ContainerName);

            var blobClient = container.GetBlobClient(message.BlobName);

            var downloadStream = new MemoryStream();
            await blobClient.DownloadToAsync(downloadStream);
            downloadStream.Position = 0;

            // Use ImageSharp or SkiaSharp to resize/convert
            using var image = await Image.LoadAsync(downloadStream);
            image.Mutate(x => x.Resize(new ResizeOptions
            {
                Size = new Size(500, 500), // your common size
                Mode = ResizeMode.Max
            }));

            var outputStream = new MemoryStream();
            await image.SaveAsWebpAsync(outputStream);
            outputStream.Position = 0;

            var outputBlob = container.GetBlobClient(message.OutputBlobName ?? $"converted/{Guid.NewGuid()}.webp");
            await outputBlob.UploadAsync(outputStream, overwrite: true);

            logger.LogInformation($"Processed and saved: {outputBlob.Uri}");


        }
    }
}
