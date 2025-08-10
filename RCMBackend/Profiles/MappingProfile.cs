using AutoMapper;
using RCMS.DTOs;
using RCMS.Models.Entities;

namespace RCMS.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Research, ResearchDto>()
                .ForMember(dest => dest.UploadedByName, opt => opt.MapFrom(src => src.UploadedBy.FullName));

            CreateMap<CreateResearchDto, Research>();
            CreateMap<UpdateResearchDto, Research>();
        }
    }
}
