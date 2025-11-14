using Films_project.Models;
using Films_project.Repositories;

namespace Films_project.Services
{
    public class FilmService : IFilmService
    {
        private readonly IFilmRepository _repo;
        public FilmService(IFilmRepository repo) => _repo = repo;

        public async Task<List<Film>> GetAllAsync() => await _repo.GetAllAsync();

        public async Task<Film?> GetByIdAsync(int id) => await _repo.GetByIdAsync(id);

        public async Task AddAsync(Film film)
        {
            // Exemple de règle métier simple : titre non vide (DataAnnotations déjà)
            if (string.IsNullOrWhiteSpace(film.Title))
                throw new ArgumentException("Le titre est requis.");

            await _repo.AddAsync(film);
        }

        public async Task UpdateAsync(Film film)
        {
            if (!await _repo.ExistsAsync(film.Id))
                throw new KeyNotFoundException("Film introuvable.");

            await _repo.UpdateAsync(film);
        }

        public async Task DeleteAsync(int id)
        {
            if (!await _repo.ExistsAsync(id))
                return; // ou throw selon politique
            await _repo.DeleteAsync(id);
        }
    }
}