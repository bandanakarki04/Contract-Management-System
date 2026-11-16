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

        // View all users
        public IActionResult Index()
        {
            var users = _context.Users
                .Include(u => u.Role)
                .ToList();

            return View(users);
        }

        // Create user (GET)
        public IActionResult Create()
        {
            ViewBag.Roles = _context.Roles.ToList();
            return View();
        }

        // Create user (POST)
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

        // Edit user (GET)
        public IActionResult Edit(int id)
        {
            var user = _context.Users.Find(id);

            if (user == null)
                return NotFound();

            ViewBag.Roles = _context.Roles.ToList();

            return View(user);
        }

        // Edit user (POST)
        [HttpPost]
        public IActionResult Edit(User user)
        {
            if (ModelState.IsValid)
            {
                _context.Users.Update(user);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Roles = _context.Roles.ToList();

            return View(user);
        }

        // Delete user (GET)
        public IActionResult Delete(int id)
        {
            var user = _context.Users.Find(id);

            if (user == null)
                return NotFound();

            return View(user);
        }

        // Delete user (POST)
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var user = _context.Users.Find(id);

            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }

        // Create default roles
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

        // View roles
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