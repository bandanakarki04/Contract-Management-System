
using ContractManagementSystem.Data;
using ContractManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContractManagementSystem.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Show categories and their blocks
        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories
                .Include(c => c.Blocks)
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View(categories);
        }

        // Show the create category page
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Create and save a category
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            if (string.IsNullOrWhiteSpace(category.Name))
            {
                ModelState.AddModelError(
                    nameof(category.Name),
                    "Category name is required.");
            }
            else
            {
                category.Name = category.Name.Trim();

                bool alreadyExists = await _context.Categories
                    .AnyAsync(c => c.Name.ToLower() == category.Name.ToLower());

                if (alreadyExists)
                {
                    ModelState.AddModelError(
                        nameof(category.Name),
                        "This category already exists.");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(category);
            }

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Category created successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
