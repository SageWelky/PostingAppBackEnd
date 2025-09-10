using PostingAppBackEnd.Services;
using PostingAppBackEnd.Models;

namespace PostingAppBackEnd.GraphQL;

public class Mutation
{
    public async Task<Post> CreatePostAsync(
        string title,
        string content,
        int authorId,
        [Service] IPostService postService)
    {
        return await postService.CreatePostAsync(title, content, authorId);
    }
}
