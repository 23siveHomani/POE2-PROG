using System;
using System.ComponentModel.DataAnnotations;

namespace LecturerClaimsApp.Models
{
    public class Claim
    {
        public int Id { get; set; }

        [Required]
        public string LecturerName { get; set; }

        [Range(1, 200)]
        public double HoursWorked { get; set; }

        [Range(100, 2000)]
        public decimal HourlyRate { get; set; }

        public string? Notes { get; set; }
        public string? SupportingFilePath { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime DateSubmitted { get; set; } = DateTime.Now;
    }
}
