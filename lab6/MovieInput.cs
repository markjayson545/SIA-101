using System.ComponentModel.DataAnnotations;

namespace ITSecBRestDemo.Models;

public record MovieInput(
    [Required, StringLength(200)] string Title,
    [Required, StringLength(100)] string Genre,
    [Required, DataType(DataType.Date)] DateTime ReleaseDate);
