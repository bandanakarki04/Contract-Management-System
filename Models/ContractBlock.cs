namespace ContractManagementSystem.Models
{
    public class ContractBlock
    {
        public int Id { get; set; }

        public int ContractId { get; set; }
        public Contract? Contract { get; set; }

        public int BlockId { get; set; }
        public Block? Block { get; set; }

        public string Content { get; set; } = string.Empty;
    }
}