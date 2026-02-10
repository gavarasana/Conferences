using System.Collections.Generic;
using System.Threading.Tasks;
using Hobron.Conferences.Models.Dtos;

namespace Hobron.Conferences.Services
{
    public interface IEventService
    {
        Task<IEnumerable<EventDto>> GetAllEventsAsync();
        // Future: Task AddEventAsync(EventDto dto), etc.
    }
}