using AspCoreFirstApp2526.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AspCoreFirstApp2526.ViewModels
{
    public class MovieDetailsViewModel
    {
        public Movie Movie { get; set; } = new Movie();
        public List<Review> Reviews { get; set; } = new List<Review>();
        public double? AverageRating { get; set; }
        public List<SelectListItem> Customers { get; set; } = new List<SelectListItem>();
        public ReviewInputModel NewReview { get; set; } = new ReviewInputModel();
        public bool ReviewsUnavailable { get; set; }
    }
}
