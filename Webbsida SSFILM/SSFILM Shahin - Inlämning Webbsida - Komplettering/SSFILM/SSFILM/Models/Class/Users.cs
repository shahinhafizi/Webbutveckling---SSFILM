using System.ComponentModel.DataAnnotations;

namespace SSFILM.Models;

public class Users
{
    [Key]
    public int UserId { get; set; } // Högskolan väst, (2025).
        
    [Required]
    [EmailAddress]
    public string Email { get; set; }
        
    [Required]
    public string Username { get; set; }
        
    [Required]
    public string Password { get; set; }
        
    public DateTime CreatedDate { get; set; } = DateTime.Now;
}
