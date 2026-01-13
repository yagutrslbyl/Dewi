using System.Diagnostics;
using Dewi.Models;
using Microsoft.AspNetCore.Mvc;

namespace Dewi.Controllers
{
    public class HomeController : Controller
    {
       

        public IActionResult Index()
        {
            return View();
        }

        
    }
}
