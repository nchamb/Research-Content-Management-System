using AutoMapper;
using RCMS.DTOs;
using RCMS.Models.Entities;
using System.Linq;

namespace RCMS.Mappings
{
    public class TagProfile : Profile
    {
        public TagProfile()
        {
            // Entity -> Read DTO
            CreateMap<Tag, TagReadDto>()
                .ForMember(d => d.ResearchIds,
                    opt => opt.MapFrom(s => s.ResearchTags.Select(rt => rt.ResearchId)));

            // Create/Update DTO -> Entity
            CreateMap<TagCreateDto, Tag>();
            CreateMap<TagUpdateDto, Tag>();
        }
    }
}
