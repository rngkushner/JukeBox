using System.Web.Mvc;
using System.Web.Security;

namespace MediaPlayerWebApp.Controllers
{
    public class HomeController : Controller
    {
        [Authorize]
        [AcceptVerbs("GET")]
        public ActionResult Index(TunesRequest request)
        {
            //I think I need to do special routing for Index
            ViewBag.Title = "Project Wurlitzer";

            return View(request);
        }

        [Authorize]
        [AcceptVerbs("GET")]
        public ActionResult PlayRequest(string songRequest)
        {
            return View("Index", new TunesRequest{ value = songRequest } );
        }

        [AllowAnonymous]
        [AcceptVerbs("GET")]
        public ActionResult Login()
        {
            return View();
        }

        [AllowAnonymous]
        [AcceptVerbs("POST")]
        public ActionResult Login(string returnUrl, string secret)
        {
            // returnUrl = /home/Index?value=Paperlate

            if (secret == "<your secret here>")
            {
                FormsAuthentication.SetAuthCookie("rocker", true);
                if (Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return Redirect(FormsAuthentication.DefaultUrl);
            }

            return View();
        }
    }
}
