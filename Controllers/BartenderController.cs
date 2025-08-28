
/* Controller to manage bartender-specific actions */

using Microsoft.AspNetCore.Mvc;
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

        // GET: Order queue
        public IActionResult Queue()
        {
            var orders = _context.Orders.ToList();
            return View(orders);
        }

        // GET: Update status of an order
        public IActionResult UpdateStatus(int id, string status)
        {
            var order = _context.Orders.FirstOrDefault(o => o.Id == id);
            if (order != null)
            {
                order.Status = status;
                _context.SaveChanges();
            }

            return RedirectToAction("Queue");
        }

        // GET: Bartender/Delete/5
        public IActionResult Delete(int id)
        {
            var order = _context.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null) return NotFound();

            return View(order); // optional confirmation view
        }

        // POST: Bartender/Delete/5
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var order = _context.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null) return NotFound();

            _context.Orders.Remove(order);
            _context.SaveChanges();

            return RedirectToAction("Queue"); // back to order queue
        }

    }
}
