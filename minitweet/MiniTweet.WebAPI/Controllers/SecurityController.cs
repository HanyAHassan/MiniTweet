using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using minitweet.application.contracts;
using minitweet.application.DTOs;
using minitweet.domain.entities;
using System.Security.Claims;

namespace MiniTweet.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SecurityController : ControllerBase
    {
        private readonly Iuser userRepo;

        public SecurityController(Iuser userRepo)
        {
            this.userRepo = userRepo;
        }

        [AllowAnonymous]
        [HttpPost("signup")]
        public async Task<ActionResult> SignUp([FromBody] RegisterUserDTO registerUserDTO) {
            var result = await userRepo.RegisterUserAsync(registerUserDTO);
            if(result.Flag)
                return Ok(result);
            else
                return BadRequest(result);
        }

        [AllowAnonymous]
        [HttpPost("signin")]
        public async Task<ActionResult> SignIn([FromBody] LoginDTO loginDTO)
        {
            var result = await userRepo.LoginUserAsync(loginDTO);
            if (result.Flag)
                return Ok(result);
            else
                return BadRequest(result);
        }

        [AllowAnonymous]
        [HttpGet("external-login")]
        public IActionResult ExternalLogin(SignInManager<ApplicationUser> signInManager, string provider, string? returnUrl = null)
        {
            var redirectUrl = Url.Action("ExternalLoginCallback", "Security", new { returnUrl }); // Include returnUrl here
            var properties = signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
            return Challenge(properties, provider);
        }

        [AllowAnonymous]
        [HttpGet("external-login-callback")]
        public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null, string? remoteError = null)
        {
            if (remoteError != null)
                return BadRequest($"Error from external provider: {remoteError}");

            var result = await userRepo.ExternalLoginUserAsync(returnUrl);

            if (result.Flag)
                return Redirect($"http://localhost:4200/oauth-callback?token={result.Token}");
            else
                return BadRequest(result);

        }
    }
}
