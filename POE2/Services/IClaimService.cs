using ContractMonthlyClaimSystem.Models;

namespace ContractMonthlyClaimSystem.Services
{
    public interface IClaimService
    {
        Task<ServiceResult> ValidateClaim(Claim claim);
        Task<ServiceResult> NotifyCoordinator(Claim claim);
        Task<decimal> CalculateTotalAmount(decimal hoursWorked, decimal hourlyRate);
    }

    public class ServiceResult
    {
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; }
    }
}