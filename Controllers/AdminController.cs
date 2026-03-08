using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LifeSaver.Data;
using LifeSaver.Models;

namespace LifeSaver.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;
        public AdminController(AppDbContext db) { _db = db; }

        private bool IsAdmin() => HttpContext.Session.GetString("UserRole") == "admin";

        public async Task<IActionResult> Index()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var bloodTypes = new[] { "A+", "A-", "B+", "B-", "O+", "O-", "AB+", "AB-" };
            var organTypes = new[] { "Kidney", "Liver", "Heart", "Eyes", "Lungs", "Pancreas" };
            var allTypes = bloodTypes.Concat(organTypes).ToArray();

            var liveInventory = new Dictionary<string, int>();
            foreach (var bt in bloodTypes)
            {
                liveInventory[bt] = await _db.Users.CountAsync(u =>
                    u.BloodGroup == bt && u.Role == "donor" && u.Status == "Available" &&
                    (u.LastDonationDate == null || u.LastDonationDate <= DateTime.Now.AddDays(-90)));
            }
            foreach (var org in organTypes)
            {
                liveInventory[org] = await _db.Users.CountAsync(u =>
                    u.Organ == org && u.Role == "donor" && u.Status == "Available");
            }

            var vm = new AdminDashboardViewModel
            {
                TotalUsers = await _db.Users.CountAsync(u => u.Role != "admin"),
                ActiveDonors = await _db.Users.CountAsync(u => u.Role == "donor" && u.Status == "Available"),
                PendingRequests = await _db.Requests.CountAsync(r => r.Status == "Pending"),
                Users = await _db.Users.Where(u => u.Role != "admin").OrderByDescending(u => u.Id).ToListAsync(),
                Requests = await _db.Requests.OrderByDescending(r => r.RequestId).ToListAsync(),
                LiveInventory = liveInventory
            };

            return View(vm);
        }

        // Delete user
        [HttpPost]
        public async Task<IActionResult> DeleteUser(int id)
        {
            if (!IsAdmin()) return Forbid();
            var user = await _db.Users.FindAsync(id);
            if (user != null) { _db.Users.Remove(user); await _db.SaveChangesAsync(); }
            TempData["Success"] = "User deleted.";
            return RedirectToAction("Index");
        }

        // Update request status
        [HttpPost]
        public async Task<IActionResult> UpdateRequest(int reqId, string status)
        {
            if (!IsAdmin()) return Forbid();
            var req = await _db.Requests.FindAsync(reqId);
            if (req != null) { req.Status = status; await _db.SaveChangesAsync(); }
            TempData["Success"] = $"Request {status}.";
            return RedirectToAction("Index");
        }

        // Add inventory stock
        [HttpGet]
        public IActionResult AddStock()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddStock(string bloodGroup, int units)
        {
            if (!IsAdmin()) return Forbid();

            var existing = await _db.Inventory.FirstOrDefaultAsync(i => i.BloodGroup == bloodGroup);
            if (existing != null)
            {
                existing.UnitsAvailable += units;
                existing.LastUpdated = DateTime.UtcNow;
            }
            else
            {
                _db.Inventory.Add(new Inventory { BloodGroup = bloodGroup, UnitsAvailable = units });
            }
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Added {units} units of {bloodGroup}.";
            return RedirectToAction("Index");
        }

        // Search users
        public async Task<IActionResult> SearchUsers(string query)
        {
            if (!IsAdmin()) return Forbid();
            var users = await _db.Users
                .Where(u => u.Role != "admin" &&
                    (u.Name.Contains(query) || u.Email.Contains(query) || u.City.Contains(query)))
                .ToListAsync();
            return Json(users.Select(u => new { u.Id, u.Name, u.Email, u.Role, u.BloodGroup, u.City, u.Phone, u.Status }));
        }
    }
}
