using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using GUADES_FTQuiz2_IPT102.FTQuiz2_Data;

namespace GUADES_FTQuiz2_IPT102.FTQuiz2_Helpers
{
    /// <summary>Reads the editable website wording. Loaded from the database once per request.</summary>
    public static class FTQuiz2_Text
    {
        private const string TextsKey = "FTQuiz2_SiteTexts";
        private const string BrandKey = "FTQuiz2_Brand";

        private static readonly Dictionary<string, string> Originals =
            FTQuiz2_SiteTextCatalog.Items.ToDictionary(i => i[0], i => i[2]);

        public static string Get(string key)
        {
            string value;
            if (Saved().TryGetValue(key, out value)) { return value; }
            return Originals.TryGetValue(key, out value) ? value : string.Empty;
        }

        /// <summary>HTML-encoded text where each new line becomes a line break.</summary>
        public static IHtmlString Lines(string key)
        {
            string encoded = HttpUtility.HtmlEncode(Get(key).Replace("\r", string.Empty));
            return new HtmlString(encoded.Replace("\n", "<br />"));
        }

        /// <summary>A web address. Anything that is not http or https falls back to the original.</summary>
        public static string Link(string key)
        {
            string value = Get(key);
            return IsWebAddress(value) ? value : Originals[key];
        }

        public static bool IsWebAddress(string value)
        {
            Uri uri;
            return Uri.TryCreate(value, UriKind.Absolute, out uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }

        /// <summary>The business name saved in Admin > Content > Business Profile.</summary>
        public static string Brand
        {
            get
            {
                var items = HttpContext.Current.Items;
                string name = items[BrandKey] as string;
                if (name != null) { return name; }
                try
                {
                    var profile = new FTQuiz2_BusinessRepository().GetBusinessProfile();
                    name = profile == null ? null : profile.BusinessName;
                }
                catch (Exception ex) { System.Diagnostics.Trace.TraceError(ex.ToString()); }
                if (string.IsNullOrWhiteSpace(name)) { name = "Mogu Mogu"; }
                items[BrandKey] = name;
                return name;
            }
        }

        private static Dictionary<string, string> Saved()
        {
            var items = HttpContext.Current.Items;
            var texts = items[TextsKey] as Dictionary<string, string>;
            if (texts != null) { return texts; }
            try { texts = new FTQuiz2_SiteTextRepository().GetAll(); }
            catch (Exception ex)
            {
                // Pages still open with the original wording if the table or database is unavailable.
                System.Diagnostics.Trace.TraceError(ex.ToString());
                texts = new Dictionary<string, string>();
            }
            items[TextsKey] = texts;
            return texts;
        }
    }
}
