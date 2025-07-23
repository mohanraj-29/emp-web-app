using Emp_Web_App.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Emp_Web_App.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult EmployeeHome()
        {
            var timeSheets = _context.TimeSheets.ToList();
            return View(timeSheets);
        }

        public IActionResult ManagerHome()
        {
            return View();
        }

        [HttpGet]
        public IActionResult AddTimeSheet()
        {
            ViewBag.Projects = _context.CodeMaster
                .Where(p => p.Code_Type_PK == "PROJ")
                .Select(p => new SelectListItem
                {
                    Value = p.Code_Desc,
                    Text = p.Code_Desc
                })
                .ToList();

            ViewBag.Tasks = _context.CodeMaster
                .Where(p => p.Code_Type_PK == "TASK")
                .Select(p => new SelectListItem
                {
                    Value = p.Code_Desc,
                    Text = p.Code_Desc
                })
                .ToList();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddTimeSheet(TimeSheet timeSheet)
        {
            if (ModelState.IsValid)
            {
                _context.TimeSheets.Add(timeSheet);
                await _context.SaveChangesAsync();
                return RedirectToAction("EmployeeHome");
            }

            // Repopulate the dropdown lists in case of an error
            ViewBag.Projects = _context.CodeMaster
                .Where(p => p.Code_Type_PK == "PROJ")
                .Select(p => new SelectListItem
                {
                    Value = p.Code_Desc,
                    Text = p.Code_Desc
                })
                .ToList();

            ViewBag.Tasks = _context.CodeMaster
                .Where(p => p.Code_Type_PK == "TASK")
                .Select(p => new SelectListItem
                {
                    Value = p.Code_Desc,
                    Text = p.Code_Desc
                })
                .ToList();

            return View(timeSheet);
        }

        [HttpGet]
        public IActionResult Search(DateTime fromDate, DateTime toDate)
        {
            var filteredTimeSheets = _context.TimeSheets
                .Where(ts => ts.Date >= fromDate && ts.Date <= toDate)
                .ToList();
            return View("EmployeeHome", filteredTimeSheets);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateTimeSheet([FromBody] TimeSheet timeSheet)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors)
                                              .Select(e => e.ErrorMessage);
                _logger.LogError("Model state is invalid: " + string.Join(", ", errors));
                return BadRequest(ModelState);
            }

            var existingTimeSheet = await _context.TimeSheets.FindAsync(timeSheet.Id);
            if (existingTimeSheet == null)
            {
                return NotFound();
            }

            existingTimeSheet.Name = timeSheet.Name;
            existingTimeSheet.Date = timeSheet.Date;
            existingTimeSheet.Project = timeSheet.Project;
            existingTimeSheet.Hours = timeSheet.Hours;
            existingTimeSheet.Remarks = timeSheet.Remarks;
            existingTimeSheet.Task = timeSheet.Task;

            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var timeSheet = _context.TimeSheets.FirstOrDefault(ts => ts.Id == id);
            if (timeSheet == null)
            {
                return NotFound();
            }
            return View(timeSheet);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var timeSheet = _context.TimeSheets.FirstOrDefault(ts => ts.Id == id);
            if (timeSheet == null)
            {
                return NotFound();
            }

            ViewBag.Projects = _context.CodeMaster
                .Where(p => p.Code_Type_PK == "PROJ")
                .Select(p => new SelectListItem
                {
                    Value = p.Code_Desc,
                    Text = p.Code_Desc
                })
                .ToList();

            ViewBag.Tasks = _context.CodeMaster
                .Where(p => p.Code_Type_PK == "TASK")
                .Select(p => new SelectListItem
                {
                    Value = p.Code_Desc,
                    Text = p.Code_Desc
                })
                .ToList();

            return View(timeSheet);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(TimeSheet timeSheet)
        {
            if (!ModelState.IsValid)
            {
                return View(timeSheet);
            }

            var existingTimeSheet = _context.TimeSheets.FirstOrDefault(ts => ts.Id == timeSheet.Id);
            if (existingTimeSheet == null)
            {
                return NotFound();
            }

            existingTimeSheet.Name = timeSheet.Name;
            existingTimeSheet.Date = timeSheet.Date;
            existingTimeSheet.Project = timeSheet.Project;
            existingTimeSheet.Hours = timeSheet.Hours;
            existingTimeSheet.Remarks = timeSheet.Remarks;
            existingTimeSheet.Task = timeSheet.Task;

            await _context.SaveChangesAsync();

            return RedirectToAction("EmployeeHome");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var timeSheet = _context.TimeSheets.FirstOrDefault(ts => ts.Id == id);
            if (timeSheet == null)
            {
                return NotFound();
            }
            return View(timeSheet);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var timeSheet = _context.TimeSheets.FirstOrDefault(ts => ts.Id == id);
            if (timeSheet == null)
            {
                return NotFound();
            }

            _context.TimeSheets.Remove(timeSheet);
            await _context.SaveChangesAsync();
            return RedirectToAction("EmployeeHome");
        }
    }
}
