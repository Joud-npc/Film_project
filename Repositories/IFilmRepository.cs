using Films_project.Models;

namespace Films_project.Repositories
{
    public interface IFilmRepository
    {
        Task<List<Film>> GetAllAsync();
        Task<Film?> GetByIdAsync(int id);
        Task AddAsync(Film film);
        Task UpdateAsync(Film film);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}