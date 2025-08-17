using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace minitweet.domain.entities
{
    public class Post
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public string ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }

        public string postedBy { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public string Status { get; set; }
    }
}
