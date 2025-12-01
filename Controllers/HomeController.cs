using System.Web.Mvc;

namespace MediaPlayerWebApp.Controllers
{
    public class HomeController : Controller
    {
        [AcceptVerbs("GET")]
        public ActionResult Index(TunesRequest request)
        {
            //I think I need to do special routing for Index
            ViewBag.Title = "Project Wurlitzer";

            return View(request);
        }

        [AcceptVerbs("GET")]
        public ActionResult PlayRequest(string songRequest)
        {
            return View("Index", new TunesRequest{ value = songRequest } );
        }
    }
}
