namespace ContractManagementSystem.Models
{
    public class Category
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public ICollection<Block> Blocks { get; set; }
            = new List<Block>();
    }
}