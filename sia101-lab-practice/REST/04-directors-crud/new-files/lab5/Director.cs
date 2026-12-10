using System.ComponentModel.DataAnnotations;

namespace ITSecBRestDemo.Models;

public class Director
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";
}
