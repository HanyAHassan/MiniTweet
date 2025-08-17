using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MiniTweet.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class _ِAdminController : ControllerBase
    {
        [Authorize(Roles ="Admin")] // for multiple roles just add them comma separated e.g admin,user
        [HttpGet]
        public async Task<ActionResult> GetAdminDashboardDetails() {
            return Ok("admin dashboard");
        }
    }
}
