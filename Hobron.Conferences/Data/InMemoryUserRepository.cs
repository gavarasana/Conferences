using Hobron.Conferences.Models.Entities;

namespace Hobron.Conferences.Data
{
    public class InMemoryUserRepository : IUserRepository
    {
        private static List<UserEntity> _users = new List<UserEntity>()
        {
            new UserEntity
            {
                Id = 1,
                Name = "Alice Johnson",
                Email = "ajohnson@gmail.com",
                Password = "password123",
                FavoriteColor = "Blue"
            },
            new UserEntity
            {
                Id = 2,
                Name = "Bob Smith",
                Email = "bsmith@msn.com",
                Password = "securepass",
                FavoriteColor = "Green"
                }
        };

        public Task<IEnumerable<UserEntity>> GetAllAsync()
        {
            return Task.FromResult(_users.AsEnumerable());
        }

        public Task<UserEntity?> GetUserByEmailAsync(string email)
        {
            var user = _users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(user);
        }

        public Task<UserEntity?> GetUserByNameAndPassword(string username, string password)
        {
            var user = _users.FirstOrDefault(u => u.Name.Equals(username, StringComparison.OrdinalIgnoreCase) && u.Password == password);
            return Task.FromResult(user);
        }
    }
}
