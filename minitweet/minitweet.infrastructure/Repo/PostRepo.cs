
using Microsoft.EntityFrameworkCore;
using minitweet.application.contracts;
using minitweet.application.DTOs;
using minitweet.domain.entities;
using minitweet.infrastructure.data;


namespace minitweet.infrastructure.Repo
{
    public class PostRepo : IPost
    {
        private readonly IBlobService blobService;
        private readonly IQueueService queueService;
        private readonly AppDbContext appDbContext;

        public PostRepo(IBlobService blobService, IQueueService queueService,  AppDbContext appDbContext)
        {
            this.blobService = blobService;
            this.queueService = queueService;
            this.appDbContext = appDbContext;
        }
        public async Task<PostResponseDTO> AddPost(PostRRqDTO postRRqDTO, string? userId)
        {
            // 2. Store image temporarily (optional: in a 'temp' folder)
            UploadedImageDetails uploadResult = new UploadedImageDetails();
            if (postRRqDTO.Image != null)
            {
                uploadResult = await blobService.UploadTempImageAsync(postRRqDTO.Image);
            }

            var (lat, lng) = GenerateRandomGeo();

            // 3. Save post in DB
            var post = new Post
            {
                postedBy = userId,
                Text = postRRqDTO.Text,
                CreatedAt = DateTime.UtcNow, // You can override it later in the processor
                ImageUrl = uploadResult.UploadedImageURL,
                Latitude = lat,
                Longitude = lng,
                Status = "P"
            };



            

            appDbContext.Posts.Add(post);
            await appDbContext.SaveChangesAsync();

            // 4. Enqueue job for processing image, geo, WebP, etc.
            if (uploadResult != null)
            {
                
                await queueService.EnqueueImageProcessingJobAsync(new ImageProcessingJob
                {
                    PostId = post.Id.ToString(),
                    TempImageURL = uploadResult.UploadedImageId,
                });
            }

            return new PostResponseDTO { result = true, PostId = post.Id };

        }

        private static (double lat, double lng) GenerateRandomGeo()
        {
            var rand = new Random();
            double lat = rand.NextDouble() * 180 - 90;  // -90 to +90
            double lng = rand.NextDouble() * 360 - 180; // -180 to +180
            return (lat, lng);
        }

        public Task<List<PostsListResponseDTO>> GetPosts()
        {
            var posts = from post in appDbContext.Posts
            join user in appDbContext.applicationUser
            on post.postedBy equals user.Id
            select new PostsListResponseDTO {
                Id = post.Id,
                PostedBy = user.FullName,
                Text = post.Text,
                ImageUrl = post.ImageUrl,
                PostedDate = post.CreatedAt
            };

            return posts.OrderByDescending(p=>p.PostedDate).ToListAsync();

        }

        public bool UpdatePost(UpdatePostDTO updatePostDTO)
        {
            var post = appDbContext.Posts.FirstOrDefault(p => p.Id == Convert.ToInt32( updatePostDTO.postId) );
            if (post != null) {
                post.Status = "A"; // active
                post.ImageUrl = updatePostDTO.imageUrl;
                appDbContext.SaveChanges();
                return true;
            }
            return false;
        }
    }
}
