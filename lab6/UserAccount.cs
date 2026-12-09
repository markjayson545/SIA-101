using System.ComponentModel.DataAnnotations;

namespace ITSecBRestDemo.Models;

public class UserAccount
{
    [Key]
    public Guid UserId { get; set; }

    [MaxLength(50)]
    public string Username { get; set; } = "";

    [MaxLength(256)]
    public string PasswordHash { get; set; } = "";
}
