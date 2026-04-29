using LiquorShop.Controllers.DAL.Context;
using LiquorShop.Models;
using Microsoft.AspNetCore.Mvc;

namespace LiquorShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            Product product = new Product()
            {
                Name = "Viski",
                Brand = "Alchocol",
                Price = 100
            };
            Product product1 = new Product()
            {
                Name = "Latte",
                Brand = "Kofe",
                Price = 10
            };
            Product product2 = new Product()
            {
                Name = "Cola",
                Brand = "Qazli icki",
                Price = 1
            };
            Product product3 = new Product()
            {
                Name = "Merci",
                Brand = "Sup",
                Price = 5
            };
            return View();
        }
    }
}
