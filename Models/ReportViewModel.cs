using System;

namespace Emp_Web_App.Models
{
    public class ReportViewModel
    {
        public string EmployeeId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string ReportFormat { get; set; }
    }
}
