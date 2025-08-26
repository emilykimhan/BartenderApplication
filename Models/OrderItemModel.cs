// represents an item in a customer's order

namespace BartenderApplication.Models
{
    public class OrderItem
    {
        public int Id { get; set; } // primary key
        public int OrderId { get; set; } // foreign key to Order
        public int MenuId { get; set; } // foreign key to Menu
        public int Quantity { get; set; } // quantity of the drink ordered

        // Navigation properties
        public Order? Order { get; set; }
        public Menu? Menu { get; set; }
    }
}