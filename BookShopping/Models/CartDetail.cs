using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookShopping.Models
{
    [Table("Cart Detail")]
    public class CartDetail
    {
        public int Id { get; set; }
        [Required]

        public int ShoppingCartID { get; set; }
        [Required]

        public int BookId { get; set; }
        [Required]

        public int Quantity { get; set; }

        public Book Book { get; set; }
    }
}
