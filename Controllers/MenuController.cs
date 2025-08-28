
/* will also use the appropriate view to display the menu to user */

using Microsoft.AspNetCore.Mvc;
using BartenderApplication.Data;
using BartenderApplication.Models;

namespace BartenderApplication.Controllers
{
    public class MenuController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MenuController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Menu (show all drinks)
        public IActionResult Index()
        {
            var drinks = _context.Menus.ToList();
            return View(drinks);
        }

        // GET: Order form for a specific drink
        public IActionResult Order(int id)
        {
            var drink = _context.Menus.FirstOrDefault(m => m.Id == id);
            if (drink == null) return NotFound();

            var order = new Order
            {
                DrinkName = drink.Name,
                OrderTime = DateTime.Now
            };

            return View(order);
        }

        // POST: Save order to database
        [HttpPost]
        public IActionResult Order(Order order)
        {
            if (ModelState.IsValid)
            {
                order.OrderTime = DateTime.Now;
                order.Status = "Pending";

                _context.Orders.Add(order);
                _context.SaveChanges();

                return RedirectToAction("Index"); // back to menu
            }

            return View(order);
        }
    }
}

