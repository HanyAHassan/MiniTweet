using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using minitweet.application.contracts;
using minitweet.application.DTOs;
using System.Security.Claims;

namespace MiniTweet.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostController : ControllerBase
    {
        private readonly IPost post;

        public PostController( IPost post)
        {
            this.post = post;
        }
        [HttpPost]
        public async Task<IActionResult> CreatePost([FromForm] PostRRqDTO request)
        {
            // 1. Validate text length and image size (can also be handled via model binding attributes)
            if (request.Image != null && request.Image.Length > 2 * 1024 * 1024)
                return BadRequest("Image exceeds 2MB limit.");
            var userId = User.FindFirstValue("UserId");
            var result = await post.AddPost(request, userId.ToString());
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPosts() {
            var result = await post.GetPosts();
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPut]
        public async Task<IActionResult> UpdatePost(UpdatePostDTO updatePostDTO) {
            var result = post.UpdatePost(updatePostDTO);
            return Ok();
        }

    }
}
