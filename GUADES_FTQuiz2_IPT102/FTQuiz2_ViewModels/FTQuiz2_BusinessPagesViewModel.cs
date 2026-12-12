using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using GUADES_FTQuiz2_IPT102.FTQuiz2_Helpers;
using GUADES_FTQuiz2_IPT102.FTQuiz2_Models;

namespace GUADES_FTQuiz2_IPT102.FTQuiz2_ViewModels
{
    /// <summary>
    /// Small formatting rules shared by the business pages (About, Products, Contact, Owners).
    /// Everything here is about showing database values safely: nothing is invented and nothing unsafe is rendered.
    /// </summary>
    public static class FTQuiz2_BusinessFormat
    {
        // No quotes, commas, colons, query characters or spaces: a value that passes cannot add a second
        // recipient, a subject or a body to a mailto: link.
        private static readonly Regex SafeEmailPattern =
            new Regex(@"^[^@\s<>""',;:?&]+@[^@\s<>""',;:?&]+\.[^@\s<>""',;:?&]+$", RegexOptions.Compiled);

        /// <summary>The email when it is a plain address safe for a mailto: link, otherwise "".</summary>
        public static string SafeEmail(string email)
        {
            string value = (email ?? string.Empty).Trim();
            return SafeEmailPattern.IsMatch(value) ? value : string.Empty;
        }

        /// <summary>
        /// True for text the seed data marks as an editable placeholder, such as "[Owner name - to be completed]".
        /// Such text is shown as stored, with a visible "placeholder" label, never presented as a verified fact.
        /// </summary>
        public static bool IsPlaceholder(string text)
        {
            string value = (text ?? string.Empty).Trim();
            return value.Length > 2 && value[0] == '[' && value[value.Length - 1] == ']';
        }

        /// <summary>A link for display: no scheme and no trailing slash ("facebook.com/mogumogu").</summary>
        public static string DisplayUrl(string url)
        {
            string value = (url ?? string.Empty).Trim();
            int scheme = value.IndexOf("://", StringComparison.Ordinal);
            if (scheme >= 0) { value = value.Substring(scheme + 3); }
            return value.TrimEnd('/');
        }

        /// <summary>First letter of a name for a picture placeholder ("M" when there is none).</summary>
        public static string Initial(string name)
        {
            string value = (name ?? string.Empty).Trim().TrimStart('[', ' ');
            return value.Length == 0 ? "M" : value.Substring(0, 1).ToUpperInvariant();
        }

        private static readonly Regex HexColorPattern = new Regex(@"^#[0-9A-Fa-f]{6}$", RegexOptions.Compiled);

        /// <summary>The colour as upper-case "#RRGGBB" when it is a plain hex colour, otherwise "" (safe to put in a style attribute).</summary>
        public static string SafeColor(string color)
        {
            string value = (color ?? string.Empty).Trim();
            return HexColorPattern.IsMatch(value) ? value.ToUpperInvariant() : string.Empty;
        }

        /// <summary>True for a dark "#RRGGBB" colour (perceived brightness below about 55%), so text on it should be light.</summary>
        public static bool IsDarkColor(string color)
        {
            string value = SafeColor(color);
            if (value.Length == 0) { return false; }

            int r = Convert.ToInt32(value.Substring(1, 2), 16);
            int g = Convert.ToInt32(value.Substring(3, 2), 16);
            int b = Convert.ToInt32(value.Substring(5, 2), 16);
            return (r * 299 + g * 587 + b * 114) / 1000 < 140;
        }

