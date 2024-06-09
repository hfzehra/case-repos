using NArchitecture.Core.Application.Dtos;
using NArchitecture.Core.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Accounts.Queries.GetAllFileByUserId;
public class GetAllFileByUserIdResponse : IResponse
{
    public int AccountId { get; set; }
    public List<FileDto> FileDtos { get; set; }
}

public class FileDto : IDto
{
    public int Id { get; set; }
    public string FileName { get; set; }
    public string FileUrl { get; set; }
}

