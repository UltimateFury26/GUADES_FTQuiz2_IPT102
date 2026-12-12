using System.Web.Mvc;
using GUADES_FTQuiz2_IPT102.FTQuiz2_Security;

namespace GUADES_FTQuiz2_IPT102.Controllers
{
    /// <summary>
    /// Welcome page: the first thing a signed-out visitor sees. It is public (see the "Welcome" location in
    /// Web.config), needs no database, and its buttons lead into Login and Sign Up. A signed-in user who opens
    /// it still sees this page (no guest redirect) and gets a "Go to Home" button. The site root "/" is this page (Global.asax rewrites "/" to the Welcome route),
    /// and the signed-in home page lives at /Home.
    /// </summary>
    public class FTQuiz2_LandingController : FTQuiz2_BaseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.Title = "Welcome";
            return View();
        }
    }
}
