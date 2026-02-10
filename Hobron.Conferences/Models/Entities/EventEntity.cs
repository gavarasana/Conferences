using System;

namespace Hobron.Conferences.Models.Entities
{
    public enum EventCategory
    {
        CloudAndInfrastructure = 1,
        SoftwareEngineering = 2,
        ApplicationSecurity = 3,
        ArtificialIntelligence = 4
    }

    public class EventEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public EventCategory Category { get; set; }
    }
}