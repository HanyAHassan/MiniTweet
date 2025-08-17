using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace minitweet.application.DTOs
{
    public class RegisterUserDTO
    {
        
        [Required, EmailAddress]
        public string Email { get; set; } = String.Empty;
        [Required]
        public string Password { get; set; } = String.Empty;
        [Required]
        public string FullName { get; set; } = String.Empty;

        public string Role { get; set; }
        public string Gender { get; set; }
        public int Age { get; set; }

    }
}
