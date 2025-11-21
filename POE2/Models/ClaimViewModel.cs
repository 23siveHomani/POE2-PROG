using System.ComponentModel.DataAnnotations;

namespace ContractMonthlyClaimSystem.ViewModels
{
    public class ClaimViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Month")]
        [DataType(DataType.Date)]
        public DateTime Month { get; set; }

        [Required]
        [Display(Name = "Hours Worked")]
        [Range(1, 200, ErrorMessage = "Hours worked must be between 1 and 200")]
        public decimal HoursWorked { get; set; }

        [Required]
        [Display(Name = "Hourly Rate")]
        [Range(0, 500, ErrorMessage = "Hourly rate must be between 0 and 500")]
        public decimal HourlyRate { get; set; }

        [Display(Name = "Total Amount")]
        public decimal TotalAmount { get; set; }

        [Display(Name = "Description")]
        [StringLength(500)]
        public string Description { get; set; }

        public string Status { get; set; }
    }
}