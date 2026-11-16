
using ContractManagementSystem.Data;
using ContractManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContractManagementSystem.Controllers
{
    public class BlocksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BlocksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Show all blocks and their categories
        public async Task<IActionResult> Index()
        {
            var blocks = await _context.Blocks
                .Include(b => b.Category)
                .OrderBy(b => b.Title)
                .ToListAsync();

            return View(blocks);
        }

        // Show the create page
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCategories();
            return View();
        }

        // Create and save a new block
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Block block)
        {
            await ValidateBlock(block);

            if (!ModelState.IsValid)
            {
                await LoadCategories();
                return View(block);
            }

            _context.Blocks.Add(block);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Block created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Show the edit page
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var block = await _context.Blocks
                .FirstOrDefaultAsync(b => b.Id == id);

            if (block == null)
            {
                return NotFound();
            }

            await LoadCategories();
            return View(block);
        }

        // Edit and save an existing block
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Block block)
        {
            if (id != block.Id)
            {
                return BadRequest();
            }

            var existingBlock = await _context.Blocks
                .FirstOrDefaultAsync(b => b.Id == id);

            if (existingBlock == null)
            {
                return NotFound();
            }

            await ValidateBlock(block);

            if (!ModelState.IsValid)
            {
                await LoadCategories();
                return View(block);
            }

            existingBlock.Title = block.Title;
            existingBlock.Content = block.Content;
            existingBlock.CategoryId = block.CategoryId;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Block updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Show a copy of the selected block
        [HttpGet]
        public async Task<IActionResult> Copy(int id)
        {
            var originalBlock = await _context.Blocks
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == id);

            if (originalBlock == null)
            {
                return NotFound();
            }

            var copiedBlock = new Block
            {
                Title = "Copy of " + originalBlock.Title,
                Content = originalBlock.Content,
                CategoryId = originalBlock.CategoryId
            };

            await LoadCategories();
            return View(copiedBlock);
        }

        // Save a separate copy without changing the original
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Copy(Block block)
        {
            await ValidateBlock(block);

            if (!ModelState.IsValid)
            {
                await LoadCategories();
                return View(block);
            }

            // Make sure the copy gets a new database ID
            block.Id = 0;

            _context.Blocks.Add(block);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Block copied successfully. The original block was not changed.";

            return RedirectToAction(nameof(Index));
        }

        // Show the delete confirmation page
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var block = await _context.Blocks
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (block == null)
            {
                return NotFound();
            }

            return View(block);
        }

        // Delete a block if it is not used by a contract
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var block = await _context.Blocks
                .FirstOrDefaultAsync(b => b.Id == id);

            if (block == null)
            {
                return NotFound();
            }

            bool isUsed = await _context.ContractBlocks
                .AnyAsync(cb => cb.BlockId == id);

            if (isUsed)
            {
                TempData["ErrorMessage"] =
                    "This block cannot be deleted because it is used in a contract.";

                return RedirectToAction(nameof(Index));
            }

            _context.Blocks.Remove(block);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Block deleted successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Load categories for the dropdown
        private async Task LoadCategories()
        {
            ViewBag.Categories = await _context.Categories
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        // Check the block details and selected category
        private async Task ValidateBlock(Block block)
        {
            if (string.IsNullOrWhiteSpace(block.Title))
            {
                ModelState.AddModelError(
                    nameof(block.Title),
                    "Block title is required.");
            }

            if (string.IsNullOrWhiteSpace(block.Content))
            {
                ModelState.AddModelError(
                    nameof(block.Content),
                    "Block content is required.");
            }

            bool categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == block.CategoryId);

            if (!categoryExists)
            {
                ModelState.AddModelError(
                    nameof(block.CategoryId),
                    "Please select a valid category.");
            }
        }
    }
}
