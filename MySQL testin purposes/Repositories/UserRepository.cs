using Microsoft.EntityFrameworkCore;
using MySQL_testin_purposes.Data;
using MySQL_testin_purposes.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MySQL_testin_purposes.Repositories
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<User?> GetByIdAsync(int id);
        Task<IEnumerable<User>> SearchUsersAsync(string term);
        Task AddAsync(User user);
        Task UpdateAsync(User user);
        Task DeleteAsync(int id);
    }

    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetAllAsync() => 
            await _context.Users.Include(u => u.Faculty).ToListAsync();

        public async Task<User?> GetByIdAsync(int id) => 
            await _context.Users.Include(u => u.Faculty).FirstOrDefaultAsync(u => u.Id == id);

        public async Task<IEnumerable<User>> SearchUsersAsync(string term)
        {
            return await _context.Users
                .Include(u => u.Faculty)
                .Where(u => u.Username.Contains(term) || (u.Faculty != null && u.Faculty.Name.Contains(term)))
                .ToListAsync();
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }
    }
}
