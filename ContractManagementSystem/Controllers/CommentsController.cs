using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ContractManagementSystem.Data;
using ContractManagementSystem.Models;
using System.Threading.Tasks;
using System.Linq;

namespace ContractManagementSystem.Controllers
{
    public class CommentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CommentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetByContract(int contractId, bool isClientUser = false)
        {
            var query = _context.Comments
                .Include(c => c.Author)
                .Where(c => c.ContractId == contractId);

            if (isClientUser)
            {
                query = query.Where(c => !c.IsInternalOnly && c.IsClientVisible);
            }

            var comments = await query.OrderBy(c => c.CreatedAt).ToListAsync();
            return Ok(comments);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Comment comment)
        {
            if (string.IsNullOrWhiteSpace(comment.Content))
            {
                return BadRequest("Comment content cannot be empty.");
            }

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            return Ok(comment);
        }
    }
