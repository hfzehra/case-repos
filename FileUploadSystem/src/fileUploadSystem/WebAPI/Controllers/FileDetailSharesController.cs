using Application.Features.FileDetailShares.Commands.Create;
using Application.Features.FileDetailShares.Commands.Delete;
using Application.Features.FileDetailShares.Commands.Update;
using Application.Features.FileDetailShares.Queries.GetById;
using Application.Features.FileDetailShares.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FileDetailSharesController : BaseController
{
    [HttpPost]
    public async Task<IActionResult> Add([FromBody] CreateFileDetailShareCommand createFileDetailShareCommand)
    {
        CreatedFileDetailShareResponse response = await Mediator.Send(createFileDetailShareCommand);

        return Created(uri: "", response);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateFileDetailShareCommand updateFileDetailShareCommand)
    {
        UpdatedFileDetailShareResponse response = await Mediator.Send(updateFileDetailShareCommand);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        DeletedFileDetailShareResponse response = await Mediator.Send(new DeleteFileDetailShareCommand { Id = id });

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        GetByIdFileDetailShareResponse response = await Mediator.Send(new GetByIdFileDetailShareQuery { Id = id });
        return Ok(response);
    }

    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListFileDetailShareQuery getListFileDetailShareQuery = new() { PageRequest = pageRequest };
        GetListResponse<GetListFileDetailShareListItemDto> response = await Mediator.Send(getListFileDetailShareQuery);
        return Ok(response);
    }
}