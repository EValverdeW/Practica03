using System.Web.Mvc;

namespace Practica03.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Registro()
        {

            return View("Registro", "Home");
        }

        public ActionResult Consulta()
        {
           
            return View("Consulta", "Home");
        }
    }
}