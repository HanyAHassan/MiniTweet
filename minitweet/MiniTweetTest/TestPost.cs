using Microsoft.AspNetCore.Mvc;
using minitweet.application.contracts;
using minitweet.application.DTOs;
using MiniTweet.WebAPI.Controllers;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniTweetTest
{
    public class TestPost
    {
        private readonly Mock<IPost> _mockPostService;
        private readonly PostController _controller;

        public TestPost()
        {
            _mockPostService = new Mock<IPost>();
            _controller = new PostController(_mockPostService.Object);
        }

        [Fact]
        public async Task GetAllPosts() {
            var posts = new List<PostRRqDTO> { 
                new PostRRqDTO{ Text = "Helloo" }
            };
            _mockPostService.Setup(x => x.GetPosts());




        }
    }
}
