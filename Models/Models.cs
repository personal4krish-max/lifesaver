using System.ComponentModel.DataAnnotations;

namespace LifeSaver.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required] public string Name { get; set; } = "";
        [Required][EmailAddress] public string Email { get; set; } = "";
        [Required] public string Password { get; set; } = "";
        public string BloodGroup { get; set; } = "";
        public string City { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Availability { get; set; } = "Available";
        [Required] public string Role { get; set; } = "donor";
        public DateTime? LastDonationDate { get; set; }
        public string Status { get; set; } = "Available";
        public string? Organ { get; set; }
        public string? ResetToken { get; set; }
        public DateTime? ResetTokenExpiry { get; set; }
    }

    public class DonationRequest
    {
        public int RequestId { get; set; }
        [Required] public string PatientName { get; set; } = "";
        [Required] public string RequiredType { get; set; } = "";
        public string Status { get; set; } = "Pending";
        [Required] public string ContactNo { get; set; } = "";
        public int UserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class Inventory
    {
        public int Id { get; set; }
        [Required] public string BloodGroup { get; set; } = "";
        public int UnitsAvailable { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }

    public class Story
    {
        public int Id { get; set; }
        public string? UserName { get; set; }
        public string? UserRole { get; set; }
        public string? StoryText { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
