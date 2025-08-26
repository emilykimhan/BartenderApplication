/* responsible for getting menu information from the database */
/* represents a cocktail on the menu */

namespace BartenderApplication.Models
{
    public class Menu
    {
        public int Id { get; set; } // primary key
        public required string Name { get; set; } //name of drink
        public required string Category { get; set; } // type of drink
        public decimal Price { get; set; } // price of drink
    }
}