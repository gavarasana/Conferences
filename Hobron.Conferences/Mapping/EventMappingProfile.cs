using AutoMapper;
using Hobron.Conferences.Models.Dtos;
using Hobron.Conferences.Models.Entities;

namespace Hobron.Conferences.Mapping
{
    public class EventMappingProfile : Profile
    {
        public EventMappingProfile()
        {
            CreateMap<EventEntity, EventDto>()
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src =>
                    MapCategoryToString(src)));

            CreateMap<EventDto, EventEntity>()
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src =>
                    TryParseCategory(src.Category)));
        }

        private static string MapCategoryToString(EventEntity src)
        {
            return src.Category switch
            {
                EventCategory.CloudAndInfrastructure => "Cloud & Infrastructure",
                EventCategory.SoftwareEngineering => "Software Engineering",
                EventCategory.ApplicationSecurity => "Application Security",
                EventCategory.ArtificialIntelligence => "Artificial Intelligence",
                _ => src.Category.ToString()
            };
        }

        private static EventCategory TryParseCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                return EventCategory.SoftwareEngineering;

            // Normalize common variants into enum names used by EventCategory
            var normalized = category
                .Replace("&", "And", StringComparison.OrdinalIgnoreCase)
                .Replace(" ", string.Empty, StringComparison.OrdinalIgnoreCase)
                .Replace("-", string.Empty, StringComparison.OrdinalIgnoreCase);

            return Enum.TryParse<EventCategory>(normalized, ignoreCase: true, out var parsed)
                ? parsed
                : EventCategory.SoftwareEngineering;
        }
    }
}