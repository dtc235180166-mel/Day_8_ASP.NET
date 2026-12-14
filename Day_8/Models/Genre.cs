using System.ComponentModel.DataAnnotations;
namespace Day_8.Models
{
    public class Genre
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string? Name { get; set; }
        public ICollection<Movie>? Movies { get; set; }
    }
}
