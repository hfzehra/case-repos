using Application.Features.FileDetailShares.Commands.Create;
using Application.Features.FileDetailShares.Commands.Delete;
using Application.Features.FileDetailShares.Commands.Update;
using Application.Features.FileDetailShares.Queries.GetById;
using Application.Features.FileDetailShares.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.FileDetailShares.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<FileDetailShare, CreateFileDetailShareCommand>().ReverseMap();
        CreateMap<FileDetailShare, CreatedFileDetailShareResponse>().ReverseMap();
        CreateMap<FileDetailShare, UpdateFileDetailShareCommand>().ReverseMap();
        CreateMap<FileDetailShare, UpdatedFileDetailShareResponse>().ReverseMap();
        CreateMap<FileDetailShare, DeleteFileDetailShareCommand>().ReverseMap();
        CreateMap<FileDetailShare, DeletedFileDetailShareResponse>().ReverseMap();
        CreateMap<FileDetailShare, GetByIdFileDetailShareResponse>().ReverseMap();
        CreateMap<FileDetailShare, GetListFileDetailShareListItemDto>().ReverseMap();
        CreateMap<IPaginate<FileDetailShare>, GetListResponse<GetListFileDetailShareListItemDto>>().ReverseMap();
    }
}