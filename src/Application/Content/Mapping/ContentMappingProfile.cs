using AutoMapper;
using GodApi.Application.Content.DTOs;
using GodApi.Domain.Models.Content;

namespace GodApi.Application.Content.Mapping;

/// <summary>
/// 内容模块的AutoMapper映射配置
/// </summary>
public class ContentMappingProfile : Profile
{
    public ContentMappingProfile()
    {
        // 媒体分类映射
        CreateMap<MediaCategory, MediaCategoryDto>()
            .ForMember(dest => dest.Children, opt => opt.MapFrom(src => src.Children))
            .ForMember(dest => dest.ParentName, opt => opt.MapFrom(src => src.Parent != null ? src.Parent.Name : null))
            .ForMember(dest => dest.MediaItemCount, opt => opt.Ignore());

        // 媒体项映射
        CreateMap<MediaItem, MediaItemDto>()
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()))
            .ForMember(dest => dest.SourceType, opt => opt.MapFrom(src => src.SourceType.ToString()))
            .ForMember(dest => dest.Tags, opt => opt.MapFrom(src => src.Tags.Select(t => t.Name).ToList()))
            .ForMember(dest => dest.Categories, opt => opt.MapFrom(src => src.Categories.Select(c => c.Category)))
            .ForMember(dest => dest.Url, opt => opt.Ignore());
    }
}