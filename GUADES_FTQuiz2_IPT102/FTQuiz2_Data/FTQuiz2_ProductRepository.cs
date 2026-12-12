using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using GUADES_FTQuiz2_IPT102.FTQuiz2_Models;

namespace GUADES_FTQuiz2_IPT102.FTQuiz2_Data
{
    /// <summary>
    /// Product catalogue on Entity Framework: LINQ over the Products DbSet, saved with SaveChanges().
    /// Public pages call GetPublishedProducts / GetPublishedProductById; the admin pages call GetProducts
    /// (published and unpublished). Pass null (never "") for imagePath when no new file was uploaded.
    /// BackgroundColor on update: null keeps the stored colour, "" clears it (automatic), "#RRGGBB" sets it.
    /// The four gallery pictures (Image500Path, FruitImagePath, ColdImagePath, WideImagePath) follow the same rule as
    /// ImagePath plus one more: null keeps the stored path, "" removes the picture, any other value sets it.
    /// </summary>
    public class FTQuiz2_ProductRepository
    {
        private const int SortOrderStep = 10;

        private readonly FTQuiz2_Db _db;

        public FTQuiz2_ProductRepository() : this(new FTQuiz2_Db()) { }
        public FTQuiz2_ProductRepository(FTQuiz2_Db db) { _db = db; }

        private DbSet<FTQuiz2_Product> Products { get { return _db.Context.Products; } }

        /// <summary>Admin list: every product, in display order.</summary>
        public List<FTQuiz2_Product> GetProducts()
        {
            return Products.AsNoTracking()
                .OrderBy(p => p.SortOrder).ThenBy(p => p.ProductId)
                .ToList();
        }

        /// <summary>Public catalogue: published products only, in display order.</summary>
        public List<FTQuiz2_Product> GetPublishedProducts()
        {
            return Products.AsNoTracking()
                .Where(p => p.IsPublished)
                .OrderBy(p => p.SortOrder).ThenBy(p => p.ProductId)
                .ToList();
        }

        /// <summary>Admin lookup: any product, or null.</summary>
        public FTQuiz2_Product GetProductById(int productId)
        {
            return Products.AsNoTracking().FirstOrDefault(p => p.ProductId == productId);
        }

        /// <summary>Public lookup: the product only when it is published (an unpublished id gives null).</summary>
        public FTQuiz2_Product GetPublishedProductById(int productId)
        {
            FTQuiz2_Product product = GetProductById(productId);
            return (product != null && product.IsPublished) ? product : null;
        }

        /// <summary>Adds a product and returns its new ProductId. A null sortOrder places it last.</summary>
        public int InsertProduct(FTQuiz2_Product product, int? sortOrder)
        {
            string name = FTQuiz2_Db.NullIfBlank(product.ProductName);
            if (name == null) { throw new ArgumentException("Product name is required.", "product"); }

            int order = sortOrder ?? ((Products.Max(p => (int?)p.SortOrder) ?? 0) + SortOrderStep);

            var row = new FTQuiz2_Product
            {
                ProductName = name,
                Flavor = FTQuiz2_Db.NullIfBlank(product.Flavor),
                ShortDescription = product.ShortDescription,
                FullDescription = product.FullDescription,
                ImagePath = product.ImagePath,
                SortOrder = order,
                IsPublished = product.IsPublished,
                BackgroundColor = FTQuiz2_Db.NullIfBlank(product.BackgroundColor),
                Image500Path = FTQuiz2_Db.NullIfBlank(product.Image500Path),
                FruitImagePath = FTQuiz2_Db.NullIfBlank(product.FruitImagePath),
                ColdImagePath = FTQuiz2_Db.NullIfBlank(product.ColdImagePath),
                WideImagePath = FTQuiz2_Db.NullIfBlank(product.WideImagePath),
                CreatedAt = FTQuiz2_Db.Now()
            };

            Products.Add(row);
            _db.Context.SaveChanges();      // EF writes the INSERT and fills in ProductId
            return row.ProductId;
        }

        /// <summary>Returns rows affected (0 = the product no longer exists). Status and order are updated too.</summary>
        public int UpdateProduct(FTQuiz2_Product product, int? sortOrder)
        {
            string name = FTQuiz2_Db.NullIfBlank(product.ProductName);
            if (name == null) { throw new ArgumentException("Product name is required.", "product"); }

            FTQuiz2_Product row = Products.FirstOrDefault(p => p.ProductId == product.ProductId);
            if (row == null) { return 0; }

            row.ProductName = name;
            row.Flavor = FTQuiz2_Db.NullIfBlank(product.Flavor);
            row.ShortDescription = product.ShortDescription;
            row.FullDescription = product.FullDescription;
            row.IsPublished = product.IsPublished;

            // null = keep the stored value.
            if (product.ImagePath != null) { row.ImagePath = product.ImagePath; }
            if (sortOrder.HasValue) { row.SortOrder = sortOrder.Value; }

            // null = keep, "" = clear / remove, anything else = set.
            if (product.BackgroundColor != null) { row.BackgroundColor = FTQuiz2_Db.NullIfBlank(product.BackgroundColor); }
            if (product.Image500Path != null) { row.Image500Path = FTQuiz2_Db.NullIfBlank(product.Image500Path); }
            if (product.FruitImagePath != null) { row.FruitImagePath = FTQuiz2_Db.NullIfBlank(product.FruitImagePath); }
            if (product.ColdImagePath != null) { row.ColdImagePath = FTQuiz2_Db.NullIfBlank(product.ColdImagePath); }
            if (product.WideImagePath != null) { row.WideImagePath = FTQuiz2_Db.NullIfBlank(product.WideImagePath); }

            row.UpdatedAt = FTQuiz2_Db.Now();
            _db.Context.SaveChanges();
            return 1;
        }

        public int SetPublished(int productId, bool isPublished)
        {
            FTQuiz2_Product row = Products.FirstOrDefault(p => p.ProductId == productId);
            if (row == null) { return 0; }

            row.IsPublished = isPublished;
            row.UpdatedAt = FTQuiz2_Db.Now();
            _db.Context.SaveChanges();
            return 1;
        }

        public int SetSortOrder(int productId, int sortOrder)
        {
            FTQuiz2_Product row = Products.FirstOrDefault(p => p.ProductId == productId);
            if (row == null) { return 0; }

            row.SortOrder = sortOrder;
            row.UpdatedAt = FTQuiz2_Db.Now();
            _db.Context.SaveChanges();
            return 1;
        }

        public int DeleteProduct(int productId)
        {
            FTQuiz2_Product row = Products.FirstOrDefault(p => p.ProductId == productId);
            if (row == null) { return 0; }

            Products.Remove(row);
            _db.Context.SaveChanges();
            return 1;
        }
    }
}
