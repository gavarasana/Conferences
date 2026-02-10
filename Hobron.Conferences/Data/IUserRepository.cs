using Hobron.Conferences.Models.Entities;

namespace Hobron.Conferences.Data
{
    public interface IUserRepository
    {
        Task<IEnumerable<UserEntity>> GetAllAsync();
        Task<UserEntity?> GetUserByNameAndPassword(string username, string password);
        Task<UserEntity?> GetUserByEmailAsync(string email);

        // Future: Add methods like GetByIdAsync, AddAsync, UpdateAsync, DeleteAsync
    }
}
