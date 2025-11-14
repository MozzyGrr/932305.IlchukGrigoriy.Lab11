using lab11;
using Microsoft.AspNetCore.Mvc;
using System;
namespace lab11
{
    public class CalcServiceController : Controller
    {
        public IActionResult PassUsingModel()
        {
            Random random = new Random();
            int a = random.Next(0, 10);
            int b = random.Next(0, 10);
            var model = new CalcModel
            {
                First = a,
                Second = b,
                Sum = a + b,
                Sub = a - b,
                Mul = a * b,
                Div = (b != 0) ? a / b : 0
            };
            return View(model);
        }

        public IActionResult PassUsingViewData()
        {
            Random random = new Random();
            int a = random.Next(0, 10);
            int b = random.Next(0, 10);
            ViewData["First"] = a;
            ViewData["Second"] = b;
            ViewData["Sum"] = a + b;
            ViewData["Sub"] = a - b;
            ViewData["Mul"] = a * b;
            ViewData["Div"] = (b != 0) ? a / b : 0;
            return View();
        }

        public IActionResult PassUsingViewBag()
        {
            Random random = new Random();
            int a = random.Next(0, 10);
            int b = random.Next(0, 10);
            ViewBag.First = a;
            ViewBag.Second = b;
            ViewBag.Sum = a + b;
            ViewBag.Sub = a - b;
            ViewBag.Mul = a * b;
            ViewBag.Div = (b != 0) ? a / b : 0;
            return View();
        }

        public IActionResult AccessServiceDirectly()
        {
            Random random = new Random();
            int a = random.Next(0, 10);
            int b = random.Next(0, 10);
            ViewBag.First = a;
            ViewBag.Second = b;
            ViewBag.Sum = a + b;
            ViewBag.Sub = a - b;
            ViewBag.Mul = a * b;
            ViewBag.Div = (b != 0) ? a / b : 0;
            return View();
        }
    }
}
