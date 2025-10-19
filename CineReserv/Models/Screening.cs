using System;
using System.ComponentModel.DataAnnotations;

namespace CineReserv.Models
{
    public class Screening
    {
        public int Id { get; set; }

        [Required]
        public DateTime DateTime { get; set; }

        public Movie Movie { get; set; } // Navigation property

        public int MovieId { get; set; } // Foreign Key
    }
}
