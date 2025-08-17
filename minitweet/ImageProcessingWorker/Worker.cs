using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace ImageProcessingWorker
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IConfiguration configuration;
        private readonly QueueClient _queueClient;

        public Worker(ILogger<Worker> logger, IConfiguration configuration)
        {
            _logger = logger;
            this.configuration = configuration;
            _queueClient = new QueueClient(configuration["AzureQueue:ConnectionString"], configuration["AzureQueue:QueueName"]);
            _queueClient.CreateIfNotExists();

        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    var QueueMessage = await _queueClient.ReceiveMessageAsync();
                    if (QueueMessage?.Value != null)
                    {
                        var base64Body = QueueMessage.Value.Body.ToString();

                        // ✅ Decode the base64 to JSON string
                        var jsonBody = Encoding.UTF8.GetString(Convert.FromBase64String(base64Body));

                        // ✅ Deserialize
                        var message = JsonSerializer.Deserialize<PostImageQueueMessage>(jsonBody);


                        // Handle conversion
                        await ProcessImage(message);
                        await _queueClient.DeleteMessageAsync(QueueMessage.Value.MessageId, QueueMessage.Value.PopReceipt);
                    }
                    await Task.Delay(1000, stoppingToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }
            
        }

        private async Task ProcessImage(PostImageQueueMessage msg) {

            try
            {
                var storageConnectionString = configuration["AzureStorage:ConnectionString"];
                var blobServiceClient = new BlobServiceClient(storageConnectionString);
                var containerClient = blobServiceClient.GetBlobContainerClient("temp-images");
                var blobClient = containerClient.GetBlobClient(msg.TempImageURL);

                using var downloadStream = new MemoryStream();
                await blobClient.DownloadToAsync(downloadStream);
                downloadStream.Position = 0; // Reset position before reading

                using var image = Image.Load(downloadStream);

                image.Mutate(x => x.Resize(new ResizeOptions
                {
                    Mode = ResizeMode.Max,
                    Size = new Size(800, 800) // or another standard size
                }));


                using var webpStream = new MemoryStream();
                await image.SaveAsWebpAsync(webpStream);
                webpStream.Position = 0;

                // Save to blob
                var DestinationblobClient = new BlobContainerClient(configuration["AzureStorage:ConnectionString"], "final-images");
                var blob = DestinationblobClient.GetBlobClient($"{msg.PostId}.webp");
                await blob.UploadAsync(webpStream, overwrite: true);

                var finalImageUrl = blob.Uri.ToString();

                //// Call API to update post
                var httpClient = new HttpClient();
                await httpClient.PutAsJsonAsync("http://localhost:5250/api/post", new
                {
                    postId = msg.PostId,
                    imageUrl = finalImageUrl
                });

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
           }

        }
    }
}
