using System.Net;
using System.Security.Claims;
using FluentResults.Extensions.AspNetCore;
using MCC.TestTask.App.Features.Tags.Dto;
using MCC.TestTask.App.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MCC.TestTask.App.Features.Tags;

[Route("api/tag")]
public class TagController : ControllerBase
{
    private readonly TagService _tagService;

    public TagController(TagService tagService)
    {
        _tagService = tagService;
    }

    [HttpGet]
    public async Task<ActionResult<List<TagDto>>> GetTags()
    {
        return await _tagService.GetAllTagsAsync().ToActionResult();
    }

    [Authorize]
    [HttpPost]
    [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
    public async Task<ActionResult<Guid>> CreateTag([FromBody] CreateTagModel model)
    {
        var userIdString = User.FindFirstValue(BlogClaimTypes.UserId);

        if (string.IsNullOrEmpty(userIdString))
        {
            return Unauthorized("Пользователь не авторизован");
        }

        var userId = Guid.Parse(userIdString);

        return await _tagService.CreateTag(model.Name, userId).ToActionResult();
    }
}