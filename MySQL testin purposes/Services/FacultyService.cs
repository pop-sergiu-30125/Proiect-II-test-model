using MySQL_testin_purposes.Models;
using MySQL_testin_purposes.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MySQL_testin_purposes.Services
{
    public interface IFacultyService
    {
        Task<IEnumerable<Faculty>> GetAllFacultiesAsync();
        Task<Faculty?> GetFacultyByIdAsync(int id);
        Task CreateFacultyAsync(Faculty faculty);
        Task UpdateFacultyAsync(Faculty faculty);
        Task DeleteFacultyAsync(int id);
    }

    public class FacultyService : IFacultyService
    {
        private readonly IFacultyRepository _repository;

        public FacultyService(IFacultyRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Faculty>> GetAllFacultiesAsync() => await _repository.GetAllAsync();

        public async Task<Faculty?> GetFacultyByIdAsync(int id) => await _repository.GetByIdAsync(id);

        public async Task CreateFacultyAsync(Faculty faculty) => await _repository.AddAsync(faculty);

        public async Task UpdateFacultyAsync(Faculty faculty) => await _repository.UpdateAsync(faculty);

        public async Task DeleteFacultyAsync(int id) => await _repository.DeleteAsync(id);
    }
}
