
using ContractManagementSystem.Data;
using ContractManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContractManagementSystem.Controllers
{
    public class ContractsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContractsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Show all contracts
        public async Task<IActionResult> Index()
        {
            var contracts = await _context.Contracts
                .OrderBy(c => c.Title)
                .ToListAsync();

            return View(contracts);
        }

        // Show the create contract page
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Save a new contract
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Contract contract)
        {
            if (contract.EndDate < contract.StartDate)
            {
                ModelState.AddModelError(
                    "EndDate",
                    "End date must be after the start date."
                );
            }

            if (!ModelState.IsValid)
            {
                return View(contract);
            }

            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Contract created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Show one contract and its blocks
        public async Task<IActionResult> Details(int id)
        {
            var contract = await _context.Contracts
                .Include(c => c.ContractBlocks)
                    .ThenInclude(cb => cb.Block)
                        .ThenInclude(b => b!.Category)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (contract == null)
            {
                return NotFound();
            }

            ViewBag.Blocks = await _context.Blocks
                .Include(b => b.Category)
                .OrderBy(b => b.Title)
                .ToListAsync();

            return View(contract);
        }

        // Add a reusable block to a contract
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddBlock(
            int contractId,
            int blockId)
        {
            var contract = await _context.Contracts
                .FirstOrDefaultAsync(c => c.Id == contractId);

            if (contract == null)
            {
                return NotFound();
            }

            var block = await _context.Blocks
                .FirstOrDefaultAsync(b => b.Id == blockId);

            if (block == null)
            {
                TempData["ErrorMessage"] =
                    "The selected block could not be found.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = contractId }
                );
            }

            // Prevent adding the same block twice
            bool alreadyAdded = await _context.ContractBlocks
                .AnyAsync(cb =>
                    cb.ContractId == contractId &&
                    cb.BlockId == blockId);

            if (alreadyAdded)
            {
                TempData["ErrorMessage"] =
                    "This block has already been added to the contract.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = contractId }
                );
            }

            // Copy the reusable block content into the contract
            var contractBlock = new ContractBlock
            {
                ContractId = contractId,
                BlockId = blockId,
                Content = block.Content
            };

            _context.ContractBlocks.Add(contractBlock);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Block added to the contract successfully.";

            return RedirectToAction(
                nameof(Details),
                new { id = contractId }
            );
        }

        // Edit content only inside this contract
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditBlock(
            int id,
            string content)
        {
            var contractBlock = await _context.ContractBlocks
                .FirstOrDefaultAsync(cb => cb.Id == id);

            if (contractBlock == null)
            {
                return NotFound();
            }

            contractBlock.Content = content ?? string.Empty;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Content saved successfully.";

            return RedirectToAction(
                nameof(Details),
                new { id = contractBlock.ContractId }
            );
        }

        // Remove a block from a contract
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveBlock(int id)
        {
            var contractBlock = await _context.ContractBlocks
                .FirstOrDefaultAsync(cb => cb.Id == id);

            if (contractBlock == null)
            {
                return NotFound();
            }

            int contractId = contractBlock.ContractId;

            _context.ContractBlocks.Remove(contractBlock);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Block removed from the contract successfully.";

            return RedirectToAction(
                nameof(Details),
                new { id = contractId }
            );
        }
    }
}
