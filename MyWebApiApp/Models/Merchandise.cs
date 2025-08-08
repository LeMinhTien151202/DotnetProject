namespace MyWebApiApp.Models
{
    public class MerchandiseVM
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }

    }

    public class Merchandise : MerchandiseVM
    {
        public Guid Id { get; set; }

    }
}
