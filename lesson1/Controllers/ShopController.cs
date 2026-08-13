using lesson1.Models;
using Microsoft.AspNetCore.Mvc;

namespace lesson1.Controllers
{
    public class ShopController : Controller
    {
        private readonly List<Shop> shops = new List<Shop>
        {
            new Shop { Id = 1, Name = "Item 1", Price = 10.99m, Description = "Description for Item 1" },
            new Shop { Id = 2, Name = "Item 2", Price = 20.99m, Description = "Description for Item 2" },
            new Shop { Id = 3, Name = "Item 3", Price = 30.99m, Description = "Description for Item 3" }
        };

        public IActionResult Index()
        {
            return View(shops);
        }

        public IActionResult Details(int id)
        {
            var shop = shops.FirstOrDefault(s => s.Id == id);
            if (shop == null)
            {
                return NotFound();
            }
            return View(shop);
        }
    }
}
