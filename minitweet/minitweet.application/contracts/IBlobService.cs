using Microsoft.AspNetCore.Http;
using minitweet.application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace minitweet.application.contracts
{
    public interface IBlobService
    {
        public Task<UploadedImageDetails> UploadTempImageAsync(IFormFile file);
    }
}
