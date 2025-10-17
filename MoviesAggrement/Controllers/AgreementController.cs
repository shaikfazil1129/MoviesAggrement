using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoviesAggrement.Data;
using MoviesAggrement.Models;

namespace MoviesAggrement.Controllers
{
    public class AgreementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AgreementController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Agreement/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Agreement/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Agreement agreement)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                agreement.Status = AgreementStatus.SetUp;
                agreement.AssignedTo = userId.Value;
                agreement.CreatedDate = DateTime.Now;

                _context.Agreements.Add(agreement);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index", "Dashboard");
            }
            return View(agreement);
        }

        // POST: Agreement/SubmitForReview/5
        [HttpPost]
        public async Task<IActionResult> SubmitForReview(int id)
        {
            var agreement = await _context.Agreements.FindAsync(id);
            if (agreement == null) return NotFound();

            agreement.Status = AgreementStatus.Review;

            var manager = await _context.Users.Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Role.Name == "Manager");

            if (manager != null)
                agreement.AssignedTo = manager.Id;

            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Dashboard");
        }

        // POST: Agreement/ApproveReview/5
        [HttpPost]
        public async Task<IActionResult> ApproveReview(int id)
        {
            var agreement = await _context.Agreements.FindAsync(id);
            if (agreement == null) return NotFound();

            agreement.Status = AgreementStatus.SignOff;

            var coe = await _context.Users.Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Role.Name == "COE");

            if (coe != null)
                agreement.AssignedTo = coe.Id;

            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Dashboard");
        }

        // POST: Agreement/SignOff/5
        [HttpPost]
        public async Task<IActionResult> SignOff(int id)
        {
            var agreement = await _context.Agreements.FindAsync(id);
            if (agreement == null) return NotFound();

            agreement.Status = AgreementStatus.ReadyToProcess;

            // Optionally assign back to Analyst or clear AssignedTo
            // For now, clear AssignedTo
            agreement.AssignedTo = 0;

            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Dashboard");
        }

        // POST: Agreement/Revoke/5
        [HttpPost]
        public async Task<IActionResult> Revoke(int id)
        {
            var agreement = await _context.Agreements.FindAsync(id);
            if (agreement == null) return NotFound();

            agreement.Status = AgreementStatus.Revoked;
            agreement.AssignedTo = 0;

            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Dashboard");
        }
    }

}
