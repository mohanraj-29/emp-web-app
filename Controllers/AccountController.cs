using Emp_Web_App.Helpers;
using Emp_Web_App.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace Emp_Web_App.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _context.Users.SingleOrDefault(u => u.Username == model.Username);

                if (user != null)
                {
                    if (PasswordHelper.VerifyPassword(model.Password, user.PasswordHash))
                    {
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Invalid login attempt.");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Invalid login attempt.");
                }
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult ResetPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ResetPassword(ResetPasswordModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _context.Users.SingleOrDefault(u => u.Username == model.Username);

                if (user != null)
                {
                    if (PasswordHelper.VerifyPassword(model.CurrentPassword, user.PasswordHash))
                    {
                        user.PasswordHash = PasswordHelper.HashPassword(model.NewPassword);
                        _context.SaveChanges();
                        TempData["Message"] = "Password reset successfully.";
                        ModelState.Clear(); // Clear the form fields
                    }
                    else
                    {
                        ModelState.AddModelError("CurrentPassword", "Invalid current password.");
                    }

                    if (model.NewPassword != model.ConfirmNewPassword)
                    {
                        ModelState.AddModelError("ConfirmNewPassword", "The new password and confirmation password do not match.");
                    }
                }
                else
                {
                    ModelState.AddModelError("Username", "Invalid username.");
                }
            }
            return View(model);
        }
    }
}
