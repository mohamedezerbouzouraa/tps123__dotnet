namespace AspCoreFirstApp2526.ViewModels
{
    public class CustomerListItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string MembershipName { get; set; } = string.Empty;
        public int DiscountPercent { get; set; }
    }
}
