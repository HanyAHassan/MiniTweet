using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace minitweet.application.DTOs
{
    public class PostsListResponseDTO
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public string ImageUrl { get; set; }
        public DateTime PostedDate { get; set; }
        public string PostedBy { get; set; }
    }
}
