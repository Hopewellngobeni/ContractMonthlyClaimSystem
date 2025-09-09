using System.ComponentModel.DataAnnotations;

namespace ContractMonthlyClaimSystem.Models
{
    public class Claim
    {
        [Key]
        public int Id { get; set; }

        // General Claim Info
        [Required]
        public string? Title { get; set; }
        public string? Description { get; set; }

        [Required]
        public string? Role { get; set; }

        // Lecturer Fields
        public string? LecturerName { get; set; }
        public string? Module { get; set; }

        // Program Coordinator Fields
        public string? Department { get; set; }
        public string? ProgramName { get; set; }

        // Manager Fields
        public string? Division { get; set; }
        public string? ApprovalLevel { get; set; }

        // Work + Payment
        public int HoursWorked { get; set; }
        public decimal HourlyRate { get; set; }

        // Optional fixed amount (instead of hours x rate)
        public decimal? Amount { get; set; }

        // Claim Status (new field)
        public string Status { get; set; } = "Pending"; // Default is Pending

        // Auto-calculated Total
        public decimal TotalAmount
        {
            get
            {
                if (Amount.HasValue && Amount.Value > 0)
                {
                    return Amount.Value;
                }
                return HoursWorked * HourlyRate;
            }
        }
    }
}