        /// <summary>
        /// A stronger version of a pastel "#RRGGBB" (same hue, at least the given saturation, fixed lightness),
        /// for the coloured gallery panels of the product page. "" when the colour is not a plain hex colour.
        /// </summary>
        public static string ToneColor(string color, double minSaturation, double lightness)
        {
            string value = SafeColor(color);
            if (value.Length == 0) { return string.Empty; }

            double r = Convert.ToInt32(value.Substring(1, 2), 16) / 255.0;
            double g = Convert.ToInt32(value.Substring(3, 2), 16) / 255.0;
            double b = Convert.ToInt32(value.Substring(5, 2), 16) / 255.0;

            double max = Math.Max(r, Math.Max(g, b)), min = Math.Min(r, Math.Min(g, b));
            double h = 0, s = 0, l = (max + min) / 2;
            double d = max - min;
            if (d > 0)
            {
                s = l > .5 ? d / (2 - max - min) : d / (max + min);
                if (max == r) { h = (g - b) / d + (g < b ? 6 : 0); }
                else if (max == g) { h = (b - r) / d + 2; }
                else { h = (r - g) / d + 4; }
                h /= 6;
            }

            s = Math.Max(s, minSaturation);
            l = lightness;

            double q = l < .5 ? l * (1 + s) : l + s - l * s;
            double p = 2 * l - q;
            return "#" + Hex(HueToRgb(p, q, h + 1.0 / 3)) + Hex(HueToRgb(p, q, h)) + Hex(HueToRgb(p, q, h - 1.0 / 3));
        }

        private static double HueToRgb(double p, double q, double t)
        {
            if (t < 0) { t += 1; }
            if (t > 1) { t -= 1; }
            if (t < 1.0 / 6) { return p + (q - p) * 6 * t; }
            if (t < .5) { return q; }
            if (t < 2.0 / 3) { return p + (q - p) * (2.0 / 3 - t) * 6; }
            return p;
        }

        private static string Hex(double channel)
        {
            int v = (int)Math.Round(Math.Max(0, Math.Min(1, channel)) * 255);
            return v.ToString("X2");
        }

        /// <summary>Turns a product row into the card the pages draw (the same card the homepage uses).</summary>
        public static FTQuiz2_ProductCardView ToCard(FTQuiz2_Product product)
        {
            return new FTQuiz2_ProductCardView
            {
                ProductId = product.ProductId,
                Name = product.ProductName,
                Flavor = product.Flavor ?? string.Empty,
                ShortDescription = product.ShortDescription ?? string.Empty,
                FullDescription = product.FullDescription ?? string.Empty,
                ImageUrl = FTQuiz2_ImagePath.Resolve(product.ImagePath),
                Image500Url = FTQuiz2_ImagePath.Resolve(product.Image500Path),
                BackgroundColor = SafeColor(product.BackgroundColor)
            };
        }
    }

    /// <summary>Our Story page: the business profile record (usp_BusinessProfile_Get).</summary>
    public class FTQuiz2_AboutViewModel
    {
        public string BusinessName { get; set; }
        public string Tagline { get; set; }
        public string BrandStory { get; set; }
        public string Mission { get; set; }
        public string Vision { get; set; }

        /// <summary>The About picture, or the hero picture when no About picture is set; empty when neither exists on disk.</summary>
        public string ImageUrl { get; set; }

        public FTQuiz2_AboutViewModel()
        {
            BusinessName = "Mogu Mogu";
            Tagline = string.Empty;
            BrandStory = string.Empty;
            Mission = string.Empty;
            Vision = string.Empty;
            ImageUrl = string.Empty;
        }

        public bool HasStory { get { return BrandStory.Length > 0; } }
        public bool StoryIsPlaceholder { get { return FTQuiz2_BusinessFormat.IsPlaceholder(BrandStory); } }
        public bool HasHighlights { get { return Mission.Length > 0 || Vision.Length > 0; } }
    }

    /// <summary>Products page: published products only, in display order.</summary>
    public class FTQuiz2_ProductsIndexViewModel
    {
        public string BusinessName { get; set; }
        public List<FTQuiz2_ProductCardView> Products { get; set; }

        public FTQuiz2_ProductsIndexViewModel()
        {
            BusinessName = "Mogu Mogu";
            Products = new List<FTQuiz2_ProductCardView>();
        }
    }

