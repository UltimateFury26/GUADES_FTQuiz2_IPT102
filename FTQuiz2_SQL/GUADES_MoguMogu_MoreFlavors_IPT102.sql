/* =====================================================================
   MoguMogu_DB - ADD THE REMAINING FLAVOURS
   Run AFTER GUADES_MoguMogu_ProductColorUpgrade_IPT102.sql. Re-runnable:
   a product whose name already exists is skipped.
   Grapefruit and Passion Fruit are saved as DRAFTS (no clean bottle photo
   in FTQuiz2_Media). Upload one in Admin > Products, then Publish.
   ===================================================================== */
USE MoguMogu_DB;
GO

INSERT INTO dbo.Products (ProductName, Flavor, ShortDescription, ImagePath, SortOrder, IsPublished, BackgroundColor, CreatedAt)
SELECT v.ProductName, v.Flavor, v.ShortDescription, v.ImagePath, v.SortOrder, v.IsPublished, v.BackgroundColor, SYSDATETIME()
FROM (VALUES
    (N'Mogu Mogu Apple', N'Apple', N'A crisp apple flavoured drink with chewy nata de coco.', N'FTQuiz2_Media/Products/product-apple.png', 50, 1, N'#F8EBB8'),
    (N'Mogu Mogu Blackcurrant', N'Blackcurrant', N'A bold, tangy blackcurrant flavoured drink with chewy nata de coco.', N'FTQuiz2_Media/Products/product-blackcurrant.png', 60, 1, N'#BFE3F5'),
    (N'Mogu Mogu Bubble Gum', N'Bubble Gum', N'A playful bubble gum flavoured drink with chewy nata de coco.', N'FTQuiz2_Media/Products/product-bubblegum.png', 70, 1, N'#C4EEF0'),
    (N'Mogu Mogu Coconut', N'Coconut', N'A smooth coconut flavoured drink with chewy nata de coco.', N'FTQuiz2_Media/Products/product-coconut.png', 80, 1, N'#DCEFD2'),
    (N'Mogu Mogu Cotton Candy', N'Cotton Candy', N'A sweet cotton candy flavoured drink with chewy nata de coco.', N'FTQuiz2_Media/Products/product-cotton-candy.png', 90, 1, N'#E9D3EE'),
    (N'Mogu Mogu Grape', N'Grape', N'A juicy grape flavoured drink with chewy nata de coco.', N'FTQuiz2_Media/Products/product-grape.png', 100, 1, N'#E8CBE3'),
    (N'Mogu Mogu Pink Guava', N'Pink Guava', N'A tropical pink guava flavoured drink with chewy nata de coco.', N'FTQuiz2_Media/Products/product-pink-guava.png', 110, 1, N'#FAD0CC'),
    (N'Mogu Mogu Orange', N'Orange', N'A zesty orange flavoured drink with chewy nata de coco.', N'FTQuiz2_Media/Products/product-orange.png', 120, 1, N'#FFDDB0'),
    (N'Mogu Mogu Pineapple', N'Pineapple', N'A sunny pineapple flavoured drink with chewy nata de coco.', N'FTQuiz2_Media/Products/product-pineapple.png', 130, 1, N'#FFF0A8'),
    (N'Mogu Mogu Strawberry', N'Strawberry', N'A sweet strawberry flavoured drink with chewy nata de coco.', N'FTQuiz2_Media/Products/product-strawberry.png', 140, 1, N'#FBC9D2'),
    (N'Mogu Mogu Yogurt', N'Yogurt', N'A sweet and tangy yogurt flavoured drink with chewy nata de coco.', N'FTQuiz2_Media/Products/product-yogurt.png', 150, 1, N'#DDF0F8'),
    (N'Mogu Mogu Grapefruit', N'Grapefruit', N'A bright grapefruit flavoured drink with chewy nata de coco.', NULL, 160, 0, N'#FFD3C4'),
    (N'Mogu Mogu Passion Fruit', N'Passion Fruit', N'A tropical passion fruit flavoured drink with chewy nata de coco.', NULL, 170, 0, N'#FFE29A')
) AS v (ProductName, Flavor, ShortDescription, ImagePath, SortOrder, IsPublished, BackgroundColor)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Products p WHERE p.ProductName = v.ProductName);
GO

SELECT ProductName, ImagePath, IsPublished FROM dbo.Products ORDER BY SortOrder, ProductId;
GO
