using Microsoft.AspNetCore.Mvc;

namespace CoffeeShop.Controllers
{
    public class CheckoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CompleteOrder(string fullName, string phone, string address, string paymentMethod)
        {
            ViewBag.Name = fullName;
            ViewBag.Payment = paymentMethod;
            return View("Success");
        }
    }
}
