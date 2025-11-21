using ContractMonthlyClaimSystem.Data;
using ContractMonthlyClaimSystem.Models;
using LecturerClaimsApp.Models;

namespace ContractMonthlyClaimSystem.Services
{
    public class ClaimService : IClaimService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;

        public ClaimService(ApplicationDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public async Task<ServiceResult> ValidateClaim(Claim claim)
        {
            var result = new ServiceResult { IsSuccess = true };

            // Validate hours worked
            if (claim.HoursWorked > 200)
            {
                result.IsSuccess = false;
                result.ErrorMessage = "Hours worked cannot exceed 200 hours per month.";
                return result;
            }

            // Validate hourly rate
            if (claim.HourlyRate > 500)
            {
                result.IsSuccess = false;
                result.ErrorMessage = "Hourly rate cannot exceed $500.";
                return result;
            }

            // Check for duplicate claims for same month
            var existingClaim = await _context.Claims
                .FirstOrDefaultAsync(c => c.LecturerId == claim.LecturerId &&
                                         c.Month.Month == claim.Month.Month &&
                                         c.Month.Year == claim.Month.Year);

            if (existingClaim != null && existingClaim.Id != claim.Id)
            {
                result.IsSuccess = false;
                result.ErrorMessage = "A claim for this month already exists.";
                return result;
            }

            return result;
        }

        public async Task<ServiceResult> NotifyCoordinator(Claim claim)
        {
            try
            {
                // Get coordinator emails
                var coordinators = await _context.Users
                    .Where(u => u.Position == "ProgrammeCoordinator")
                    .Select(u => u.Email)
                    .ToListAsync();

                var subject = $"New Claim Submitted - {claim.LecturerName}";
                var body = $"A new claim has been submitted by {claim.LecturerName} for {claim.Month:MMMM yyyy}. " +
                          $"Amount: {claim.TotalAmount:C}. Please review in the system.";

                foreach (var email in coordinators)
                {
                    await _emailService.SendEmailAsync(email, subject, body);
                }

                return new ServiceResult { IsSuccess = true };
            }
            catch (Exception ex)
            {
                return new ServiceResult { IsSuccess = false, ErrorMessage = ex.Message };
            }
        }

        public async Task<decimal> CalculateTotalAmount(decimal hoursWorked, decimal hourlyRate)
        {
            return hoursWorked * hourlyRate;
        }
    }
}