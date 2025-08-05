using Microsoft.AspNetCore.Mvc;

namespace Point_of_Sale_System.Models
{
    public class ProductService
    {
        private static List<Product> products = new List<Product>
    {
        new Product { Id = 1, Code = "AD118", Name = "PEARL AND PAPER PLANE EARINGS", Price = 2300 },
        new Product { Id = 2, Code = "NK123", Name = "NECKLACE GOLD DESIGN", Price = 4500 },
        new Product { Id = 3, Code = "RG220", Name = "Diamond Ring", Price = 5600 },
        new Product { Id = 4, Code = "BR330", Name = "Silver Bracelet", Price = 1900 },
        new Product { Id = 5, Code = "CH440", Name = "Men's Chain", Price = 2100 },
        new Product { Id = 6, Code = "ER550", Name = "Stylish Hoop Earrings", Price = 1300 },
        new Product { Id = 7, Code = "BN660", Name = "Fancy Bangles Set", Price = 3000 },
        new Product { Id = 8, Code = "PN770", Name = "Pearl Necklace", Price = 4800 },
        new Product { Id = 9, Code = "WB880", Name = "Women’s Wrist Watch", Price = 3500 },
        new Product { Id = 10, Code = "MK990", Name = "Men’s Kada (Bracelet)", Price = 2700 },
    };
        [HttpGet]
        public List<Product> GetAllProducts() => products;

        public Product GetProductByCodeOrName(string search)
        {
            return products.FirstOrDefault(p =>
                p.Code.Equals(search, StringComparison.OrdinalIgnoreCase) ||
                p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
        }
    }

}
