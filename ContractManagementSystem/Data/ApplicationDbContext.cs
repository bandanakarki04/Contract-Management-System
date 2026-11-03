using Microsoft.EntityFrameworkCore;
using ContractManagementSystem.Models;

namespace ContractManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Role> Roles { get; set; }

        public DbSet<Contract> Contracts { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Approval> Approvals { get; set; }
    }
}
