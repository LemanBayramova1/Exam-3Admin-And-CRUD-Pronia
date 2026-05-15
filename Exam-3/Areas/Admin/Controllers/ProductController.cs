using Exam_3.Areas.Admin.ViewModels.Product;
using Exam_3.DAL;
using Exam_3.Migrations;
using Exam_3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Exam_3.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            List<Product> products = await _context.Products
                .Include(p => p.Categories)
                .Include(p => p.Tags)
                .Include(p => p.Reviews)
                .ToListAsync();
            return View(products);
        }


        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.Tags = await _context.Tags.ToListAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateProductVm productVM)
        {
            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.Tags = await _context.Tags.ToListAsync();
            Product product = new Product()
            {
                Title = productVM.Title,
                Description = productVM.Description,
                Price = productVM.Price,
                SKU = productVM.SKU.ToUpper().Trim(),
            };

            if (productVM.CategoryIds is not null)
            {
                product.Categories = await _context.Categories
                    .Where(c => productVM.CategoryIds.Contains(c.Id))
                    .ToListAsync();
            }
            if (productVM.TagIds is not null)
            {
                product.Tags = await _context.Tags.Where(t => productVM.TagIds.Contains(t.Id)).ToListAsync();
            }

            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            Product product = await _context.Products.FindAsync(id);
            product.IsDeleted = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int id)
        {
            Product product = await _context.Products.FindAsync(id);
            product.IsDeleted = false;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int id)
        {
            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.Tags = await _context.Tags.ToListAsync();

            Product product = await _context.Products
                .Include(p => p.Categories)
                .Include(p => p.Tags)
                .Include(p => p.Reviews)
                .FirstOrDefaultAsync(p => p.Id == id);

            UpdateProductVm productVM = new UpdateProductVm()
            {
                Id = product.Id,
                Title = product.Title,
                Price = product.Price,
                Description = product.Description,

                CategoryIds = product.Categories
                    .Select(c => c.Id)
                    .ToList(),

                TagIds = product.Tags
                    .Select(t => t.Id)
                    .ToList()
            };

            return View(productVM);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateProductVm productVM)
        {
            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.Tags = await _context.Tags.ToListAsync();
            //if (!ModelState.IsValid)
            //{
            //    return View(productVM);
            //}
            Product product = await _context.Products
                .Include(p => p.Categories)
                .Include(p => p.Tags)
                .FirstOrDefaultAsync(p => p.Id == productVM.Id);

            product.Title = productVM.Title;
            product.Description = productVM.Description;
            product.Price = productVM.Price;

            if (productVM.CategoryIds is not null)
            {
                product.Categories = await _context.Categories
                    .Where(c => productVM.CategoryIds.Contains(c.Id))
                    .ToListAsync();
            }

            if (productVM.TagIds is not null)
            {
                product.Tags = await _context.Tags
                    .Where(t => productVM.TagIds.Contains(t.Id))
                    .ToListAsync();
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

    }
}
