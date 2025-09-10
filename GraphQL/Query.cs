using ModelUser = PostingAppBackEnd.Models.User;
using ModelPost = PostingAppBackEnd.Models.Post;
using PostingAppBackEnd.Repositories;
using PostingAppBackEnd.Services;

namespace PostingAppBackEnd.GraphQL;

public class Query
{
    public Task<ModelUser?> User(int id, [Service] IUserRepository userRepository) =>
    userRepository.GetByIdAsync(id);

    public Task<List<ModelPost>> Posts([Service] IPostService postService) =>
    postService.GetPostsAsync();

}
