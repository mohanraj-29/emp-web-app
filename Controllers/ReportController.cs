using Emp_Web_App.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Emp_Web_App.Controllers
{
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GenerateReport()
        {
            ViewBag.Employees = new SelectList(_context.Users.Select(u => u.Username).Distinct().ToList());
            ViewBag.ReportFormats = new SelectList(new List<string> { "Excel", "PDF" });

            return View(new ReportViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> GenerateReport(ReportViewModel model)
        {
            var timeSheets = _context.TimeSheets.AsQueryable();

            if (!string.IsNullOrEmpty(model.EmployeeId))
            {
                timeSheets = timeSheets.Where(ts => ts.Name == model.EmployeeId);
            }

            if (model.FromDate != DateTime.MinValue && model.ToDate != DateTime.MinValue)
            {
                timeSheets = timeSheets.Where(ts => ts.Date >= model.FromDate && ts.Date <= model.ToDate);
            }

            var timeSheetList = await timeSheets.ToListAsync();

            if (model.ReportFormat == "Excel")
            {
                return GenerateExcelReport(timeSheetList);
            }

            return View();
        }

        private IActionResult GenerateExcelReport(List<TimeSheet> timeSheetList)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // Set the license context

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("TimeSheetReport");
                worksheet.Cells["A1"].Value = "Date";
                worksheet.Cells["B1"].Value = "Employee Name";
                worksheet.Cells["C1"].Value = "Hours Worked";
                worksheet.Cells["D1"].Value = "Project";
                worksheet.Cells["E1"].Value = "Task";
                worksheet.Cells["F1"].Value = "Remarks";

                // Make headers bold
                using (var range = worksheet.Cells["A1:F1"])
                {
                    range.Style.Font.Bold = true;
                }

                var row = 2;
                foreach (var timeSheet in timeSheetList)
                {
                    worksheet.Cells[row, 1].Value = timeSheet.Date.ToString("yyyy-MM-dd");
                    worksheet.Cells[row, 2].Value = timeSheet.Name;
                    worksheet.Cells[row, 3].Value = timeSheet.Hours;
                    worksheet.Cells[row, 4].Value = timeSheet.Project;
                    worksheet.Cells[row, 5].Value = timeSheet.Task;
                    worksheet.Cells[row, 6].Value = timeSheet.Remarks;
                    row++;
                }

                var stream = new MemoryStream(package.GetAsByteArray());

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "TimeSheetReport.xlsx");
            }
        }
    }
}
