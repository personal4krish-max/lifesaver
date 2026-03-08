using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;
using LifeSaver.Data;
using LifeSaver.Models;
using LifeSaver.Hubs;

namespace LifeSaver.Controllers
{
    public class RequestController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IHubContext<NotificationHub> _hub;

        public RequestController(AppDbContext db, IHubContext<NotificationHub> hub)
        {
            _db = db;
            _hub = hub;
        }

        private int? GetUserId() => HttpContext.Session.GetInt32("UserId");

        [HttpGet]
        public IActionResult Create()
        {
            if (GetUserId() == null) return RedirectToAction("Login", "Account");
            return View(new RequestViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(RequestViewModel model)
        {
            var uid = GetUserId();
            if (uid == null) return RedirectToAction("Login", "Account");
            if (!ModelState.IsValid) return View(model);

            var user = await _db.Users.FindAsync(uid);
            if (user == null) return RedirectToAction("Login", "Account");

            var req = new DonationRequest
            {
                PatientName = model.PatientName,
                RequiredType = model.RequiredType,
                Status = "Pending",
                ContactNo = model.ContactNo,
                UserId = uid.Value,
                CreatedAt = DateTime.UtcNow
            };

            _db.Requests.Add(req);
            await _db.SaveChangesAsync();

            // 🔔 REAL-TIME NOTIFICATION: Notify ALL donors + admin immediately
            string urgent = $"🚨 URGENT: {model.PatientName} needs {model.RequiredType}! Contact: {model.ContactNo}";
            await _hub.Clients.Group("donor").SendAsync("ReceiveNotification", urgent, "urgent_request");
            await _hub.Clients.Group("admin").SendAsync("ReceiveNotification",
                $"📋 New request from {model.PatientName} for {model.RequiredType}", "new_request");

            TempData["Success"] = "Request submitted! Donors have been notified.";
            return RedirectToAction("Index", "Dashboard");
        }

        // My requests list
        public async Task<IActionResult> MyRequests()
        {
            var uid = GetUserId();
            if (uid == null) return RedirectToAction("Login", "Account");
            var requests = await _db.Requests.Where(r => r.UserId == uid).OrderByDescending(r => r.RequestId).ToListAsync();
            return View(requests);
        }

        // All requests (admin)
        public async Task<IActionResult> AllRequests()
        {
            if (HttpContext.Session.GetString("UserRole") != "admin") return RedirectToAction("Login", "Account");
            var requests = await _db.Requests.OrderByDescending(r => r.RequestId).ToListAsync();
            return View(requests);
        }
    }
}
