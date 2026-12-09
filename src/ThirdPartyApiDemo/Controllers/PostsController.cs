using Microsoft.AspNetCore.Mvc;
using ThirdPartyApiDemo.Models;
using ThirdPartyApiDemo.Services;

namespace ThirdPartyApiDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PostsController(PostService postService) : ControllerBase
{
    /// <summary>Get posts from the external JSONPlaceholder API.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ExternalPostDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var posts = await postService.GetAllAsync(cancellationToken);
        return Ok(posts);
    }

    /// <summary>Get one post from the external API.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ExternalPostDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Post id must be greater than zero." });
        }

        var post = await postService.GetByIdAsync(id, cancellationToken);
        return post is null ? NotFound(new { message = $"Post {id} was not found." }) : Ok(post);
    }

    /// <summary>Create a post through the external API.</summary>
    /// <remarks>JSONPlaceholder simulates writes; created data is not persisted.</remarks>
    [HttpPost]
    [ProducesResponseType(typeof(ExternalPostDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreatePostRequest request,
        CancellationToken cancellationToken)
    {
        var created = await postService.CreateAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, created);
    }
}
