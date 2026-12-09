using ThirdPartyApiDemo.Models;

namespace ThirdPartyApiDemo.Clients;

public interface IJsonPlaceholderClient
{
    Task<IReadOnlyList<ExternalPostDto>> GetPostsAsync(CancellationToken cancellationToken);
    Task<ExternalPostDto?> GetPostByIdAsync(int id, CancellationToken cancellationToken);
    Task<ExternalPostDto> CreatePostAsync(CreatePostRequest request, CancellationToken cancellationToken);
}
