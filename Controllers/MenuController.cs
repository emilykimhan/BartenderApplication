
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
        // Action to display the cocktail menu
        public IActionResult Index()
        {
            var drinks = _context.Menus.ToList();
            return View(drinks);
        }
    }
}
