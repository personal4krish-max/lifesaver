using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LifeSaver.Data;
using LifeSaver.Models;

namespace LifeSaver.Controllers
{
    public class SearchController : Controller
    {
        private readonly AppDbContext _db;
        public SearchController(AppDbContext db) { _db = db; }
        private int? GetUserId() => HttpContext.Session.GetInt32("UserId");

        public static readonly Dictionary<string, List<string>> TnDistrictCities = new()
        {
            ["Kanyakumari"] = new() { "Nagercoil","Marthandam","Thuckalay","Colachel","Padmanabhapuram","Kuzhithurai","Eraniel","Boothapandi","Agastheeswaram","Vilavancode","Killiyoor","Suchindram","Anjugramam","Kottar","Mondaikadu" },
            ["Tirunelveli"] = new() { "Tirunelveli","Palayamkottai","Tenkasi","Nanguneri","Sankarankoil","Radhapuram","Alangulam","Valliyur","Ambasamudram","Cheranmahadevi","Courtallam","Kallidaikurichi","Shencottai" },
            ["Thoothukudi"] = new() { "Thoothukudi","Tuticorin","Kovilpatti","Ottapidaram","Tiruchendur","Kayalpattinam","Srivaikuntam","Vilathikulam","Sathankulam","Eral","Nazareth" },
            ["Chennai"] = new() { "Chennai","Perambur","Egmore","Adyar","Tambaram","Porur","Ambattur","Avadi","Sholinganallur","Velachery","Chromepet","Pallavaram","Guindy","T.Nagar","Anna Nagar","Kodambakkam","Nungambakkam","Mylapore","Royapettah","Thiruvottiyur","Manali" },
            ["Coimbatore"] = new() { "Coimbatore","Tiruppur","Pollachi","Mettupalayam","Valparai","Sulur","Kinathukadavu","Annur","Madukkarai","Perur","Palladam","Udumalpet","Dharapuram" },
            ["Madurai"] = new() { "Madurai","Melur","Usilampatti","Thirumangalam","Peraiyur","Vadipatti","Kallupatti","Alanganallur","Sholavandan","Kottampatti" },
            ["Tiruchirappalli"] = new() { "Tiruchirappalli","Trichy","Lalgudi","Musiri","Srirangam","Thottiyam","Thuraiyur","Manapparai","Kulithalai","Manachanallur" },
            ["Salem"] = new() { "Salem","Mettur","Omalur","Edappadi","Namakkal","Rasipuram","Tiruchengode","Sankari","Yercaud","Attur","Vazhapadi","Thalaivasal" },
            ["Erode"] = new() { "Erode","Bhavani","Gobichettipalayam","Sathyamangalam","Perundurai","Anthiyur","Kodumudi","Nambiyur","Kangayam" },
            ["Vellore"] = new() { "Vellore","Ranipet","Arcot","Katpadi","Gudiyattam","Vaniyambadi","Ambur","Walajah","Arakkonam","Sholinghur","Anaicut" },
            ["Thanjavur"] = new() { "Thanjavur","Kumbakonam","Pattukkottai","Papanasam","Orathanadu","Thiruvidaimarudur","Peravurani","Needamangalam","Budalur" },
            ["Dindigul"] = new() { "Dindigul","Palani","Kodaikanal","Vedasandur","Oddanchatram","Athoor","Natham","Nilakottai","Batlagundu","Chinnamanur" },
            ["Cuddalore"] = new() { "Cuddalore","Chidambaram","Panruti","Neyveli","Virudhachalam","Kurinjipadi","Bhuvanagiri","Srimushnam","Tittagudi" },
            ["Villupuram"] = new() { "Villupuram","Tindivanam","Gingee","Kallakurichi","Ulundurpet","Sankarapuram","Rishivandiyam","Vanur","Mailam" },
            ["Nagapattinam"] = new() { "Nagapattinam","Mayiladuthurai","Sirkazhi","Vedaranyam","Kollidam","Kuthalam","Tharangambadi","Kilvelur" },
            ["Pudukkottai"] = new() { "Pudukkottai","Aranthangi","Karambakkudi","Illuppur","Alangudi","Thirumayam","Gandarvakottai","Manamelkudi" },
            ["Sivaganga"] = new() { "Sivaganga","Karaikudi","Devakottai","Manamadurai","Ilayankudi","Singampunari","Tiruppattur","Kanadukathan" },
            ["Virudhunagar"] = new() { "Virudhunagar","Sivakasi","Srivilliputtur","Rajapalayam","Aruppukkottai","Sattur","Kariapatti","Watrap","Vembakottai" },
            ["Ramanathapuram"] = new() { "Ramanathapuram","Rameswaram","Paramakudi","Mudukulathur","Kadaladi","Kamuthi","Mandapam","Keelakarai" },
            ["Theni"] = new() { "Theni","Periyakulam","Uthamapalayam","Bodinayakanur","Andipatti","Gudalur","Cumbum" },
            ["Namakkal"] = new() { "Namakkal","Rasipuram","Tiruchengode","Kumarapalayam","Paramathi","Velur","Sendamangalam","Mohanur" },
            ["Dharmapuri"] = new() { "Dharmapuri","Palacode","Pennagaram","Hogenakkal","Harur","Nallampalli","Karimangalam" },
            ["Krishnagiri"] = new() { "Krishnagiri","Hosur","Denkanikotta","Uthangarai","Shoolagiri","Bargur","Pochampalli" },
            ["Nilgiris"] = new() { "Ooty","Kotagiri","Gudalur","Coonoor","Udhagamandalam","Kundah","Panthalur" },
            ["Karur"] = new() { "Karur","Kulithalai","Aravakurichi","Krishnarayapuram","Manmangalam","Thanthoni" },
            ["Ariyalur"] = new() { "Ariyalur","Sendurai","Andimadam","Jayankondam","Udayarpalayam","Thirumanur" },
            ["Perambalur"] = new() { "Perambalur","Veppanthattai","Kunnam","Alathur","Siruvachur" },
            ["Tiruvannamalai"] = new() { "Tiruvannamalai","Polur","Arni","Vandavasi","Cheyyar","Kilpennathur","Chengam","Kalasapakkam" },
            ["Tiruvarur"] = new() { "Tiruvarur","Nannilam","Papanasam","Kodavasal","Valangaiman" },
            ["Kancheepuram"] = new() { "Kancheepuram","Chengalpattu","Uthiramerur","Sriperumbudur","Tambaram","Madurantakam","Walajabad" },
            ["Chengalpattu"] = new() { "Chengalpattu","Madurantakam","Cheyyur","Thiruporur","Vandalur","Guduvancheri" },
            ["Ranipet"] = new() { "Ranipet","Walajah","Arcot","Nemili","Sholinghur","Arani" },
            ["Tirupathur"] = new() { "Tirupathur","Vaniyambadi","Ambur","Natrampalli","Jolarpet","Madhanur" },
            ["Tenkasi"] = new() { "Tenkasi","Courtallam","Sankarankoil","Kadayanallur","Shencottai","Alangulam","Veerakeralampudur","Puliyangudi","Sivagiri" },
            ["Kallakurichi"] = new() { "Kallakurichi","Chinnasalem","Ulundurpet","Tirukoilur","Sankarapuram" },
        };

