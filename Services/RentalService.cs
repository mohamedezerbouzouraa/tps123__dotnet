using AspCoreFirstApp2526.Data;
using AspCoreFirstApp2526.Models;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp2526.Services
{
    public class RentalResult
    {
        public bool Success { get; private set; }
        public string? Error { get; private set; }

        public static RentalResult Ok() => new RentalResult { Success = true };
        public static RentalResult Fail(string error) => new RentalResult { Success = false, Error = error };
    }

    public class RentalService
    {
        private readonly ApplicationDbContext _catalog;
        private readonly RentalDbContext _rental;

        public RentalService(ApplicationDbContext catalog, RentalDbContext rental)
        {
            _catalog = catalog;
            _rental = rental;
        }

        public async Task<RentalResult> RentAsync(int movieId, int customerId)
        {
            var movie = await _catalog.Movies.FirstOrDefaultAsync(m => m.Id == movieId);
            if (movie == null)
            {
                return RentalResult.Fail("Film introuvable.");
            }

            if (!movie.IsAvailable)
            {
                return RentalResult.Fail("Ce film n'est pas disponible.");
            }

            var customerExists = await _rental.Customers.AnyAsync(c => c.Id == customerId);
            if (!customerExists)
            {
                return RentalResult.Fail("Client introuvable.");
            }

            movie.IsAvailable = false;

            try
            {
                await _catalog.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return RentalResult.Fail("Ce film vient d'être loué par un autre client.");
            }
            catch (DbUpdateException)
            {
                return RentalResult.Fail("Impossible de mettre à jour le catalogue.");
            }

            try
            {
                _rental.Rentals.Add(new Rental
                {
                    MovieId = movieId,
                    CustomerId = customerId,
                    RentedAt = DateTime.UtcNow
                });
                await _rental.SaveChangesAsync();
            }
            catch (Exception)
            {
                await _catalog.Movies
                    .Where(m => m.Id == movieId)
                    .ExecuteUpdateAsync(s => s.SetProperty(m => m.IsAvailable, true));

                return RentalResult.Fail("La location a échoué : l'opération a été annulée.");
            }

            return RentalResult.Ok();
        }
    }
}
