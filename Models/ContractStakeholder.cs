
namespace ContractManagementSystem.Models
{
    public class ContractStakeholder
    {
        public int Id { get; set; }

        public int ContractId { get; set; }

        public Contract? Contract { get; set; }

        public int UserId { get; set; }

        public User? User { get; set; }
    }
}
