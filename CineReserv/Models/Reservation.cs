using System.ComponentModel.DataAnnotations;

namespace CineReserv.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        public int ScreeningId { get; set; } // Foreign Key

        public Screening Screening { get; set; } // Navigation property

        public int NumberOfSeats { get; set; }
    }
}
