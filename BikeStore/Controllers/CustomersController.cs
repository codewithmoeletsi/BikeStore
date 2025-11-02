using System.Web.Mvc;

namespace BikeStore.Controllers
{
    public class CustomersController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Message = "Customer information is managed from the Home page.";
            return View();
        }
    }
}