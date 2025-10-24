using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VuDinhKien_231230817_de02.Models;

namespace VuDinhKien_231230817_de02.Controllers
{
    public class vdkHome : Controller
    {
        private readonly ILogger<vdkHome> _logger;

        public vdkHome(ILogger<vdkHome> logger)
        {
            _logger = logger;
        }

        public IActionResult VdkIndex()
        {
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult VdkAbout()
        {
           
            return View();
        }
        public IActionResult VdkContact()
        {
            return View(); 
        }


    }

}

