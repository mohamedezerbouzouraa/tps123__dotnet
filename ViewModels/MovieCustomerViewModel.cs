using AspCoreFirstApp2526.Models;

namespace AspCoreFirstApp2526.ViewModels
{
    public class MovieCustomerViewModel
    {
        public Movie Movie { get; set; } = new Movie();
        public List<Customer> Customers { get; set; } = new List<Customer>();
    }
}