        public static List<string> GetNearbyCities(string input)
        {
            var keywords = new List<string> { input };
            var lower = input.ToLower().Trim();
            foreach (var (district, cities) in TnDistrictCities)
            {
                bool matched = district.ToLower().Contains(lower)
                    || lower.Contains(district.ToLower())
                    || cities.Any(c => c.ToLower().Contains(lower) || lower.Contains(c.ToLower()));
                if (matched) { keywords.Add(district); keywords.AddRange(cities); break; }
            }
            return keywords.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }

        public static List<string> AllDistricts => TnDistrictCities.Keys.OrderBy(d => d).ToList();
        public static List<string> AllCities => TnDistrictCities.Values.SelectMany(c => c).OrderBy(c => c).ToList();

        [HttpGet]
        public IActionResult Donors()
        {
            ViewBag.IsLoggedIn = GetUserId() != null;
            ViewBag.AllDistricts = AllDistricts;
            ViewBag.AllCities = AllCities;
            return View(new SearchDonorViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Donors(SearchDonorViewModel model)
        {
            ViewBag.IsLoggedIn = GetUserId() != null;
            ViewBag.AllDistricts = AllDistricts;
            ViewBag.AllCities = AllCities;

            var query = _db.Users.Where(u => u.Role == "donor" && u.Status == "Available");
            if (!string.IsNullOrEmpty(model.BloodGroup) && model.BloodGroup != "Any")
                query = query.Where(u => u.BloodGroup == model.BloodGroup);
            if (!string.IsNullOrEmpty(model.City))
            {
                var keywords = GetNearbyCities(model.City);
                query = query.Where(u => keywords.Any(k => u.City != null && u.City.Contains(k)));
            }
            if (!string.IsNullOrEmpty(model.Organ) && model.Organ != "Any")
                query = query.Where(u => u.Organ == model.Organ);

            model.Results = await query.ToListAsync();
            return View(model);
        }

        [HttpGet]
        public IActionResult Patients()
        {
            if (GetUserId() == null) return RedirectToAction("Login", "Account");
            ViewBag.AllDistricts = AllDistricts;
            ViewBag.AllCities = AllCities;
            return View(new List<User>());
        }

        [HttpPost]
        public async Task<IActionResult> Patients(string? bloodGroup, string? city, string? organ)
        {
            if (GetUserId() == null) return RedirectToAction("Login", "Account");
            ViewBag.AllDistricts = AllDistricts;
            ViewBag.AllCities = AllCities;
            var query = _db.Users.Where(u => u.Role == "patient");
            if (!string.IsNullOrEmpty(bloodGroup) && bloodGroup != "Any")
                query = query.Where(u => u.BloodGroup == bloodGroup);
            if (!string.IsNullOrEmpty(city))
            {
                var keywords = GetNearbyCities(city);
                query = query.Where(u => keywords.Any(k => u.City != null && u.City.Contains(k)));
            }
            ViewBag.BloodGroup = bloodGroup;
            ViewBag.City = city;
            return View(await query.ToListAsync());
        }
    }
}
