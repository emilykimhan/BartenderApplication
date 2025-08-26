/* responsible for getting cocktail order information from the database */
/* represents a customer's order */

namespace BartenderApplication.Models
{
    public class Order
    {
        public int Id { get; set; } // primary key
        public required string CustomerName { get; set; } // name of customer placing order
        public required string DrinkName { get; set; } // name of drink ordered
        public DateTime OrderTime { get; set; } // time order was placed
        public string Status { get; set; } = "Pending"; // status of order (e.g., Pending, In Progress, Completed)
    }
}