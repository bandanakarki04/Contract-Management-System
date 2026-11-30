
namespace ContractManagementSystem.Models
{
    public class Contract
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public ICollection<ContractBlock> ContractBlocks { get; set; }
            = new List<ContractBlock>();

        public ICollection<ContractStakeholder> ContractStakeholders { get; set; }
            = new List<ContractStakeholder>();
    }
}
