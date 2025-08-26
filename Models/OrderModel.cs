/* responsible for getting cocktail order information from the database */
/* represents a customer's order */

namespace BartenderApplication.Models
{
    public class Order
    {
        public int Id { get; set; } // primary key
        public string CustomerName { get; set; } = string.Empty; // name of customer placing order
        public string DrinkName { get; set; } = string.Empty;// name of drink ordered
        public DateTime OrderTime { get; set; } // time order was placed
        public string Status { get; set; } = "Pending"; // status of order (e.g., Pending, In Progress, Completed)
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>(); // list of items in the order
    }
}