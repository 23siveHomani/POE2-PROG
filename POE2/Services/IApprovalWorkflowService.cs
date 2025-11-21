using ContractMonthlyClaimSystem.Models;

namespace ContractMonthlyClaimSystem.Services
{
    public interface IApprovalWorkflowService
    {
        Task<ApprovalResult> ApproveClaim(Claim claim, string approvedBy);
        Task<ApprovalResult> RejectClaim(Claim claim, string rejectedBy, string reason);
        Task<bool> MeetsApprovalCriteria(Claim claim);
    }

    public class ApprovalResult
    {
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; }
        public Claim UpdatedClaim { get; set; }
    }
}