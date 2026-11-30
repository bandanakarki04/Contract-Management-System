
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

        // Load internal users for stakeholder selection
        private async Task LoadInternalUsers()
        {
            ViewBag.InternalUsers = await _context.Users
                .Include(u => u.Role)
                .Where(u => u.Role != null &&
                            u.Role.RoleName == "Internal User")
                .OrderBy(u => u.Name)
                .ToListAsync();
        }

        // Show the create contract page
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadInternalUsers();

            return View();
        }

        // Save a new contract and its stakeholders
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            Contract contract,
            List<int> stakeholderIds)
        {
            if (contract.EndDate < contract.StartDate)
            {
                ModelState.AddModelError(
                    "EndDate",
                    "End date must be after the start date."
                );
            }

            // Check that selected users are internal users
            var internalUserIds = await _context.Users
                .Include(u => u.Role)
                .Where(u => u.Role != null &&
                            u.Role.RoleName == "Internal User")
                .Select(u => u.Id)
                .ToListAsync();

            if (stakeholderIds != null)
            {
                foreach (var userId in stakeholderIds)
                {
                    if (!internalUserIds.Contains(userId))
                    {
                        ModelState.AddModelError(
                            "",
                            "One or more selected stakeholders are invalid."
                        );
                        break;
                    }
                }
            }

            if (!ModelState.IsValid)
            {
                await LoadInternalUsers();
                return View(contract);
            }

            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync();

            // Save selected stakeholders
            if (stakeholderIds != null)
            {
                foreach (var userId in stakeholderIds.Distinct())
                {
                    var stakeholder = new ContractStakeholder
                    {
                        ContractId = contract.Id,
                        UserId = userId
                    };

                    _context.ContractStakeholders.Add(stakeholder);
                }

                await _context.SaveChangesAsync();
            }

            TempData["SuccessMessage"] =
                "Contract created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Show one contract, its blocks and its stakeholders
        public async Task<IActionResult> Details(int id)
        {
            var contract = await _context.Contracts
                .Include(c => c.ContractBlocks)
                    .ThenInclude(cb => cb.Block)
                        .ThenInclude(b => b!.Category)
                .Include(c => c.ContractStakeholders)
                    .ThenInclude(cs => cs.User)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (contract == null)
            {
                return NotFound();
            }

            ViewBag.Blocks = await _context.Blocks
                .Include(b => b.Category)
                .OrderBy(b => b.Title)
                .ToListAsync();

            // Load users for adding new stakeholders
            await LoadInternalUsers();

            return View(contract);
        }

        // Add an internal user as a stakeholder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddStakeholder(
            int contractId,
            int userId)
        {
            var contract = await _context.Contracts
                .FirstOrDefaultAsync(c => c.Id == contractId);

            if (contract == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u =>
                    u.Id == userId &&
                    u.Role != null &&
                    u.Role.RoleName == "Internal User");

            if (user == null)
            {
                TempData["ErrorMessage"] =
                    "The selected internal user could not be found.";
            }
            else
            {
                bool alreadyAdded = await _context.ContractStakeholders
                    .AnyAsync(cs =>
                        cs.ContractId == contractId &&
                        cs.UserId == userId);

                if (alreadyAdded)
                {
                    TempData["ErrorMessage"] =
                        "This user is already a stakeholder.";
                }
                else
                {
                    var stakeholder = new ContractStakeholder
                    {
                        ContractId = contractId,
                        UserId = userId
                    };

                    _context.ContractStakeholders.Add(stakeholder);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] =
                        "Stakeholder added successfully.";
                }
            }

            return RedirectToAction(
                nameof(Details),
                new { id = contractId }
            );
        }

        // Remove a stakeholder from a contract
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveStakeholder(
            int id,
            int contractId)
        {
            var stakeholder = await _context.ContractStakeholders
                .FirstOrDefaultAsync(cs =>
                    cs.Id == id &&
                    cs.ContractId == contractId);

            if (stakeholder == null)
            {
                return NotFound();
            }

            _context.ContractStakeholders.Remove(stakeholder);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Stakeholder removed successfully.";

            return RedirectToAction(
                nameof(Details),
                new { id = contractId }
            );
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

            // Copy reusable block content into the contract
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
