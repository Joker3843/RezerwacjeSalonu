using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace RezerwacjeSalonu.Models
{
    public class TimeSlot
    {
        public int Id { get; set; }

        [Required]
        public int ServiceId { get; set; }
        [ValidateNever]
        public Service Service { get; set; } = null!;

        [Required]
        public DateTime Start { get; set; }

        // Czy termin jest już zajęty rezerwacją
        public bool IsBooked { get; set; } = false;
    }
}
