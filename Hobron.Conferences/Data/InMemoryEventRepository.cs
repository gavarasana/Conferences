using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Hobron.Conferences.Models.Entities;

namespace Hobron.Conferences.Data
{
    public class InMemoryEventRepository : IEventRepository
    {
        private readonly List<EventEntity> _events;

        public InMemoryEventRepository()
        {
            _events = new List<EventEntity>
            {
                new EventEntity
                {
                    Name = "Hobron Cloud Summit",
                    StartDate = DateTime.Today.AddDays(15).AddHours(9),
                    EndDate = DateTime.Today.AddDays(15).AddHours(17),
                    Category = EventCategory.CloudAndInfrastructure
                },
                new EventEntity
                {
                    Name = "Hobron Software Engineering Day",
                    StartDate = DateTime.Today.AddDays(30).AddHours(8),
                    EndDate = DateTime.Today.AddDays(30).AddHours(16),
                    Category = EventCategory.SoftwareEngineering
                },
                new EventEntity
                {
                    Name = "Application Security Forum",
                    StartDate = DateTime.Today.AddDays(45).AddHours(9),
                    EndDate = DateTime.Today.AddDays(45).AddHours(15),
                    Category = EventCategory.ApplicationSecurity
                },
                new EventEntity
                {
                    Name = "AI & ML Conference",
                    StartDate = DateTime.Today.AddDays(60).AddHours(9),
                    EndDate = DateTime.Today.AddDays(61).AddHours(17),
                    Category = EventCategory.ArtificialIntelligence
                }
            };
        }

        public Task<IEnumerable<EventEntity>> GetAllAsync()
        {
            return Task.FromResult(_events.AsEnumerable());
        }
    }
}