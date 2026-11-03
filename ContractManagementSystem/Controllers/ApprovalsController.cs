using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ContractManagementSystem.Data;
using ContractManagementSystem.Models;

namespace ContractManagementSystem.Controllers
{
    public class ApprovalsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ApprovalsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> SubmitApproval([FromBody] Approval approval)
        {
            var existing = await _context.Approvals
                .FirstOrDefaultAsync(a => a.ContractId == approval.ContractId && a.ApproverId == approval.ApproverId);

            if (existing != null)
            {
                existing.Status = approval.Status;
                existing.Remarks = approval.Remarks;
                existing.ActionedAt = System.DateTime.UtcNow;
                _context.Approvals.Update(existing);
            }
            else
            {
                _context.Approvals.Add(approval);
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Updated successfully" });
        }

        [HttpGet]
        public async Task<IActionResult> CanProceedToExternalReview(int contractId)
        {
            var list = await _context.Approvals
                .Where(a => a.ContractId == contractId)
                .ToListAsync();

            bool hasRejected = list.Any(a => a.Status == ApprovalStatus.Rejected);
            bool allApproved = list.Count > 0 && list.All(a => a.Status == ApprovalStatus.Approved);

            bool ready = allApproved && !hasRejected;

            return Ok(new
            {
                contractId = contractId,
                isReady = ready,
                total = list.Count
            });
        }
    }
}
