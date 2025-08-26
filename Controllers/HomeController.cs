using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BartenderApplication.Models;

namespace BartenderApplication.Controllers;

/* this controller should receive the users request
as an HTTP GET or POST request */

/* the controllere examines the user request and calls the 
model asking it to return the cocktails bar menu */

/* will also use the appropriate view to display the menu to user */

/* controller examines user request and the parameters and calls the model
asking it to store cocktail order information in the database */

/* will use the appropriate view to display cocktail order to user */

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    

}
