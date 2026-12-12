using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using GUADES_FTQuiz2_IPT102.FTQuiz2_Models;

namespace GUADES_FTQuiz2_IPT102.FTQuiz2_ViewModels
{
    /// <summary>
    /// Manage Products page: the admin list (published and unpublished) and the add/edit form.
    /// Same class is the Razor model and the POST model of Save, like the Manage Content editors, so the
    /// field names stay plain ("ProductName") and the DataAnnotations also drive the browser-side checks.
    /// </summary>
    public class FTQuiz2_ManageProductsViewModel : FTQuiz2_EditorViewModelBase
    {
        public List<FTQuiz2_Product> Products { get; set; }

        // ---- form fields ----
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Enter the product name.")]
        [StringLength(FTQuiz2_ContentFormat.ProductNameMax, ErrorMessage = "The product name can be up to 100 characters.")]
        public string ProductName { get; set; }

        [StringLength(FTQuiz2_ContentFormat.FlavorMax, ErrorMessage = "The flavor can be up to 50 characters.")]
        public string Flavor { get; set; }

        [StringLength(FTQuiz2_ContentFormat.ShortDescriptionMax, ErrorMessage = "The short description can be up to 250 characters.")]
        public string ShortDescription { get; set; }

        [StringLength(FTQuiz2_ContentFormat.FullDescriptionMax, ErrorMessage = "The full description can be up to 4000 characters.")]
        public string FullDescription { get; set; }

        [RegularExpression(FTQuiz2_ContentFormat.SortOrderPattern, ErrorMessage = FTQuiz2_ContentFormat.SortOrderMessage)]
        public string SortOrder { get; set; }

        public bool IsPublished { get; set; }

        // Background colour of the product's slide on the Products page, as "#RRGGBB".
        // "Use automatic" leaves the colour unset and the site falls back to its default pastel rotation.
        [RegularExpression(@"^#[0-9A-Fa-f]{6}$", ErrorMessage = "Pick a background colour from the colour picker.")]
        public string BackgroundColor { get; set; }

        public bool UseDefaultBackground { get; set; }

        // "Remove this picture" tick boxes of the four gallery pictures (the uploads themselves arrive as separate
        // HttpPostedFileBase arguments of Save: image500, fruitImage, coldImage, wideImage).
        public bool Remove500 { get; set; }
        public bool RemoveFruit { get; set; }
        public bool RemoveCold { get; set; }
        public bool RemoveWide { get; set; }

        /// <summary>The four gallery picture fields the form draws (filled by the controller; display only, never posted back).</summary>
        public List<FTQuiz2_GallerySlotView> GallerySlots { get; set; }

        public const string DefaultPickerColor = "#FDE3A3";

        public FTQuiz2_ManageProductsViewModel()
        {
            Products = new List<FTQuiz2_Product>();
            GallerySlots = new List<FTQuiz2_GallerySlotView>();
            IsPublished = true;
            UseDefaultBackground = true;
        }

        /// <summary>Value the colour picker opens with (it needs a valid colour even when the background is automatic).</summary>
        public string PickerColor
        {
            get
            {
                string safe = FTQuiz2_BusinessFormat.SafeColor(BackgroundColor);
                return safe.Length > 0 ? safe : DefaultPickerColor;
            }
        }

        public string FormTitle { get { return IsEdit ? "Edit product" : "Add a product"; } }

        public string ImageHint
        {
            get
            {
                return IsEdit
                    ? "JPG, PNG or GIF, up to 5 MB. Leave empty to keep the current image."
                    : "JPG, PNG or GIF, up to 5 MB.";
            }
        }

        /// <summary>"4 products, 3 published"; empty when the list could not be loaded.</summary>
        public string CountText
        {
            get
            {
                if (LoadFailed) { return string.Empty; }

                int published = 0;
                foreach (FTQuiz2_Product product in Products)
                {
                    if (product.IsPublished) { published++; }
                }

                string noun = Products.Count == 1 ? "1 product" : Products.Count + " products";
                return noun + ", " + published + " published";
            }
        }

        public string StatusText(bool isPublished) { return isPublished ? "Published" : "Draft"; }
        public string StatusBadgeClass(bool isPublished) { return isPublished ? "badge badge-active" : "badge badge-user"; }
    }
}

namespace GUADES_FTQuiz2_IPT102.FTQuiz2_ViewModels
{
    /// <summary>One gallery picture field of the Manage Products form (500 ML bottle, fruit splash, "Enjoy me cold!", wide photo).</summary>
    public class FTQuiz2_GallerySlotView
    {
        public string Title { get; set; }          // label above the field
        public string Hint { get; set; }           // what the picture is for and what size works best
        public string FileName { get; set; }       // name of the file input (matches the Save argument)
        public string RemoveName { get; set; }     // name of the "Remove" tick box (matches a Remove... property)
        public string CssClass { get; set; }       // shape of the preview: gallery-slot--bottle / --square / --wide
        public string CurrentUrl { get; set; }     // current picture on disk, or empty
        public bool HasStored { get; set; }        // a path is stored in the database (even if the file is missing)
        public bool RemoveChecked { get; set; }    // the "Remove" box was ticked on the post that is being redisplayed
    }
}
