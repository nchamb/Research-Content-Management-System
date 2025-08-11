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

            // Research mappings
            CreateMap<Research, ResearchDto>()
                .ForMember(d => d.UploadedByName, opt => opt.MapFrom(s => s.UploadedBy.FullName));
            CreateMap<CreateResearchDto, Research>();
            CreateMap<CreateResearchDto, Research>()
                .ForMember(d => d.UploadedAt, opt => opt.Ignore())
                .ForMember(d => d.Id, opt => opt.Ignore());

            // Comment mappings
            CreateMap<Comment, CommentDto>();
            CreateMap<CommentDto, Comment>();

            // Tag mappings
            CreateMap<Tag, TagReadDto>()
                .ForMember(d => d.ResearchIds, opt => opt.MapFrom(s => s.ResearchTags.Select(rt => rt.ResearchId)));
            CreateMap<TagCreateDto, Tag>();
            CreateMap<TagUpdateDto, Tag>();

            // Rating mappings (from master branch)
            CreateMap<Rating, RatingDto>()
                .ForMember(d => d.ResearchTitle, opt => opt.MapFrom(s => s.Research.Title))
                .ForMember(d => d.UserName, opt => opt.MapFrom(s => s.User.FullName));
            CreateMap<RatingCreateDto, Rating>();
        }
    }
}