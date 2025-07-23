using Emp_Web_App.Helpers;
using Emp_Web_App.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using System.Threading.Tasks;

namespace Emp_Web_App.Controllers
{
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult AddUser()
        {
            // Populate ViewBag with projects and user roles from Code_Master table
            ViewBag.Projects = _context.CodeMaster.Where(cm => cm.Code_Type_PK == "PROJ")
                                                   .Select(cm => new SelectListItem
                                                   {
                                                       Value = cm.Code_Desc.ToString(),
                                                       Text = cm.Code_Desc
                                                   }).ToList();

            ViewBag.UserRoles = _context.CodeMaster.Where(cm => cm.Code_Type_PK == "USR")
                                                    .Select(cm => new SelectListItem
                                                    {
                                                        Value = cm.Code_Desc.ToString(),
                                                        Text = cm.Code_Desc
                                                    }).ToList();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddUser(User user)
        {
            user.PasswordHash = PasswordHelper.HashPassword(user.Username); // Hash the username as the initial password
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return RedirectToAction("ListUsers"); // Redirect to ListUsers
        }

        [HttpGet]
        public IActionResult ListUsers(string searchTerm, string searchType)
        {
            var users = _context.Users.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                if (searchType == "EmpId")
                {
                    users = users.Where(u => u.EmpId.Contains(searchTerm));
                }
                else if (searchType == "Username")
                {
                    users = users.Where(u => u.Username.Contains(searchTerm));
                }
            }

            return View(users.ToList());
        }

        [HttpGet]
        public IActionResult EditUser(int id)
        {
            // Populate ViewBag with projects and user roles from Code_Master table
            ViewBag.Projects = _context.CodeMaster.Where(cm => cm.Code_Type_PK == "PROJ")
                                                   .Select(cm => new SelectListItem
                                                   {
                                                       Value = cm.Code_Desc.ToString(),
                                                       Text = cm.Code_Desc
                                                   }).ToList();

            ViewBag.UserRoles = _context.CodeMaster.Where(cm => cm.Code_Type_PK == "USR")
                                                    .Select(cm => new SelectListItem
                                                    {
                                                        Value = cm.Code_Desc.ToString(),
                                                        Text = cm.Code_Desc
                                                    }).ToList();

            var user = _context.Users.Find(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> EditUser(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return RedirectToAction("ListUsers");
        }

        [HttpGet]
        public IActionResult DeleteUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        [HttpPost, ActionName("DeleteUser")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null)
            {
                return NotFound();
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return RedirectToAction("ListUsers");
        }

        [HttpGet]
        public IActionResult ViewUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _context.Users.FirstOrDefault(u => u.Username == User.Identity.Name);
                if (user == null)
                {
                    return NotFound();
                }

                if (PasswordHelper.VerifyPassword(model.CurrentPassword, user.PasswordHash))
                {
                    user.PasswordHash = PasswordHelper.HashPassword(model.NewPassword);
                    _context.Users.Update(user);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("EmployeeHome", "Home");
                }

                ModelState.AddModelError("", "Current password is incorrect.");
            }

            return View(model);
        }
    }
}
