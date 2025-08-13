using AutoMapper;
using RCMS.DTOs;
using RCMS.Models.Entities;
using System.Linq;

namespace RCMS.Mappings
{
    public class ResearchTagProfile : Profile
    {
        public ResearchTagProfile()
        {
            // Single mapping (POST assign)
            CreateMap<ResearchTagDto, ResearchTag>();

            // Read shape: entity set -> DTO with title + tagIds
            CreateMap<Research, ResearchTagReadDto>()
                .ForMember(d => d.ResearchId, opt => opt.MapFrom(s => s.Id))
                .ForMember(d => d.ResearchTitle, opt => opt.MapFrom(s => s.Title))
                .ForMember(d => d.TagIds, opt => opt.MapFrom(
                    s => s.ResearchTags.Select(rt => rt.TagId)));

            // Bulk DTO is request-only; no direct entity mapping needed
        }
    }
}
