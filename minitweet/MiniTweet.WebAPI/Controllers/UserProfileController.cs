using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using minitweet.application.contracts;
using minitweet.domain.entities;
using System.Security.Claims;

namespace MiniTweet.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserProfileController : ControllerBase
    {
        private readonly IUserProfile userProfile;

        public UserProfileController(IUserProfile userProfile)
        {
            this.userProfile = userProfile;
        }
        [Authorize]
        [HttpGet]
        public async Task<ActionResult> getUserProfile() {
            var result = await userProfile.GetUserProfile();
            return Ok(result);
        }


        [HttpGet("maturnity")]
        [Authorize(policy:"FemalesOnly")]
        public async Task<ActionResult> TakemaurnetyLeave() {
            return Ok("Maturnity leave added ");
        }


    }
}
