using IDGS904ASP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace IDGS904ASP.Controllers
{
    public class CinepolisController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Index(Cinepolis cine)
        {
            cine.CalcularTotal();

            if (cine.TotalPagar == -1)
            {
                ViewBag.Error = "No puedes comprar más de 7 boletos por persona.";
            }

            return View(cine);
        }
    }
}