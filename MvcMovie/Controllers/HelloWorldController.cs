using Microsoft.AspNetCore.Mvc;
using System.Text.Encodings.Web;

namespace MvcMovie.Controllers
{
    public class HelloWorldController : Controller
    {
        //part2

        // GET /HelloWorld/
        // index is the default method of any controller if no action are explicit mention in the URL
        // thus defaulting to /HelloWorld/Index
        //public string Index()
        //{
        //    return "This is my default action ...";
        //}

        // /[Controller]/[ActionName]/[Parameters]
        // GET /HelloWorld/Welcome

        // eg /HelloWorld/Welcome?name=Rick&numtimes=4
        // ? is seperator before query string
        //public string Welcome(string name, int numTimes = 1)
        //{
        //    //return "This is the welcome action method";
        //    // string interpolation
        //    return HtmlEncoder.Default.Encode($"Hello {name}, NumTimes is: {numTimes}");
        //}

        // because of how the pattern is specified in file "Program.cs"
        // the id can be passed through via the URL segment parameter instead of the query string
        // eg /HelloWorld/Welcome/3?name=Rick
        // thus only name is passed in via query string
        //public string Welcome(string name, int ID = 1)
        //{
        //    return HtmlEncoder.Default.Encode($"Hello {name}, ID: {ID}");
        //}


        //part3
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Welcome(string name, int numTimes = 1)
        {
            ViewData["Message"] = "Hello " + name;
            ViewData["NumTimes"] = numTimes;

            return View();
        }


    }
}
