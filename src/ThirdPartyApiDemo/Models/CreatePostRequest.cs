using System.ComponentModel.DataAnnotations;

namespace ThirdPartyApiDemo.Models;

public sealed class CreatePostRequest
{
    [Range(1, int.MaxValue)]
    public int UserId { get; init; }

    [Required, StringLength(200, MinimumLength = 3)]
    public string Title { get; init; } = string.Empty;

    [Required, StringLength(5000, MinimumLength = 1)]
    public string Body { get; init; } = string.Empty;
}
