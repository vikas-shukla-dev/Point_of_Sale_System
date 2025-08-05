namespace Point_of_Sale_System.Models
{
    public class Product
    {
        public int Id { get; set; }
        public required string Code { get; set; }
        public required string Name { get; set; }
        public decimal Price { get; set; }
    }
}
