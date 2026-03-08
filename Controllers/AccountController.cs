using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;
using LifeSaver.Data;
using LifeSaver.Models;
using LifeSaver.Hubs;

namespace LifeSaver.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IHubContext<NotificationHub> _hub;

        public AccountController(AppDbContext db, IHubContext<NotificationHub> hub)
        {
            _db = db;
            _hub = hub;
        }

        // ─── REGISTER ───────────────────────────────────────────────
        [HttpGet] public IActionResult Register() => View(new RegisterViewModel());

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Check duplicate email
            if (await _db.Users.AnyAsync(u => u.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Email already registered.");
                return View(model);
            }

            var user = new User
            {
                Name = model.Name,
                Email = model.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(model.Password),
                BloodGroup = model.BloodGroup,
                City = model.City,
                Phone = model.Phone,
                Role = model.UserRole,
                Organ = model.Organ,
                Status = "Available",
                Availability = "Available"
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            // 🔔 REAL-TIME: Notify admin + all donors when a new user registers
            string notifMsg = $"🔔 New {model.UserRole} '{model.Name}' has just registered on LifeSaver!";
            await _hub.Clients.Group("admin").SendAsync("ReceiveNotification", notifMsg, "new_user");
            
            if (model.UserRole == "patient")
            {
                await _hub.Clients.Group("donor").SendAsync("ReceiveNotification",
                    $"🚨 New patient '{model.Name}' registered — they may need your help!", "new_patient");
            }

            TempData["Success"] = "Registration successful! Please login.";
            return RedirectToAction("Login");
        }

        // ─── LOGIN ───────────────────────────────────────────────────
        [HttpGet] public IActionResult Login() => View(new LoginViewModel());

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == model.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.Password))
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.Name);
            HttpContext.Session.SetString("UserRole", user.Role);
            HttpContext.Session.SetString("UserEmail", user.Email);

            if (user.Role == "admin") return RedirectToAction("Index", "Admin");
            return RedirectToAction("Index", "Dashboard");
        }

        // ─── LOGOUT ──────────────────────────────────────────────────
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // ─── FORGOT PASSWORD ─────────────────────────────────────────
        [HttpGet] public IActionResult ForgotPassword() => View(new ForgotPasswordViewModel());

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == model.Email);
            if (user == null)
            {
                TempData["Error"] = "Email not found.";
                return View(model);
            }

            // Generate token
            var token = Guid.NewGuid().ToString("N");
            user.ResetToken = token;
            user.ResetTokenExpiry = DateTime.UtcNow.AddHours(1);
            await _db.SaveChangesAsync();

            // In production, send email. For now, show the token directly.
            TempData["ResetLink"] = $"/Account/ResetPassword?token={token}";
            TempData["Success"] = "Password reset link generated. (In production, this would be emailed.)";
            return RedirectToAction("ForgotPassword");
        }

        // ─── RESET PASSWORD ──────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> ResetPassword(string token)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.ResetToken == token && u.ResetTokenExpiry > DateTime.UtcNow);
            if (user == null)
            {
                TempData["Error"] = "Invalid or expired reset link.";
                return RedirectToAction("Login");
            }
            return View(new ResetPasswordViewModel { Token = token });
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _db.Users.FirstOrDefaultAsync(u => u.ResetToken == model.Token && u.ResetTokenExpiry > DateTime.UtcNow);
            if (user == null)
            {
                TempData["Error"] = "Invalid or expired token.";
                return RedirectToAction("Login");
            }

            user.Password = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
            user.ResetToken = null;
            user.ResetTokenExpiry = null;
            await _db.SaveChangesAsync();

            TempData["Success"] = "Password reset successfully! Please login.";
            return RedirectToAction("Login");
        }
    }
}
