using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MediaPlayerWebApp.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            //I think I need to do special routing for Index
            ViewBag.Title = "Project Wurlitzer";

            return View();
        }

        [AcceptVerbs("GET")]
        public ActionResult PlayRequest(string songRequest)
        {
            return View("Index", new Request{ value = songRequest } );
        }
    }
}
