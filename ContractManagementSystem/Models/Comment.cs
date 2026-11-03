using System;

namespace ContractManagementSystem.Models
{
    public class Comment
    {
        public int Id { get; set; }

        public int ContractId { get; set; }
        public Contract? Contract { get; set; }

        public int? BlockId { get; set; }

        public int AuthorId { get; set; }
        public User? Author { get; set; }

        public string Content { get; set; } = "";

        public bool IsInternalOnly { get; set; } = true;
        public bool IsClientVisible { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
