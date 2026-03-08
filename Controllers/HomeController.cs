using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LifeSaver.Data;

namespace LifeSaver.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        public HomeController(AppDbContext db) { _db = db; }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalDonors = await _db.Users.CountAsync(u => u.Role == "donor");
            ViewBag.TotalPatients = await _db.Users.CountAsync(u => u.Role == "patient");
            ViewBag.LivesSaved = await _db.Requests.CountAsync(r => r.Status == "Approved");
            ViewBag.Stories = await _db.Stories.OrderByDescending(s => s.Id).Take(5).ToListAsync();
            return View();
        }

        public IActionResult Facts()
        {
            var facts = new List<(string Title, string Icon, string Summary, string Detail, string Color)>
            {
                ("Why Blood Donation Matters", "bi-droplet-fill", "Every 2 seconds, someone needs blood.", 
                 "Blood cannot be manufactured — it can only come from donors. One donation can save up to 3 lives. The shelf life of red blood cells is only 42 days, platelets just 5 days. A single car accident victim can require up to 100 units of blood. Regular donors reduce iron overload and may lower risk of heart disease.", "#ef4444"),
                ("Blood Types & Compatibility", "bi-diagram-3-fill", "Know your blood type — it can save lives.",
                 "O- is the universal donor, safe for all recipients in emergencies. AB+ is the universal receiver. Blood type is inherited. Only 7% of people have O- blood. Rh-negative blood is critical for pregnant women to prevent hemolytic disease of the newborn.", "#3b82f6"),
                ("Organ Donation Facts", "bi-heart-pulse-fill", "One donor can save 8 lives.",
                 "A single organ donor can save up to 8 lives and improve the lives of up to 75 people through tissue donation. Over 100,000 people are on the national transplant waiting list. 20 people die every day waiting for a transplant. Most major religions support organ donation as a final act of charity.", "#10b981"),
                ("Who Can Donate Blood?", "bi-person-check-fill", "Most healthy adults qualify.",
                 "You can donate blood if you are 18-65 years old, weigh at least 50 kg, are in good general health, have not donated in the last 3 months, and do not have certain medical conditions. Donor eligibility varies by country. Consult your nearest blood bank.", "#f59e0b"),
                ("After Donation: What Happens?", "bi-activity", "Your blood saves lives within 24 hours.",
                 "Blood is tested for infectious diseases (HIV, Hepatitis B & C, Syphilis) within hours of donation. It is then separated into components: red cells, plasma, and platelets, each helping different patients. The whole process from collection to transfusion takes about 24 hours.", "#8b5cf6"),
                ("Myths About Donation", "bi-shield-check", "Don't let myths stop you from saving lives.",
                 "MYTH: Donating weakens you. FACT: The body replenishes blood volume within 24 hours. MYTH: Needles cause disease. FACT: All equipment is sterile and used only once. MYTH: You can get addicted. FACT: Medically impossible. MYTH: Diabetics can't donate. FACT: Many diabetics can donate if controlled by diet.", "#ec4899"),
            };
            ViewBag.Facts = facts;
            return View();
        }

        public IActionResult FactDetail(int id)
        {
            var facts = new List<(string Title, string Icon, string Summary, string Detail, string Color)>
            {
                ("Why Blood Donation Matters", "bi-droplet-fill", "Every 2 seconds, someone needs blood.", 
                 "Blood cannot be manufactured — it can only come from donors. One donation can save up to 3 lives. The shelf life of red blood cells is only 42 days, platelets just 5 days. A single car accident victim can require up to 100 units of blood. Regular donors reduce iron overload and may lower risk of heart disease.", "#ef4444"),
                ("Blood Types & Compatibility", "bi-diagram-3-fill", "Know your blood type — it can save lives.",
                 "O- is the universal donor, safe for all recipients in emergencies. AB+ is the universal receiver. Blood type is inherited. Only 7% of people have O- blood. Rh-negative blood is critical for pregnant women to prevent hemolytic disease of the newborn.", "#3b82f6"),
                ("Organ Donation Facts", "bi-heart-pulse-fill", "One donor can save 8 lives.",
                 "A single organ donor can save up to 8 lives and improve the lives of up to 75 people through tissue donation. Over 100,000 people are on the national transplant waiting list. 20 people die every day waiting for a transplant. Most major religions support organ donation as a final act of charity.", "#10b981"),
                ("Who Can Donate Blood?", "bi-person-check-fill", "Most healthy adults qualify.",
                 "You can donate blood if you are 18-65 years old, weigh at least 50 kg, are in good general health, have not donated in the last 3 months, and do not have certain medical conditions. Donor eligibility varies by country. Consult your nearest blood bank.", "#f59e0b"),
                ("After Donation: What Happens?", "bi-activity", "Your blood saves lives within 24 hours.",
                 "Blood is tested for infectious diseases (HIV, Hepatitis B & C, Syphilis) within hours of donation. It is then separated into components: red cells, plasma, and platelets, each helping different patients. The whole process from collection to transfusion takes about 24 hours.", "#8b5cf6"),
                ("Myths About Donation", "bi-shield-check", "Don't let myths stop you from saving lives.",
                 "MYTH: Donating weakens you. FACT: The body replenishes blood volume within 24 hours. MYTH: Needles cause disease. FACT: All equipment is sterile and used only once. MYTH: You can get addicted. FACT: Medically impossible. MYTH: Diabetics can't donate. FACT: Many diabetics can donate if controlled by diet.", "#ec4899"),
            };

            if (id < 0 || id >= facts.Count) return RedirectToAction("Facts");
            ViewBag.Fact = facts[id];
            ViewBag.FactId = id;
            return View();
        }

        public IActionResult Error() => View();
    }
}
