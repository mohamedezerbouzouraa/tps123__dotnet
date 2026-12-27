using AspCoreFirstApp2526.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace AspCoreFirstApp2526.Services
{
    public class ReviewService
    {
        private readonly IMongoCollection<Review> _reviews;

        public ReviewService(IMongoClient client, IOptions<MongoSettings> options)
        {
            var settings = options.Value;
            _reviews = client.GetDatabase(settings.DatabaseName)
                .GetCollection<Review>(settings.ReviewsCollection);
        }

        public async Task<List<Review>> GetByMovieAsync(int movieId)
        {
            return await _reviews
                .Find(r => r.MovieId == movieId)
                .SortByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task AddAsync(Review review)
        {
            await _reviews.InsertOneAsync(review);
        }

        public async Task<double?> GetAverageRatingAsync(int movieId)
        {
            var ratings = await _reviews
                .Find(r => r.MovieId == movieId)
                .Project(r => r.Rating)
                .ToListAsync();

            if (ratings.Count == 0)
            {
                return null;
            }

            return Math.Round(ratings.Average(), 1);
        }
    }
}
