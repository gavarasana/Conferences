using System.Collections.Generic;
using System.Threading.Tasks;
using Hobron.Conferences.Models.Entities;

namespace Hobron.Conferences.Data
{
    public interface IEventRepository
    {
        Task<IEnumerable<EventEntity>> GetAllAsync();
        // Future: Add methods like GetByIdAsync, AddAsync, UpdateAsync, DeleteAsync
    }
}