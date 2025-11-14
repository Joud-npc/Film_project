using Microsoft.AspNetCore.Mvc;
using Films_project.Models;
using Films_project.Services;

namespace Films_project.Controllers
{
    public class FilmController : Controller
    {
        private readonly IFilmService _filmService;
        public FilmController(IFilmService filmService) => _filmService = filmService;

        // GET: /Film
        [HttpGet]
        public async Task<IActionResult> Index()
            => View(await _filmService.GetAllAsync());

        // GET: /Film/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var film = await _filmService.GetByIdAsync(id);
            if (film == null) return NotFound();
            return View(film);
        }

        // GET: /Film/Create
        [HttpGet]
        public IActionResult Create() => View(new Film());

        // POST: /Film/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Film film)
        {
            if (!ModelState.IsValid) return View(film);
            await _filmService.AddAsync(film);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Film/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var film = await _filmService.GetByIdAsync(id);
            if (film == null) return NotFound();
            return View(film);
        }

        // POST: /Film/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Film film)
        {
            if (id != film.Id) return BadRequest();
            if (!ModelState.IsValid) return View(film);

            try
            {
                await _filmService.UpdateAsync(film);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: /Film/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var film = await _filmService.GetByIdAsync(id);
            if (film == null) return NotFound();
            return View(film); // confirmation page
        }

        // POST: /Film/DeleteConfirmed/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _filmService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
