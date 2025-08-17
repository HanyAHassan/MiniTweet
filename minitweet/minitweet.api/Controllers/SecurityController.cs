using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using minitweet.application.contracts;
using minitweet.application.DTOs;
using minitweet.domain.entities;

namespace minitweet.api.Controllers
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

        [HttpPost("signup")]
        public async Task<ActionResult> SignUp([FromBody] RegisterUserDTO registerUserDTO) {
            var result = await userRepo.RegisterUserAsync(registerUserDTO);
            if(result.Flag)
                return Ok(result);
            else
                return BadRequest(result);
        }

        
    }
}
