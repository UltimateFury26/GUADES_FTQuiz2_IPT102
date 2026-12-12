using System.Web.Mvc;
using GUADES_FTQuiz2_IPT102.FTQuiz2_Security;

namespace GUADES_FTQuiz2_IPT102.Controllers
{
    /// <summary>
    /// Welcome page: the first thing a signed-out visitor sees. It is public (see the "Welcome" location in
    /// Web.config), needs no database, and its buttons lead into Login and Sign Up. A signed-in user who opens
    /// it is sent to /Home by FTQuiz2_GuestController. The site root "/" is this page
    /// (Global.asax rewrites "/" to the Welcome route).
    /// </summary>
    public class FTQuiz2_LandingController : FTQuiz2_GuestController
    {
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.Title = "Welcome";
            return View();
        }
    }
}
