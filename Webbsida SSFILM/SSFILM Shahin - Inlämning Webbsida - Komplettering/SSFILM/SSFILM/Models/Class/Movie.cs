using System.ComponentModel.DataAnnotations;

namespace SSFILM.Models;

public class Movie // Högskolan väst, (2025).
{
    [Key]
    public int MovieId { get; set; }
        
    [Required]
    public int TmdbId { get; set; } // ID från TMDb API
        
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;
        
    [StringLength(500)]
    public string PosterPath { get; set; } = string.Empty;
        
    [StringLength(2000)]
    public string Overview { get; set; } = string.Empty;
        
    public DateTime? ReleaseDate { get; set; }
        
    [StringLength(50)]
    public string Genre { get; set; } = string.Empty;
        
    public double Rating { get; set; }
}