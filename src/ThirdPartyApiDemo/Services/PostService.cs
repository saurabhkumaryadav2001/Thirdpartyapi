using ThirdPartyApiDemo.Clients;
using ThirdPartyApiDemo.Models;

namespace ThirdPartyApiDemo.Services;

public sealed class PostService(IJsonPlaceholderClient client)
{
    public Task<IReadOnlyList<ExternalPostDto>> GetAllAsync(CancellationToken cancellationToken) =>
        client.GetPostsAsync(cancellationToken);

    public Task<ExternalPostDto?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        client.GetPostByIdAsync(id, cancellationToken);

    public Task<ExternalPostDto> CreateAsync(
        CreatePostRequest request,
        CancellationToken cancellationToken) =>
        client.CreatePostAsync(request, cancellationToken);
}