    /// <summary>One published product, plus a few other published products to browse next.</summary>
    public class FTQuiz2_ProductDetailsViewModel
    {
        public const int OtherProductLimit = 3;

        /// <summary>Where the Checkout button goes (the same Lazada store the homepage links to).</summary>
        public const string LazadaUrl = "https://www.lazada.com.ph/shop/gold-river-ph";

        /// <summary>Default panel colours when the product has no background colour set.</summary>
        private const string DefaultMainColor = "#B36FBB";
        private const string DefaultDeepColor = "#B5105E";

        public string BusinessName { get; set; }
        public FTQuiz2_ProductCardView Product { get; set; }
        public List<FTQuiz2_ProductCardView> OtherProducts { get; set; }

        /// <summary>Every published product in display order, the current one included (the Flavor picker).</summary>
        public List<FTQuiz2_ProductCardView> AllProducts { get; set; }

        /// <summary>Wide lifestyle picture under the gallery (Products.WideImagePath, else the brand hero photo); empty when neither is on disk.</summary>
        public string LifestyleImageUrl { get; set; }

        /// <summary>Square "fruit splash" picture for this flavour (Products.FruitImagePath, set in Admin); empty when not set or not on disk.</summary>
        public string FruitImageUrl { get; set; }

        /// <summary>Square "Enjoy me cold!" picture for this flavour (Products.ColdImagePath, set in Admin); empty when not set or not on disk.</summary>
        public string ColdImageUrl { get; set; }

        public FTQuiz2_ProductDetailsViewModel()
        {
            BusinessName = "Mogu Mogu";
            OtherProducts = new List<FTQuiz2_ProductCardView>();
            AllProducts = new List<FTQuiz2_ProductCardView>();
            LifestyleImageUrl = string.Empty;
            FruitImageUrl = string.Empty;
            ColdImageUrl = string.Empty;
        }

        /// <summary>Big gallery panel colour: the product colour made bolder (like the purple Grape panel on mogumogu.com).</summary>
        public string MainPanelColor
        {
            get
            {
                string tone = FTQuiz2_BusinessFormat.ToneColor(Product.BackgroundColor, .42, .6);
                return tone.Length > 0 ? tone : DefaultMainColor;
            }
        }

        /// <summary>Small gallery tiles colour: a deep shade of the same hue (the magenta tiles on mogumogu.com).</summary>
        public string DeepPanelColor
        {
            get
            {
                string tone = FTQuiz2_BusinessFormat.ToneColor(Product.BackgroundColor, .8, .38);
                return tone.Length > 0 ? tone : DefaultDeepColor;
            }
        }

        /// <summary>True when at least one size has its own picture, so the 500 ML option is a real picture swap.</summary>
        public bool Has500Picture { get { return !string.IsNullOrEmpty(Product.Image500Url); } }

        /// <summary>The long description when there is one, otherwise the short one; empty when neither exists.</summary>
        public string Description
        {
            get
            {
                return Product.FullDescription.Length > 0 ? Product.FullDescription : Product.ShortDescription;
            }
        }
    }

    /// <summary>Contact page: the contact information record (usp_ContactInfo_Get). Empty values are not drawn.</summary>
    public class FTQuiz2_ContactViewModel
    {
        public string BusinessName { get; set; }
        public string Email { get; set; }
        public string PhoneDisplay { get; set; }
        public string PhoneHref { get; set; }       // digits and + only, for tel:
        public string Address { get; set; }
        public string FacebookUrl { get; set; }     // empty unless a real http/https address
        public string InstagramUrl { get; set; }

        public FTQuiz2_ContactViewModel()
        {
            BusinessName = "Mogu Mogu";
            Email = string.Empty;
            PhoneDisplay = string.Empty;
            PhoneHref = string.Empty;
            Address = string.Empty;
            FacebookUrl = string.Empty;
            InstagramUrl = string.Empty;
        }

