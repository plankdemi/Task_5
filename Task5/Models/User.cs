using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore; 

namespace Task5.Models;

[Index(nameof(Email), IsUnique = true)]
public class User
{
    public enum UserStatus
    {
        Active,
        Blocked,
        Unverified
    }
    
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required, EmailAddress,MaxLength(255)]
    public string Email { get; set; } = string.Empty;
    [Required, PasswordPropertyText, MaxLength(100)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public UserStatus Status { get; set; } = UserStatus.Unverified;
    
    public DateTime? LastSeen { get; set; }
    
    [Required]
    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}