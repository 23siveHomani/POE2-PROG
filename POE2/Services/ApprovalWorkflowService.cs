using ContractMonthlyClaimSystem.Data;
using ContractMonthlyClaimSystem.Models;
using LecturerClaimsApp.Models;

namespace ContractMonthlyClaimSystem.Services
{
    public class ApprovalWorkflowService : IApprovalWorkflowService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;

        public ApprovalWorkflowService(ApplicationDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public async Task<ApprovalResult> ApproveClaim(Claim claim, string approvedBy)
        {
            var result = new ApprovalResult();

            // Check if claim meets approval criteria
            if (!await MeetsApprovalCriteria(claim))
            {
                result.IsSuccess = false;
                result.ErrorMessage = "Claim does not meet approval criteria.";
                return result;
            }

            try
            {
                claim.Status = ClaimStatus.Approved;
                claim.ApprovedBy = approvedBy;
                claim.ApprovedDate = DateTime.Now;

                _context.Update(claim);
                await _context.SaveChangesAsync();

                // Notify lecturer
                await NotifyLecturerOfApproval(claim);

                result.IsSuccess = true;
                result.UpdatedClaim = claim;
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        public async Task<ApprovalResult> RejectClaim(Claim claim, string rejectedBy, string reason)
        {
            var result = new ApprovalResult();

            try
            {
                claim.Status = ClaimStatus.Rejected;
                claim.ApprovedBy = rejectedBy;
                claim.ApprovedDate = DateTime.Now;

                _context.Update(claim);
                await _context.SaveChangesAsync();

                // Notify lecturer
                await NotifyLecturerOfRejection(claim, reason);

                result.IsSuccess = true;
                result.UpdatedClaim = claim;
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        public async Task<bool> MeetsApprovalCriteria(Claim claim)
        {
            // Check hours limit
            if (claim.HoursWorked > 200) return false;

            // Check rate limit
            if (claim.HourlyRate > 500) return false;

            // Check for duplicate claims
            var duplicateExists = await _context.Claims
                .AnyAsync(c => c.LecturerId == claim.LecturerId &&
                              c.Month.Month == claim.Month.Month &&
                              c.Month.Year == claim.Month.Year &&
                              c.Id != claim.Id &&
                              c.Status != ClaimStatus.Rejected);

            return !duplicateExists;
        }

        private async Task NotifyLecturerOfApproval(Claim claim)
        {
            var lecturer = await _context.Users.FindAsync(claim.LecturerId);
            if (lecturer != null)
            {
                var subject = "Claim Approved";
                var body = $"Your claim for {claim.Month:MMMM yyyy} has been approved. Amount: {claim.TotalAmount:C}";
                await _emailService.SendEmailAsync(lecturer.Email, subject, body);
            }
        }

        private async Task NotifyLecturerOfRejection(Claim claim, string reason)
        {
            var lecturer = await _context.Users.FindAsync(claim.LecturerId);
            if (lecturer != null)
            {
                var subject = "Claim Rejected";
                var body = $"Your claim for {claim.Month:MMMM yyyy} has been rejected. Reason: {reason}";
                await _emailService.SendEmailAsync(lecturer.Email, subject, body);
            }
        }
    }
}