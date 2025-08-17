

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using minitweet.domain.entities;

namespace minitweet.infrastructure.data
{
    public class AppDbContext : IdentityDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
                        
        }

        public DbSet<ApplicationUser> applicationUser { get; set; }
        public DbSet<Post> Posts { get; set; }
    }
}
