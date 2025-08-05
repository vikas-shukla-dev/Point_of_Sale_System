using Microsoft.AspNetCore.Mvc;
using Point_of_Sale_System.Models;

namespace Point_of_Sale_System.Controllers
{
    [Route("pos")]
    public class POSController : Controller
    {
        private static List<CartItems> cart = new List<CartItems>();
        private readonly ProductService _productService;

        public POSController()
        {
            _productService = new ProductService();
        }

        public IActionResult Index()    
        {
            ViewBag.Cart = cart;
            ViewBag.Total = cart.Sum(x => x.Subtotal);
            ViewBag.TotalItems = cart.Sum(x => x.Quantity);
            return View(_productService.GetAllProducts());
        }

        [HttpPost("add")]
        public IActionResult AddToCart(string search)
        {
            var product = _productService.GetProductByCodeOrName(search);
            if (product != null)
            {
                var existing = cart.FirstOrDefault(c => c.ProductId == product.Id);
                if (existing != null)
                    existing.Quantity++;
                else
                    cart.Add(new CartItems
                    {
                        ProductId = product.Id,
                        ProductName = product.Name,
                        Price = product.Price,
                        Quantity = 1
                    });
            }

            return RedirectToAction("Index");
        }

        [HttpPost("update")]
        public IActionResult UpdateQuantity(int productId, int quantity)
        {
            var item = cart.FirstOrDefault(x => x.ProductId == productId);
            if (item != null)
            {
                item.Quantity = quantity;
            }
            return RedirectToAction("Index");
        }

        [HttpPost("remove")]
        public IActionResult RemoveFromCart(int productId)
        {
            cart.RemoveAll(x => x.ProductId == productId);
            return RedirectToAction("Index");
        }
    }

}
