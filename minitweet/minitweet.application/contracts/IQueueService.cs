using minitweet.application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace minitweet.application.contracts
{
    public interface IQueueService
    {
        Task EnqueueImageProcessingJobAsync(ImageProcessingJob job);
    }
}
