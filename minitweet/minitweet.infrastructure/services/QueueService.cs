using Azure.Storage.Queues;
using Microsoft.Extensions.Configuration;
using minitweet.application.contracts;
using minitweet.application.DTOs;
using System.Text.Json;


namespace minitweet.infrastructure.services
{
    public class QueueService : IQueueService
    {
        private readonly QueueClient _queueClient;

        public QueueService(IConfiguration config)
        {
            var connectionString = config["AzureBlobStorage:ConnectionString"];
            var queueName = config["AzureBlobStorage:QueueName"];

            _queueClient = new QueueClient(connectionString, queueName);
            _queueClient.CreateIfNotExists();

        }
        public async Task EnqueueImageProcessingJobAsync(ImageProcessingJob job)
        {
            var message = JsonSerializer.Serialize(job);
            await _queueClient.SendMessageAsync(Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(message)));

        }
    }
}
