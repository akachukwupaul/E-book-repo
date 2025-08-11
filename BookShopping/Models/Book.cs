using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookShopping.Models
{
    [Table("Books")]
    public class Book
    {
        public int Id { get; set; }
        [Required]
        
        public string? BookName { get; set; }
        [Required]
         public string? AuthorName { get; set; }
        public string? Image { get; set; }

        public double Price { get; set; }
        [Required]
        public int GenreID { get; set; }

        public Genre Genre { get; set; }
    }
}
