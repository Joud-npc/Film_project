using Microsoft.EntityFrameworkCore;
using Films_project.Data;
using Films_project.Models;

namespace Films_project.Repositories
{
    public class FilmRepository : IFilmRepository
    {
        private readonly ApplicationDbContext _ctx;
        public FilmRepository(ApplicationDbContext ctx) => _ctx = ctx;

        public async Task<List<Film>> GetAllAsync()
            => await _ctx.Films.AsNoTracking().ToListAsync();

        public async Task<Film?> GetByIdAsync(int id)
            => await _ctx.Films.FindAsync(id);

        public async Task AddAsync(Film film)
        {
            await _ctx.Films.AddAsync(film);
            await _ctx.SaveChangesAsync();
        }

        public async Task UpdateAsync(Film film)
        {
            _ctx.Films.Update(film);
            await _ctx.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var film = await _ctx.Films.FindAsync(id);
            if (film is null) return;
            _ctx.Films.Remove(film);
            await _ctx.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(int id)
            => await _ctx.Films.AnyAsync(f => f.Id == id);
    }
}