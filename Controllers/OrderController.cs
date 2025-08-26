
/* this controller should receive the users request
as an HTTP GET or POST request */

/* the controllere examines the user request and calls the 
model asking it to return the cocktails bar menu */

/* controller examines user request and the parameters and calls the model
asking it to store cocktail order information in the database */

/* will use the appropriate view to display cocktail order to user */

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BartenderApplication.Data;
using BartenderApplication.Models;

namespace BartenderApplication.Controllers
{
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Order/Create
        public IActionResult Create()
        {
            var order = new Order();
            order.OrderItems.Add(new OrderItem()); // ensures at least one item
            return View(order);
        }

        // POST: /Order/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Order order)
        {
            if (ModelState.IsValid)
            {
                _context.Orders.Add(order);
                _context.SaveChanges();
                return RedirectToAction("Queue", "Bartender");
            }

            return View(order);
        }

        // Optional error page
        public IActionResult Error()
        {
            var model = new ErrorViewModel { RequestId = HttpContext.TraceIdentifier };
            return View(model);
        }
    }
}
