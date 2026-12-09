using System.ComponentModel.DataAnnotations;

namespace ITSecBRestDemo.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = "";

        [Required, StringLength(100)]
        public string Genre { get; set; } = "";

        [DataType(DataType.Date)]
        public DateTime ReleaseDate { get; set; }

    }
}
