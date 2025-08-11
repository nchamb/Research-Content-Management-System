using AutoMapper;
using RCMS.Models.Entities;
using RCMS.DTOs;

namespace RCMS.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User mappings
            CreateMap<User, UserDto>();
            CreateMap<User, AuthResponseDto>();
            CreateMap<RegisterDto, User>();
            
            //Research Mappings
            CreateMap<Research, ResearchDto>()
            .ForMember(dest => dest.UploadedByName, opt => opt.MapFrom(src => src.UploadedBy.FullName));

            CreateMap<CreateResearchDto, Research>();
            CreateMap<UpdateResearchDto, Research>();
        }
    }
}