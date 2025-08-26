
/* Controller to manage bartender-specific actions */

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BartenderApplication.Data;
using BartenderApplication.Models;

namespace BartenderApplication.Controllers
{
    public class BartenderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BartenderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Bartender/Queue
        public IActionResult Queue()
        {
            // Include OrderItems and Menu details
            var orders = _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Menu)
                .ToList();

            return View(orders);
        }
    }
}
