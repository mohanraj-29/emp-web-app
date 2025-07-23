using Emp_Web_App.Helpers;
using Emp_Web_App.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace Emp_Web_App.Controllers
{
    public class LoginController : Controller
    {
        private readonly ILogger<LoginController> _logger;
        private readonly UserService _userService;

        public LoginController(ILogger<LoginController> logger, UserService userService)
        {
            _logger = logger;
            _userService = userService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(LoginModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userService.GetUserByUsernameAsync(model.Username);

                if (user == null)
                {
                    ViewData["ErrorMessage"] = "Invalid username";
                    return View(model);
                }

                if (!PasswordHelper.VerifyPassword(model.Password, user.PasswordHash))
                {
                    ViewData["ErrorMessage"] = "Invalid password";
                    return View(model);
                }

                bool isValidLoginType = await _userService.ValidateUserLoginTypeAsync(model.Username, model.LoginType);
                if (!isValidLoginType)
                {
                    ViewData["ErrorMessage"] = $"User does not belong to {model.LoginType} login";
                    return View(model);
                }

                if (model.LoginType == "Manager")
                {
                    return RedirectToAction("ManagerHome", "Home");
                }
                else if (model.LoginType == "Employee")
                {
                    return RedirectToAction("EmployeeHome", "Home");
                }
            }

            return View(model);
        }

        [HttpPost]
        public IActionResult Logout()
        {
            return RedirectToAction("Index");
        }
    }
}
