using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoviesAggrement.Data;
using MoviesAggrement.Models;

namespace MoviesAggrement.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (userId == null || userRole == null)
            {
                return RedirectToAction("Login", "Account");
            }

            IQueryable<Agreement> agreements = null;

            switch (userRole)
            {
                case "Analyst":
                    // Agreements assigned to this Analyst
                    agreements = _context.Agreements
                        .Include(a => a.AssignedUser)
                        .Where(a => a.AssignedTo == userId);
                    break;

                case "Manager":
                    // Agreements waiting for review
                    agreements = _context.Agreements
                        .Include(a => a.AssignedUser)
                        .Where(a => a.Status == AgreementStatus.Review);
                    break;

                case "COE":
                    // Agreements pending signoff, signed off, revoked
                    agreements = _context.Agreements
                        .Include(a => a.AssignedUser)
                        .Where(a => a.Status == AgreementStatus.SignOff
                                 || a.Status == AgreementStatus.ReadyToProcess
                                 || a.Status == AgreementStatus.Revoked);
                    break;

                default:
                    agreements = Enumerable.Empty<Agreement>().AsQueryable();
                    break;
            }

            var model = await agreements.ToListAsync();

            return View(model);
        }
    }
}
