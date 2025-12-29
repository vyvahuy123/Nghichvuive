namespace BE.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;

        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }

        public int RoleId { get; set; }
        public string Status { get; set; } = "active";

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public UserRole Role { get; set; } = null!;
        public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}
