using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookShopping.Models
{
    [Table("Order Status")]
    public class OrderStatus
    {
        public int Id { get; set; }
        [Required]

        public int StatusId { get; set; }
        public string? StatusName { get; set; }

    }
}
