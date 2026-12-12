using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using GUADES_FTQuiz2_IPT102.FTQuiz2_Data;

namespace GUADES_FTQuiz2_IPT102.FTQuiz2_Helpers
{
    /// <summary>One replaceable picture on the site and the file it shows until the Admin replaces it.</summary>
    public sealed class FTQuiz2_BrandSlot
    {
        public FTQuiz2_BrandSlot(string key, string group, string title, string defaultPath)
        {
            Key = key; Group = group; Title = title; DefaultPath = defaultPath;
        }

        public string Key { get; private set; }
        public string Group { get; private set; }
        public string Title { get; private set; }
        public string DefaultPath { get; private set; }
    }

    /// <summary>A replaced image as stored in dbo.BrandImages.</summary>
    public sealed class FTQuiz2_BrandImage
    {
        public string SlotKey { get; set; }
        public string ImagePath { get; set; }
    }

    public static class FTQuiz2_BrandImages
    {
        private const string CacheKey = "FTQuiz2_BrandImages";

        public static readonly FTQuiz2_BrandSlot[] Slots =
        {
            new FTQuiz2_BrandSlot("logo", "Logos", "Header and login logo", "FTQuiz2_Media/Brand/mogu-mogu-logo.svg"),
            new FTQuiz2_BrandSlot("logo-white", "Logos", "White logo (footer and sign-in)", "FTQuiz2_Media/Brand/mogu-mogu-logo-white.png"),
            new FTQuiz2_BrandSlot("home-story", "Home", "Our story card bottle", "FTQuiz2_Media/Chew/chew-peach.png"),
            new FTQuiz2_BrandSlot("home-lineup-1", "Home", "Lineup bottle 1", "FTQuiz2_Media/Chew/chew-melon.png"),
            new FTQuiz2_BrandSlot("home-lineup-2", "Home", "Lineup bottle 2", "FTQuiz2_Media/Chew/chew-mango.png"),
            new FTQuiz2_BrandSlot("home-lineup-3", "Home", "Lineup bottle 3", "FTQuiz2_Media/Chew/chew-lychee.png"),
            new FTQuiz2_BrandSlot("home-lineup-4", "Home", "Lineup bottle 4", "FTQuiz2_Media/Chew/chew-peach.png"),
            new FTQuiz2_BrandSlot("home-mission", "Home", "Mission card bottle", "FTQuiz2_Media/Chew/chew-mango.png"),
            new FTQuiz2_BrandSlot("home-vision", "Home", "Vision card bottle", "FTQuiz2_Media/Chew/chew-melon.png"),
            new FTQuiz2_BrandSlot("story-hand", "Our Story", "Hand holding a bottle", "FTQuiz2_Media/Story/hand-passionfruit.png"),
            new FTQuiz2_BrandSlot("story-coconut", "Our Story", "First feature bottle", "FTQuiz2_Media/Story/coconut.png"),
            new FTQuiz2_BrandSlot("story-grape", "Our Story", "Second feature bottle", "FTQuiz2_Media/Story/grape.png"),
            new FTQuiz2_BrandSlot("about-pop", "About Us", "Opening pop-out bottle", "FTQuiz2_Media/Story/strawberry.png"),
            new FTQuiz2_BrandSlot("about-back", "About Us", "Story collage, back", "FTQuiz2_Media/Story/lychee.png"),
            new FTQuiz2_BrandSlot("about-front", "About Us", "Story collage, front", "FTQuiz2_Media/Chew/chew-melon.png"),
            new FTQuiz2_BrandSlot("about-side", "About Us", "Story collage, side", "FTQuiz2_Media/Story/strawberry.png"),
            new FTQuiz2_BrandSlot("about-contact", "About Us", "Contact section bottle", "FTQuiz2_Media/Story/mango.png")
        };

        /// <summary>The replaced paths by slot key, read once per request.</summary>
        public static Dictionary<string, string> Overrides()
        {
            HttpContext http = HttpContext.Current;
            var map = http == null ? null : http.Items[CacheKey] as Dictionary<string, string>;
            if (map != null) { return map; }

            map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                using (var db = new FTQuiz2_Db())
                {
                    foreach (FTQuiz2_BrandImage row in db.Query<FTQuiz2_BrandImage>("usp_BrandImage_GetAll"))
                    {
                        map[row.SlotKey] = row.ImagePath;
                    }
                }
            }
            catch (Exception)
            {
                // Database down or the upgrade script not run yet: the pages keep their original pictures.
            }

            if (http != null) { http.Items[CacheKey] = map; }
            return map;
        }

        /// <summary>True when the slot shows an uploaded picture that is still on disk.</summary>
        public static bool IsCustom(string key)
        {
            string path;
            return Overrides().TryGetValue(key, out path) && FTQuiz2_ImagePath.Resolve(path).Length > 0;
        }

        /// <summary>URL of the uploaded picture, else the original file, else "".</summary>
        public static string Url(string key)
        {
            string path;
            if (Overrides().TryGetValue(key, out path))
            {
                string custom = FTQuiz2_ImagePath.Resolve(path);
                if (custom.Length > 0) { return custom; }
            }

            FTQuiz2_BrandSlot slot = Slots.FirstOrDefault(s => s.Key == key);
            return slot == null ? string.Empty : FTQuiz2_ImagePath.Resolve(slot.DefaultPath);
        }

        public static void Save(string key, string path)
        {
            using (var db = new FTQuiz2_Db())
            {
                db.Execute("usp_BrandImage_Save", FTQuiz2_Db.P("@SlotKey", key), FTQuiz2_Db.P("@ImagePath", path));
            }
        }

        public static void Reset(string key)
        {
            using (var db = new FTQuiz2_Db())
            {
                db.Execute("usp_BrandImage_Reset", FTQuiz2_Db.P("@SlotKey", key));
            }
        }
    }
}
