using BookStore.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {


            return View();
        }



        [HttpGet]
        public IActionResult About()
        {
            return View("About1");
        }



        [HttpGet]
        public IActionResult Contact()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ViewBagDemo()
        {
            //   ViewBag.Message = "Welcome to BookStore";

            ViewData["Message"] = "Welcome to BookStore";
            ViewBag.Today = DateTime.Now.ToShortDateString();

            return View();
        }

        [HttpGet]
        public IActionResult Books()
        {
            //model


            Book book = new Book
            {
                Id = 1,
                Title = "ASP.NET Core MVC",
                Author = "Sumit Chaturvedi",
                Price = 599,
                Description = "Beginner friendly ASP.NET Core MVC book."
            };

            return View(book);
        }


        [HttpPost]
        public IActionResult SaveContact()
        {
            return View();
        }

        [NonAction]
        public string GetCompanyName()
        {
            return "BookStore Pvt Ltd";
        }

        [HttpGet]
        public IActionResult Error()
        {
            return View();
        }

        public IActionResult NotFoundPage()
        {
            return View();
        }
    }
}