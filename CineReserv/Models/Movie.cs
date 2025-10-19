using System.ComponentModel.DataAnnotations;

namespace CineReserv.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        public int Duration { get; set; } // in minutes
    }
}
