using LecturerClaimsApp.Models;
using Xunit;

namespace LecturerClaimsApp.Tests
{
    public class ClaimTests
    {
        [Fact]
        public void Calculate_TotalClaimValue()
        {
            var claim = new Claim { HoursWorked = 10, HourlyRate = 200 };
            var total = claim.HoursWorked * (double)claim.HourlyRate;
            Assert.Equal(2000, total);
        }
    }
}
