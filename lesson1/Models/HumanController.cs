using Microsoft.AspNetCore.Mvc;

namespace lesson1.Models
{
    public class HumanController : Controller
    {
        private readonly Human human = new Human
        {
            Name = "Stas",
            Surname = "Naidyuk",
            Age = 15,
            Gender = "Male"
        };
        public IActionResult Index()
        {
            return View(human);
        }
    }
}
