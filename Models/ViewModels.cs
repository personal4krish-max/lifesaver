using System.ComponentModel.DataAnnotations;

namespace LifeSaver.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Please select a role.")]
        public string UserRole { get; set; } = "donor";

        [Required(ErrorMessage = "Full name is required.")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email.")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Password is required.")]
        [MinLength(4, ErrorMessage = "Minimum 4 characters.")]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Please select blood group.")]
        public string BloodGroup { get; set; } = "";

        [Required(ErrorMessage = "City is required.")]
        public string City { get; set; } = "";

        [Required(ErrorMessage = "Phone is required.")]
        public string Phone { get; set; } = "";

        public string? Organ { get; set; }
    }

    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = "";
    }

    public class ProfileViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string BloodGroup { get; set; } = "";
        public string City { get; set; } = "";
        public string Phone { get; set; } = "";
        public string? Organ { get; set; }
        public string Status { get; set; } = "Available";
        public DateTime? LastDonationDate { get; set; }
        public string? NewPassword { get; set; }
    }

    public class RequestViewModel
    {
        [Required(ErrorMessage = "Patient name is required.")]
        public string PatientName { get; set; } = "";

        [Required(ErrorMessage = "Please select what you need.")]
        public string RequiredType { get; set; } = "";

        [Required(ErrorMessage = "Contact number is required.")]
        public string ContactNo { get; set; } = "";
    }

    public class SearchDonorViewModel
    {
        public string? BloodGroup { get; set; }
        public string? City { get; set; }
        public string? Organ { get; set; }
        public List<User> Results { get; set; } = new();
    }

    public class ForgotPasswordViewModel
    {
        [Required][EmailAddress]
        public string Email { get; set; } = "";
    }

    public class ResetPasswordViewModel
    {
        [Required] public string Token { get; set; } = "";
        [Required][MinLength(4)] public string NewPassword { get; set; } = "";
        [Compare("NewPassword")] public string ConfirmPassword { get; set; } = "";
    }

    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int ActiveDonors { get; set; }
        public int PendingRequests { get; set; }
        public List<User> Users { get; set; } = new();
        public List<DonationRequest> Requests { get; set; } = new();
        public List<Inventory> Inventory { get; set; } = new();
        public Dictionary<string, int> LiveInventory { get; set; } = new();
    }

    public class DashboardViewModel
    {
        public User CurrentUser { get; set; } = new();
        public List<Story> Stories { get; set; } = new();
        public Dictionary<string, int> BloodAvailability { get; set; } = new();
        public List<DonationRequest> MyRequests { get; set; } = new();
        public int TotalDonors { get; set; }
        public int TotalPatients { get; set; }
        public int LivesSaved { get; set; }
    }
}
