using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using GUADES_FTQuiz2_IPT102.FTQuiz2_Data;
using GUADES_FTQuiz2_IPT102.FTQuiz2_Helpers;
using GUADES_FTQuiz2_IPT102.FTQuiz2_Security;

namespace GUADES_FTQuiz2_IPT102.Controllers
{
    /// <summary>Admin > Site Text: edit the public website wording, one page group at a time.</summary>
    public class FTQuiz2_ManageTextController : FTQuiz2_AdminController
    {
        private const int MaxLength = 1000;

        [HttpGet]
        public ActionResult Index(string group)
        {
            var groups = FTQuiz2_SiteTextCatalog.Items.Select(i => i[1]).Distinct().ToList();
            ViewBag.Groups = groups;
            ViewBag.Group = groups.Contains(group) ? group : groups[0];
            return View();
        }

        // Angle brackets are allowed here because every value is HTML-encoded when shown.
        [HttpPost]
        [ValidateInput(false)]
        [ValidateAntiForgeryToken]
        public ActionResult Save(string group, string[] keys, string[] values)
        {
            var originals = FTQuiz2_SiteTextCatalog.Items.ToDictionary(i => i[0], i => i[4]);
            var changes = new Dictionary<string, string>();

            for (int i = 0; keys != null && values != null && i < keys.Length && i < values.Length; i++)
            {
                string original;
                if (!originals.TryGetValue(keys[i], out original)) { continue; }

                string value = (values[i] ?? string.Empty).Replace("\r\n", "\n").Trim();
                if (value.Length == 0) { value = original; }   // blank = restore the original wording

                if (value.Length > MaxLength
                    || (keys[i].StartsWith("link.") && !FTQuiz2_Text.IsWebAddress(value)))
                {
                    FlashError("Nothing was saved. Keep each text under 1000 characters and start links with https://");
                    return RedirectToAction("Index", new { group });
                }
                changes[keys[i]] = value;
            }

            try
            {
                new FTQuiz2_SiteTextRepository().Save(changes);
                Flash("Your changes were saved.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                FlashError("We couldn't save. Check that the SiteText table exists, then try again.");
            }
            return RedirectToAction("Index", new { group });
        }
    }
}
