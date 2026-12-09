using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ThirdPartyApiDemo.Models;

namespace ThirdPartyApiDemo.Clients;

public sealed class JsonPlaceholderClient(
    HttpClient httpClient,
    ILogger<JsonPlaceholderClient> logger) : IJsonPlaceholderClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<IReadOnlyList<ExternalPostDto>> GetPostsAsync(
        CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync("posts", cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        var posts = await response.Content.ReadFromJsonAsync<List<ExternalPostDto>>(
            JsonOptions, cancellationToken);

        return posts ?? [];
    }

    public async Task<ExternalPostDto?> GetPostByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync($"posts/{id}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<ExternalPostDto>(
            JsonOptions, cancellationToken);
    }

    public async Task<ExternalPostDto> CreatePostAsync(
        CreatePostRequest request,
        CancellationToken cancellationToken)
    {
        using var response = await httpClient.PostAsJsonAsync("posts", request, JsonOptions, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        var created = await response.Content.ReadFromJsonAsync<ExternalPostDto>(
            JsonOptions, cancellationToken);

        return created ?? throw new InvalidOperationException(
            "The third-party API returned an empty response for the create request.");
    }

    private async Task EnsureSuccessAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        logger.LogWarning(
            "Third-party API returned HTTP {StatusCode}. Response: {ResponseBody}",
            (int)response.StatusCode,
            Truncate(responseBody, 1000));

        throw new HttpRequestException(
            $"Third-party API request failed with status {(int)response.StatusCode} ({response.ReasonPhrase}).",
            null,
            response.StatusCode);
    }

    private static string Truncate(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..maxLength] + "...";
}
