using System.Web.Mvc;
using GUADES_FTQuiz2_IPT102.FTQuiz2_Security;

namespace GUADES_FTQuiz2_IPT102.Controllers
{
    /// <summary>
    /// Welcome page: the first thing a signed-out visitor sees. It is public (see the "Welcome" location in
    /// Web.config), needs no database, and its buttons lead into Login and Sign Up. A signed-in user who opens
    /// it is sent Home by FTQuiz2_GuestController. The site root reaches it through FTQuiz2_LoginController
    /// (forms authentication sends a signed-out visitor of "/" to Login with ReturnUrl=/).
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
