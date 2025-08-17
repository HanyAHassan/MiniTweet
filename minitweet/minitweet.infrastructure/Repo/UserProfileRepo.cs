using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using minitweet.application.contracts;
using minitweet.application.DTOs;
using minitweet.domain.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace minitweet.infrastructure.Repo
{
    public class UserProfileRepo : IUserProfile
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly ClaimsPrincipal user;

        public UserProfileRepo(UserManager<ApplicationUser> userManager , IHttpContextAccessor httpContextAccessor)
        {
            this.userManager = userManager;
            this.httpContextAccessor = httpContextAccessor;
            this.user = user;
        }
        public async Task<UserProfileResponseDTO> GetUserProfile()
        {
            
            string userId = httpContextAccessor.HttpContext?.User.Claims?.First(x => x.Type == "UserId").Value;
            var userDeatils = await userManager.FindByIdAsync(userId);
            return new UserProfileResponseDTO
            {
                Email = userDeatils?.Email,
                FullName = userDeatils?.FullName
            };
        }
    }
}
