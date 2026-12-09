using System.ComponentModel.DataAnnotations;

namespace ITSecBRestDemo.Models;

public class ApiToken
{
    public const string LoggedIn = "Logged In";
    public const string LoggedOut = "Logged Out";

    [Key]
    public Guid TokenId { get; set; }
    public Guid UserId { get; set; }
    public UserAccount User { get; set; } = null!;

    [MaxLength(10)]
    public string Status { get; set; } = LoggedIn;
    public DateTime CreatedAt { get; set; }
    public DateTime? RevokedAt { get; set; }
}
