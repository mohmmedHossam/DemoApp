namespace DemoApp.Models
{
    public class ProductsFilter
    {
        public string? Term { get; set; }
        public decimal? MinPrice { get; set; }
        public int page { get; set; }
    }
}
