C#
using System;

namespace ContractManagementSystem.Models
{
    public enum ApprovalStatus
    {
        Pending,
        Approved,
        Rejected
    }

    public class Approval
    {
        public int Id { get; set; }

        public int ContractId { get; set; }
        public Contract? Contract { get; set; }

        public int ApproverId { get; set; }
        public User? Approver { get; set; }

        public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;

        public string? Remarks { get; set; }

        public DateTime ActionedAt { get; set; } = DateTime.UtcNow;
    }
}
