using Microsoft.EntityFrameworkCore;
using MySQL_testin_purposes.Data;
using MySQL_testin_purposes.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MySQL_testin_purposes.Repositories
{
    public interface IFacultyRepository
    {
        Task<IEnumerable<Faculty>> GetAllAsync();
        Task<Faculty?> GetByIdAsync(int id);
        Task AddAsync(Faculty faculty);
        Task UpdateAsync(Faculty faculty);
        Task DeleteAsync(int id);
    }

    public class FacultyRepository : IFacultyRepository
    {
        private readonly ApplicationDbContext _context;

        public FacultyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Faculty>> GetAllAsync() => await _context.Faculties.Include(f => f.Users).ToListAsync();

        public async Task<Faculty?> GetByIdAsync(int id) => await _context.Faculties.Include(f => f.Users).FirstOrDefaultAsync(f => f.Id == id);

        public async Task AddAsync(Faculty faculty)
        {
            await _context.Faculties.AddAsync(faculty);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Faculty faculty)
        {
            _context.Faculties.Update(faculty);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var faculty = await _context.Faculties.FindAsync(id);
            if (faculty != null)
            {
                _context.Faculties.Remove(faculty);
                await _context.SaveChangesAsync();
            }
        }
    }
}
