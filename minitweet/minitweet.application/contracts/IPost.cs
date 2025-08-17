using minitweet.application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace minitweet.application.contracts
{
    public interface IPost
    {
        Task<PostResponseDTO> AddPost(PostRRqDTO postRRqDTO, string? userId);
        Task<List<PostsListResponseDTO>> GetPosts();

        bool UpdatePost(UpdatePostDTO updatePostDTO);
    }
}
