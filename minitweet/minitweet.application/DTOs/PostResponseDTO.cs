using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace minitweet.application.DTOs
{
    public  class PostResponseDTO
    {
        public bool result { get; set; }
        public int PostId { get; set; }

        public string? Message { get; set; } = null;
    }
}
