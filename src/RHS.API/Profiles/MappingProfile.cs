using AutoMapper;
using RHS.API.DTO;
using RHS.Domain.Portfolio;

namespace RHS.API.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        //CreateMap<, >().ReverseMap();
        CreateMap<ProfileEntity, ProfileResponseDto>().ReverseMap();
        CreateMap<ProjectEntity, ProjectResponseDto>().ReverseMap();
    }
}

