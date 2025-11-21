using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace ContractMonthlyClaimSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public string Department { get; set; }
        public string Position { get; set; }
        public DateTime DateJoined { get; set; }

        // Navigation properties
        public virtual ICollection<Claim> Claims { get; set; }
    }
}