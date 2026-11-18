
using Microsoft.EntityFrameworkCore;
using ContractManagementSystem.Models;

namespace ContractManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Role> Roles { get; set; }

        public DbSet<Contract> Contracts { get; set; }

        public DbSet<Block> Blocks { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<ContractBlock> ContractBlocks { get; set; }
        public DbSet<ContractStakeholder> ContractStakeholders { get; set; }
    }
}
