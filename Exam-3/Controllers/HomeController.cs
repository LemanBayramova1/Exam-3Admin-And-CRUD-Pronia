using Exam_3.DAL;
using Exam_3.Models;
using Microsoft.AspNetCore.Mvc;

namespace Exam_3.Controllers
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
        List<Product> products = _context.Products.ToList();
        return View(products);
        }
    }
}
