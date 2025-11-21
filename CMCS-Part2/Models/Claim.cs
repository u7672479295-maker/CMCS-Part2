using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMCS_Part2.Models
{
    public class Claim
    {
        public int ClaimID { get; set; }
        public int LecturerID { get; set; }
        public decimal HoursWorked { get; set; }
        public decimal HourlyRate { get; set; }
        public string Notes { get; set; } = string.Empty;
        public string DocumentPath { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public DateTime ClaimDate { get; set; } = DateTime.Now;

        public decimal TotalAmount => HoursWorked * HourlyRate;
    }
}

