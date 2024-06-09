using Application.Features.Accounts.Commands.Create;
using Application.Features.Accounts.Commands.Delete;
using Application.Features.Accounts.Commands.Update;
using Application.Features.Accounts.Queries.GetById;
using Application.Features.Accounts.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;
using Application.Features.Accounts.Queries.GetAllFileByUserId;

namespace Application.Features.Accounts.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<Account, CreateAccountCommand>().ReverseMap();
        CreateMap<Account, CreatedAccountResponse>().ReverseMap();
        CreateMap<Account, UpdateAccountCommand>().ReverseMap();
        CreateMap<Account, UpdatedAccountResponse>().ReverseMap();
        CreateMap<Account, DeleteAccountCommand>().ReverseMap();
        CreateMap<Account, DeletedAccountResponse>().ReverseMap();
        CreateMap<Account, GetByIdAccountResponse>().ReverseMap();
        CreateMap<Account, GetListAccountListItemDto>().ReverseMap();
        CreateMap<IPaginate<Account>, GetListResponse<GetListAccountListItemDto>>().ReverseMap();

        CreateMap<Account, GetAllFileByUserIdResponse>()
            .ForMember(x => x.AccountId, opt => opt.MapFrom(x => x.Id))
            .ForMember(x => x.FileDtos, opt => opt.MapFrom(la => la.FileDetailShares.Select(x => new FileDto
            {
                Id = x.Id,
                FileName = x.FileDetail.FileName,
                FileUrl = x.FileDetail.FileURL,
            }).ToList()))
            .ReverseMap();
    }
}