        public bool HasContact
        {
            get
            {
                return Email.Length > 0 || PhoneDisplay.Length > 0 || Address.Length > 0
                    || FacebookUrl.Length > 0 || InstagramUrl.Length > 0;
            }
        }

        public bool HasLinks { get { return FacebookUrl.Length > 0 || InstagramUrl.Length > 0; } }
    }

    /// <summary>One owner / company representative as the Owners page draws them.</summary>
    public class FTQuiz2_OwnerCardView
    {
        public int OwnerId { get; set; }
        public string FullName { get; set; }
        public string Position { get; set; }        // empty when none
        public string Bio { get; set; }             // empty when none
        public string Email { get; set; }           // empty unless a safe address
        public string PhotoUrl { get; set; }        // empty when there is no photo on disk
        public bool IsPlaceholder { get; set; }     // the record still holds the seed's "to be completed" text

        public string Initial { get { return FTQuiz2_BusinessFormat.Initial(FullName); } }
    }

    /// <summary>
    /// About Us page: the contact information record plus the owner records, on one page.
    /// This replaces the separate Contact and Owners / Company pages, the way the real Mogu Mogu
    /// site keeps its story, people and contact details together.
    /// </summary>
    public class FTQuiz2_AboutUsViewModel
    {
        public string BusinessName { get; set; }
        public string Tagline { get; set; }
        public string BrandStory { get; set; }
        public string HeroImageUrl { get; set; }

        public bool HasBrandStory { get { return BrandStory.Length > 0 && !FTQuiz2_BusinessFormat.IsPlaceholder(BrandStory); } }

        // ---- contact information (usp_ContactInfo_Get) ----
        public string Email { get; set; }
        public string PhoneDisplay { get; set; }
        public string PhoneHref { get; set; }       // digits and + only, for tel:
        public string Address { get; set; }
        public string FacebookUrl { get; set; }     // empty unless a real http/https address
        public string InstagramUrl { get; set; }

        // ---- owners (usp_Owner_GetAll) ----
        public List<FTQuiz2_OwnerCardView> Owners { get; set; }

        public FTQuiz2_AboutUsViewModel()
        {
            BusinessName = "Mogu Mogu";
            Tagline = string.Empty;
            BrandStory = string.Empty;
            HeroImageUrl = string.Empty;
            Email = string.Empty;
            PhoneDisplay = string.Empty;
            PhoneHref = string.Empty;
            Address = string.Empty;
            FacebookUrl = string.Empty;
            InstagramUrl = string.Empty;
            Owners = new List<FTQuiz2_OwnerCardView>();
        }

        public bool HasContact
        {
            get
            {
                return Email.Length > 0 || PhoneDisplay.Length > 0 || Address.Length > 0
                    || FacebookUrl.Length > 0 || InstagramUrl.Length > 0;
            }
        }

        public bool HasOwners { get { return Owners.Count > 0; } }

        public bool HasPlaceholders
        {
            get
            {
                foreach (FTQuiz2_OwnerCardView owner in Owners)
                {
                    if (owner.IsPlaceholder) { return true; }
                }
                return false;
            }
        }
    }

    /// <summary>Owners / Company page: owner records (usp_Owner_GetAll), in display order.</summary>
    public class FTQuiz2_OwnersViewModel
    {
        public string BusinessName { get; set; }
        public List<FTQuiz2_OwnerCardView> Owners { get; set; }

        public FTQuiz2_OwnersViewModel()
        {
            BusinessName = "Mogu Mogu";
            Owners = new List<FTQuiz2_OwnerCardView>();
        }

        public bool HasPlaceholders
        {
            get
            {
                foreach (FTQuiz2_OwnerCardView owner in Owners)
                {
                    if (owner.IsPlaceholder) { return true; }
                }
                return false;
            }
        }
    }
}
