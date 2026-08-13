using Microsoft.AspNetCore.Mvc;

namespace lesson1.Controllers
{
    public class StudentController : Controller
    {
        private readonly List<Models.Student> students = 
            [
                new Models.Student { Id = 1, Name = "Alice", Age = 20, Group = "A" },
                new Models.Student { Id = 2, Name = "Bob", Age = 22, Group = "B" },
                new Models.Student { Id = 3, Name = "Charlie", Age = 21, Group = "A" }
            ];

        public IActionResult Index() { 

            return View(students); 
        }

        public IActionResult Details(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }
    }
}
