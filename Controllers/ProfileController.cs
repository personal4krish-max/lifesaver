using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LifeSaver.Data;
using LifeSaver.Models;

namespace LifeSaver.Controllers
{
    public class ProfileController : Controller
    {
        private readonly AppDbContext _db;
        public ProfileController(AppDbContext db) { _db = db; }

        private int? GetUserId() => HttpContext.Session.GetInt32("UserId");

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var uid = GetUserId();
            if (uid == null) return RedirectToAction("Login", "Account");

            var user = await _db.Users.FindAsync(uid);
            if (user == null) return RedirectToAction("Login", "Account");

            var vm = new ProfileViewModel
            {
                Id = user.Id, Name = user.Name, Email = user.Email,
                BloodGroup = user.BloodGroup, City = user.City, Phone = user.Phone,
                Organ = user.Organ, Status = user.Status, LastDonationDate = user.LastDonationDate
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Update(ProfileViewModel model)
        {
            var uid = GetUserId();
            if (uid == null) return RedirectToAction("Login", "Account");

            var user = await _db.Users.FindAsync(uid);
            if (user == null) return RedirectToAction("Login", "Account");

            user.Name = model.Name;
            user.BloodGroup = model.BloodGroup;
            user.City = model.City;
            user.Phone = model.Phone;
            user.Organ = model.Organ;
            user.Status = model.Status;
            user.LastDonationDate = model.LastDonationDate;

            if (!string.IsNullOrWhiteSpace(model.NewPassword))
                user.Password = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);

            await _db.SaveChangesAsync();
            HttpContext.Session.SetString("UserName", user.Name);
            TempData["Success"] = "Profile updated successfully!";
            return RedirectToAction("Index");
        }
    }
}
