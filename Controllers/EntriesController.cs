using Emp_Web_App.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace Emp_Web_App.Controllers
{
    public class EntriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EntriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult TimesheetEntries()
        {
            var timesheets = _context.TimeSheets.ToList();
            return View(timesheets);
        }

        [HttpPost]
        public IActionResult FilterTimesheet(DateTime? fromDate, DateTime? toDate, string employeeName)
        {
            var timesheets = _context.TimeSheets.AsQueryable();

            if (fromDate.HasValue)
            {
                timesheets = timesheets.Where(t => t.Date >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                timesheets = timesheets.Where(t => t.Date <= toDate.Value);
            }

            if (!string.IsNullOrEmpty(employeeName))
            {
                timesheets = timesheets.Where(t => t.Name.Contains(employeeName));
            }

            return View("TimesheetEntries", timesheets.ToList());
        }
    }
}
