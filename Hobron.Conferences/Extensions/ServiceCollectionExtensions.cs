using Hobron.Conferences.Mapping;

namespace Hobron.Conferences.Extensions
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Registers AutoMapper and the project's mapping profiles.
        /// Call from Program.cs: builder.Services.AddMappings();
        /// </summary>
        public static IServiceCollection AddAutoMapperMappings(this IServiceCollection services)
        {
            // Register AutoMapper and add the mapping profiles from this assembly.
            // The overload below lets you provide configuration and target assemblies.
            services.AddAutoMapper(cfg =>
            {
                // Optional global settings for AutoMapper configuration
                cfg.AllowNullCollections = true;
                cfg.AllowNullDestinationValues = true;

                // If you need to configure profiles explicitly, you can:
                // cfg.AddProfile<EventMappingProfile>();
            }, typeof(EventMappingProfile).Assembly);

            return services;
        }
    }
}
