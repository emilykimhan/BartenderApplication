
/* Landing page controller */

using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BartenderApplication.Models;

namespace BartenderApplication.Controllers;
public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

}
