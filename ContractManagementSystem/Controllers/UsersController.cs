using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ContractManagementSystem.Data;
using ContractManagementSystem.Models;

namespace ContractManagementSystem.Controllers
{
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var users = _context.Users
                .Include(u => u.Role)
                .ToList();

            return View(users);
        }

        public IActionResult Create()
        {
            ViewBag.Roles = _context.Roles.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(User user)
        {
            if (ModelState.IsValid)
            {
                _context.Users.Add(user);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Roles = _context.Roles.ToList();
            return View(user);
        }

        public IActionResult CreateRole()
        {
            if (!_context.Roles.Any(r => r.RoleName == "Admin"))
                _context.Roles.Add(new Role { RoleName = "Admin" });

            if (!_context.Roles.Any(r => r.RoleName == "Internal User"))
                _context.Roles.Add(new Role { RoleName = "Internal User" });

            if (!_context.Roles.Any(r => r.RoleName == "External User"))
                _context.Roles.Add(new Role { RoleName = "External User" });

            _context.SaveChanges();

            return Content("Roles Created");
        }

        public IActionResult ViewRoles()
        {
            var roles = _context.Roles.ToList();

            string result = "";

            foreach (var role in roles)
            {
                result += $"{role.Id} - {role.RoleName}<br>";
            }

            return Content(result, "text/html");
        }
    }
}