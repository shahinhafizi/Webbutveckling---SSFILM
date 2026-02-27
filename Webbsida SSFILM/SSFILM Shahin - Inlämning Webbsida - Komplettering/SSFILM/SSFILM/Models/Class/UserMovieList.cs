using System.ComponentModel.DataAnnotations;

namespace SSFILM.Models
{
    public class UserMovieList
    {
        [Key]
        public int UserMovieListId { get; set; } // Högskolan väst, (2025).
        
        [Required]
        [StringLength(100)]
        public string Username { get; set; } = string.Empty; // Kopplar till Users via Username
        
        [Required]
        public int MovieId { get; set; } // Foreign Key till Movie
        
        // Navigation property (relation till Movie)
        public virtual Movie? Movie { get; set; }
        
        [Required]
        [StringLength(20)]
        public string ListType { get; set; } = string.Empty; // "favorites", "watchlist", "completed"
        
        public DateTime AddedDate { get; set; } = DateTime.Now;
        
        [StringLength(500)]
        public string? PersonalNote { get; set; } // Eget betyg/anteckning (valfritt)
    }
}