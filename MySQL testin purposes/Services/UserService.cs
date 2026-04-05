using MySQL_testin_purposes.Models;
using MySQL_testin_purposes.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MySQL_testin_purposes.Services
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User?> GetUserByIdAsync(int id);
        Task<IEnumerable<User>> SearchUsersAsync(string term);
        Task CreateUserAsync(User user);
        Task UpdateUserAsync(User user);
        Task DeleteUserAsync(int id);
    }

    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;

        public UserService(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync() => await _repository.GetAllAsync();

        public async Task<User?> GetUserByIdAsync(int id) => await _repository.GetByIdAsync(id);

        public async Task<IEnumerable<User>> SearchUsersAsync(string term) => await _repository.SearchUsersAsync(term);

        public async Task CreateUserAsync(User user) => await _repository.AddAsync(user);

        public async Task UpdateUserAsync(User user) => await _repository.UpdateAsync(user);

        public async Task DeleteUserAsync(int id) => await _repository.DeleteAsync(id);
    }
}
