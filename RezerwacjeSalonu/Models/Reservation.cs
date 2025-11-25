using Microsoft.AspNetCore.Identity;

namespace RezerwacjeSalonu.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        public DateTime Date { get; set; }             

        public string UserId { get; set; } = null!;
        public IdentityUser User { get; set; } = null!;

        public int ServiceId { get; set; }
        public Service Service { get; set; } = null!;

        public string Status { get; set; } = "Pending";
    }
}
