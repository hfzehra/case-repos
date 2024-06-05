using Application.Features.FileDetails.Commands.Create;
using Application.Features.FileDetails.Commands.Delete;
using Application.Features.FileDetails.Commands.Update;
using Application.Features.FileDetails.Queries.GetById;
using Application.Features.FileDetails.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FileDetailsController : BaseController
{
    [HttpPost]
    public async Task<IActionResult> Add([FromBody] CreateFileDetailCommand createFileDetailCommand)
    {
        CreatedFileDetailResponse response = await Mediator.Send(createFileDetailCommand);

        return Created(uri: "", response);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateFileDetailCommand updateFileDetailCommand)
    {
        UpdatedFileDetailResponse response = await Mediator.Send(updateFileDetailCommand);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        DeletedFileDetailResponse response = await Mediator.Send(new DeleteFileDetailCommand { Id = id });

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        GetByIdFileDetailResponse response = await Mediator.Send(new GetByIdFileDetailQuery { Id = id });
        return Ok(response);
    }

    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListFileDetailQuery getListFileDetailQuery = new() { PageRequest = pageRequest };
        GetListResponse<GetListFileDetailListItemDto> response = await Mediator.Send(getListFileDetailQuery);
        return Ok(response);
    }
}
