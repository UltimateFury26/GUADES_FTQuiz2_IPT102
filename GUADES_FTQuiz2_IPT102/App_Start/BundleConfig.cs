using System.Web;
using System.Web.Optimization;

namespace GUADES_FTQuiz2_IPT102
{
    public class BundleConfig
    {
        // For more information on bundling, visit https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            // NOTE: the legacy Modernizr / Bootstrap / Content\css bundles were removed along with
            // their files. No FTQuiz2 layout ever rendered them, so nothing references these paths.

            // Self-hosted brand type. Rendered before the base sheet so @font-face is
            // registered before any rule asks for the family.
            bundles.Add(new StyleBundle("~/FTQuiz2_Content/fonts")
                        .Include("~/FTQuiz2_Content/FTQuiz2_Fonts.css"));

            // ---- FTQuiz2 application assets ----
            // Order is the contract: base stylesheet, then the Mogu Mogu brand layer, then the
            // scoped admin/account guard layer, and finally the refresh design layer (rendered last).
            bundles.Add(new StyleBundle("~/FTQuiz2_Content/css")
                        .Include("~/FTQuiz2_Content/FTQuiz2_Portfolio.css",
                                 "~/FTQuiz2_Content/FTQuiz2_MoguMogu.css"));

            bundles.Add(new StyleBundle("~/FTQuiz2_Content/admin")
                        .Include("~/FTQuiz2_Content/FTQuiz2_Admin.css"));

            // Final design layer: must render AFTER the base and admin sheets so its tokens,
            // shell and admin-sidebar rules win the cascade.
            // FTQuiz2_Header.css comes after the refresh layer: it restyles the main-page header
            // after mogumogumanila.com (Open Sans nav, full-size logo, neater account pill).
            // FTQuiz2_HomeHero.css puts the homepage hero on the mogumogu.com blue background.
            // FTQuiz2_Typography.css switches the main pages to the mogumogu.com type (Righteous + Jost).
            bundles.Add(new StyleBundle("~/FTQuiz2_Content/refresh")
                        .Include("~/FTQuiz2_Content/FTQuiz2_MoguRefresh.css",
                                 "~/FTQuiz2_Content/FTQuiz2_Header.css",
                                 "~/FTQuiz2_Content/FTQuiz2_HomeHero.css",
                                 "~/FTQuiz2_Content/FTQuiz2_Typography.css",
                                 "~/FTQuiz2_Content/FTQuiz2_HomeChew.css",
                                 "~/FTQuiz2_Content/FTQuiz2_HomeStory.css",
                                 "~/FTQuiz2_Content/FTQuiz2_OurStory.css",
                                 "~/FTQuiz2_Content/FTQuiz2_AboutUs.css",
                                 "~/FTQuiz2_Content/FTQuiz2_Footer.css",
                                 "~/FTQuiz2_Content/FTQuiz2_Scrollbar.css",
                                 "~/FTQuiz2_Content/FTQuiz2_Products.css",
                                 "~/FTQuiz2_Content/FTQuiz2_AdminPages.css"));

            // Login page look (blue animated background). Every rule is scoped to body.mm-login.
            bundles.Add(new StyleBundle("~/FTQuiz2_Content/login")
                        .Include("~/FTQuiz2_Content/FTQuiz2_MoguLogin.css"));

            bundles.Add(new ScriptBundle("~/FTQuiz2_Scripts/js")
                        .Include("~/FTQuiz2_Scripts/FTQuiz2_Portfolio.js",
                                 "~/FTQuiz2_Scripts/FTQuiz2_MoguMogu.js",
                                 "~/FTQuiz2_Scripts/FTQuiz2_Motion.js",
                                 "~/FTQuiz2_Scripts/FTQuiz2_Products.js"));
        }
    }
}
