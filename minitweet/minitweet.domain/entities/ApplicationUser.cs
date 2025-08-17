using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;


namespace minitweet.domain.entities
{
    public class ApplicationUser: IdentityUser
    {
        [PersonalData]
        [Column(TypeName ="nvarchar(150)")]
        public string FullName { get; set; }

        [PersonalData]
        [Column(TypeName = "nvarchar(150)")]
        public string Gender { get; set; }

        [PersonalData]
        public DateOnly DOB { get; set; }

    }
}
