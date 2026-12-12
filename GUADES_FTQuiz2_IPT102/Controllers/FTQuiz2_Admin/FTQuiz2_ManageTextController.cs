﻿using System;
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

        // ASP.NET's request validation is switched off for this one action only, so the admin can save wording that
        // contains characters such as < and & (for example "Tea & Coffee"). That is safe here because:
        //   1. only an authenticated admin can reach it (FTQuiz2_AdminController) and the form carries an anti-forgery token;
        //   2. only keys that exist in FTQuiz2_SiteTextCatalog are accepted, and each value is limited to MaxLength;
        //   3. nothing is ever written to a page as raw HTML: FTQuiz2_Text.Get / Lines are HTML-encoded by Razor / HttpUtility,
        //      and "link." values must be http(s) addresses (FTQuiz2_Text.IsWebAddress), which rules out javascript: links;
        //   4. the database is only reached through EF, so every value is sent as a parameter.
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
