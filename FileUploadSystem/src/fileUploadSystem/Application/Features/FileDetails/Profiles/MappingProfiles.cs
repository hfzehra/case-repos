using Application.Features.FileDetails.Commands.Create;
using Application.Features.FileDetails.Commands.Delete;
using Application.Features.FileDetails.Commands.Update;
using Application.Features.FileDetails.Queries.GetById;
using Application.Features.FileDetails.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.FileDetails.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<FileDetail, CreateFileDetailCommand>().ReverseMap();
        CreateMap<FileDetail, CreatedFileDetailResponse>().ReverseMap();
        CreateMap<FileDetail, UpdateFileDetailCommand>().ReverseMap();
        CreateMap<FileDetail, UpdatedFileDetailResponse>().ReverseMap();
        CreateMap<FileDetail, DeleteFileDetailCommand>().ReverseMap();
        CreateMap<FileDetail, DeletedFileDetailResponse>().ReverseMap();
        CreateMap<FileDetail, GetByIdFileDetailResponse>().ReverseMap();
        CreateMap<FileDetail, GetListFileDetailListItemDto>().ReverseMap();
        CreateMap<IPaginate<FileDetail>, GetListResponse<GetListFileDetailListItemDto>>().ReverseMap();
    }
}
