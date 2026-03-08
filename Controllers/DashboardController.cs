using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LifeSaver.Data;
using LifeSaver.Models;

namespace LifeSaver.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _db;
        public DashboardController(AppDbContext db) { _db = db; }

        private int? GetUserId() => HttpContext.Session.GetInt32("UserId");
        private string GetRole() => HttpContext.Session.GetString("UserRole") ?? "";

        public async Task<IActionResult> Index()
        {
            var uid = GetUserId();
            if (uid == null) return RedirectToAction("Login", "Account");

            var user = await _db.Users.FindAsync(uid);
            if (user == null) return RedirectToAction("Login", "Account");

            if (user.Role == "admin") return RedirectToAction("Index", "Admin");

            var bloodTypes = new[] { "A+", "A-", "B+", "B-", "O+", "O-", "AB+", "AB-" };
            var bloodAvail = new Dictionary<string, int>();
            foreach (var bt in bloodTypes)
            {
                bloodAvail[bt] = await _db.Users.CountAsync(u =>
                    u.BloodGroup == bt && u.Role == "donor" && u.Status == "Available" &&
                    (u.LastDonationDate == null || u.LastDonationDate <= DateTime.Now.AddDays(-90)));
            }

            var vm = new DashboardViewModel
            {
                CurrentUser = user,
                Stories = await _db.Stories.OrderByDescending(s => s.Id).Take(10).ToListAsync(),
                BloodAvailability = bloodAvail,
                MyRequests = await _db.Requests.Where(r => r.UserId == uid).OrderByDescending(r => r.RequestId).ToListAsync(),
                TotalDonors = await _db.Users.CountAsync(u => u.Role == "donor"),
                TotalPatients = await _db.Users.CountAsync(u => u.Role == "patient"),
                LivesSaved = await _db.Requests.CountAsync(r => r.Status == "Approved")
            };

            return View(vm);
        }

        // Post story
        [HttpPost]
        public async Task<IActionResult> PostStory(string storyText)
        {
            var uid = GetUserId();
            if (uid == null) return RedirectToAction("Login", "Account");

            var user = await _db.Users.FindAsync(uid);
            if (user == null || string.IsNullOrWhiteSpace(storyText)) return RedirectToAction("Index");

            _db.Stories.Add(new Story
            {
                UserName = user.Name,
                UserRole = user.Role,
                StoryText = storyText.Trim()
            });
            await _db.SaveChangesAsync();
            TempData["Success"] = "Story shared!";
            return RedirectToAction("Index");
        }

        // Update status
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(string status)
        {
            var uid = GetUserId();
            if (uid == null) return RedirectToAction("Login", "Account");

            var user = await _db.Users.FindAsync(uid);
            if (user != null)
            {
                user.Status = status;
                user.Availability = status;
                if (status == "Donated") user.LastDonationDate = DateTime.Now;
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Status updated to {status}";
            }
            return RedirectToAction("Index");
        }
    }
}
