using AspCoreFirstApp2526.Data;
using AspCoreFirstApp2526.Models;
using AspCoreFirstApp2526.Services;
using AspCoreFirstApp2526.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp2526.Controllers
{
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly RentalDbContext _rentalDb;
        private readonly RentalService _rentalService;
        private readonly ReviewService _reviewService;

        public MovieController(
            ApplicationDbContext db,
            RentalDbContext rentalDb,
            RentalService rentalService,
            ReviewService reviewService)
        {
            _db = db;
            _rentalDb = rentalDb;
            _rentalService = rentalService;
            _reviewService = reviewService;
        }

        [HttpGet("Movie")]
        [HttpGet("Movie/Index")]
        public async Task<IActionResult> Index(string? sortOrder, int page = 1, int pageSize = 5)
        {
            sortOrder = string.IsNullOrEmpty(sortOrder) ? "name" : sortOrder;
            pageSize = Math.Clamp(pageSize, 1, 50);
            page = Math.Max(page, 1);

            var query = _db.Movies.AsNoTracking().Include(m => m.Genre).AsQueryable();

            var ordered = sortOrder switch
            {
                "name_desc" => query.OrderByDescending(m => m.Name),
                "genre" => query.OrderBy(m => m.Genre!.Name),
                "genre_desc" => query.OrderByDescending(m => m.Genre!.Name),
                _ => query.OrderBy(m => m.Name)
            };

            var total = await ordered.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
            page = Math.Min(page, totalPages);

            var movies = await ordered
                .ThenBy(m => m.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return View(new MovieIndexViewModel
            {
                Movies = movies,
                SortOrder = sortOrder,
                Page = page,
                PageSize = pageSize,
                TotalPages = totalPages,
                TotalCount = total
            });
        }

        [HttpGet("Movie/Details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _db.Movies
                .AsNoTracking()
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return NotFound();

            var model = new MovieDetailsViewModel
            {
                Movie = movie,
                Customers = await _rentalDb.Customers
                    .AsNoTracking()
                    .OrderBy(c => c.Name)
                    .Select(c => new SelectListItem { Text = c.Name, Value = c.Id.ToString() })
                    .ToListAsync()
            };

            try
            {
                model.Reviews = await _reviewService.GetByMovieAsync(id);
                model.AverageRating = await _reviewService.GetAverageRatingAsync(id);
            }
            catch (Exception)
            {
                model.ReviewsUnavailable = true;
            }

            return View(model);
        }

        [HttpGet("Movie/Create")]
        public async Task<IActionResult> Create()
        {
            await LoadGenres();
            return View(new Movie());
        }

        [HttpPost("Movie/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
        {
            if (!await _db.Genres.AnyAsync(g => g.Id == movie.GenreId))
            {
                ModelState.AddModelError(nameof(Movie.GenreId), "Veuillez choisir un genre valide.");
            }

            if (!ModelState.IsValid)
            {
                await LoadGenres(movie.GenreId);
                return View(movie);
            }

            movie.IsAvailable = true;
            _db.Movies.Add(movie);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("Movie/Edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _db.Movies.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return NotFound();

            await LoadGenres(movie.GenreId);
            return View(movie);
        }

        [HttpPost("Movie/Edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Name,GenreId")] Movie input)
        {
            var movie = await _db.Movies.FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return NotFound();

            if (!await _db.Genres.AnyAsync(g => g.Id == input.GenreId))
            {
                ModelState.AddModelError(nameof(Movie.GenreId), "Veuillez choisir un genre valide.");
            }

            if (!ModelState.IsValid)
            {
                input.Id = id;
                input.IsAvailable = movie.IsAvailable;
                await LoadGenres(input.GenreId);
                return View(input);
            }

            movie.Name = input.Name;
            movie.GenreId = input.GenreId;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("Movie/Delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _db.Movies
                .AsNoTracking()
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return NotFound();
            return View(movie);
        }

        [HttpPost("Movie/Delete/{id:int}")]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _db.Movies.FirstOrDefaultAsync(m => m.Id == id);
            if (movie != null)
            {
                _db.Movies.Remove(movie);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost("Movie/Rent/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rent(int id, int customerId)
        {
            var result = await _rentalService.RentAsync(id, customerId);

            if (result.Success)
            {
                TempData["RentSuccess"] = "Location enregistrée avec succès.";
            }
            else
            {
                TempData["RentError"] = result.Error;
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost("Movie/AddReview/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(int id, ReviewInputModel input)
        {
            if (!await _db.Movies.AnyAsync(m => m.Id == id)) return NotFound();

            if (!ModelState.IsValid)
            {
                TempData["ReviewError"] = string.Join(" ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));
                return RedirectToAction(nameof(Details), new { id });
            }

            var tags = (input.Tags ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();

            var review = new Review
            {
                MovieId = id,
                Author = input.Author,
                Rating = input.Rating,
                Comment = input.Comment,
                Tags = tags,
                Spoiler = input.Spoiler,
                Language = input.Language
            };

            try
            {
                await _reviewService.AddAsync(review);
                TempData["ReviewSuccess"] = "Merci pour votre avis.";
            }
            catch (Exception)
            {
                TempData["ReviewError"] = "Impossible d'enregistrer l'avis : MongoDB est indisponible.";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet("Movie/released/{year:int:length(4)}/{month:int:range(1,12)?}")]
        public IActionResult ByRelease(int year, int? month)
        {
            return Content(month.HasValue
                ? $"Films sortis en {month:00}/{year}"
                : $"Films sortis en {year}");
        }

        [HttpGet("Movie/Customers/{id:int}")]
        public async Task<IActionResult> Customers(int id)
        {
            var movie = await _db.Movies.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return NotFound();

            return View(new MovieCustomerViewModel
            {
                Movie = movie,
                Customers = StaticData.Customers
            });
        }

        private async Task LoadGenres(Guid? selected = null)
        {
            var genres = await _db.Genres.AsNoTracking().OrderBy(g => g.Name).ToListAsync();
            ViewBag.Genres = new SelectList(genres, nameof(Genre.Id), nameof(Genre.Name), selected);
        }
    }
}
