namespace AspCoreFirstApp2526.Models
{
    public static class StaticData
    {
        public static readonly List<Customer> Customers = new()
        {
            new Customer { Id = 1, Name = "Amal Ben Salah" },
            new Customer { Id = 2, Name = "Youssef Trabelsi" },
            new Customer { Id = 3, Name = "Sana Mejri" }
        };
    }
}
