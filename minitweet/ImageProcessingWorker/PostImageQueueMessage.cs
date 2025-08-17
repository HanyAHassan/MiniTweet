using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageProcessingWorker
{
    public class PostImageQueueMessage
    {
        public string TempImageURL { get; set; }
        public string PostId { get; set; }
    }
}
