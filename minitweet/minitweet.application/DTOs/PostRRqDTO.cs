using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace minitweet.application.DTOs
{
    public class PostRRqDTO
    {
        [Required]
        [MaxLength(140)]
        public string Text { get; set; }
        public IFormFile? Image { get; set; }
    }
}
