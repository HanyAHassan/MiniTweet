using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageResizeFunction
{
    public class ImageProcessMessage
    {
        public string BlobName { get; set; }
        public string ContainerName { get; set; }
        public string OutputBlobName { get; set; }
    }
}
