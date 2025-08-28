/* responsible for getting cocktail order information from the database */
/* represents a customer's order */

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BartenderApplication.Models
{
    public class Order
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // <-- Auto increment
        public int Id { get; set; }

        public string DrinkName { get; set; } = string.Empty;

        public string CustomerName { get; set; } = string.Empty;

        public DateTime OrderTime { get; set; }

        public string Status { get; set; } = "Pending";
    }
}
