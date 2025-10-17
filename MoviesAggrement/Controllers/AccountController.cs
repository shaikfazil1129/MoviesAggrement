using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoviesAggrement.Data;

namespace MoviesAggrement.Controllers
{
    // AccountController.cs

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
        public async Task<IActionResult> Login(string userName)
        {
            var user = await _context.Users.Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Name == userName);

            if (user == null)
            {
                ModelState.AddModelError("", "User not found");
                return View();
            }

            // For simplicity, store UserId and Role in session
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserRole", user.Role.Name);

            // Redirect based on role
            if (user.Role.Name == "Analyst")
                return RedirectToAction("Index", "Dashboard", new { role = "Analyst" });
            else if (user.Role.Name == "Manager")
                return RedirectToAction("Index", "Dashboard", new { role = "Manager" });
            else if (user.Role.Name == "COE")
                return RedirectToAction("Index", "Dashboard", new { role = "COE" });

            // Default redirect
            return RedirectToAction("Index", "Dashboard");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }

}
