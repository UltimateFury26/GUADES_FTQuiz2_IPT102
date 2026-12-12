/* =====================================================================
   MoguMogu_DB - PRODUCT PAGE PICTURES UPGRADE
   Run AFTER GUADES_MoguMogu_MoreFlavors_IPT102.sql. Re-runnable.

   Moves the extra product-page pictures into the database so the Admin can add, replace
   and remove them in Manage Products (they used to be found by file name on disk):
     Image500Path    NVARCHAR(260) NULL  500 ML bottle picture (no picture = no 500 ML size button)
     FruitImagePath  NVARCHAR(260) NULL  square "fruit splash" picture
     ColdImagePath   NVARCHAR(260) NULL  square "Enjoy me cold!" picture
     WideImagePath   NVARCHAR(260) NULL  wide lifestyle photo under the gallery

   Procedures replaced: usp_Product_GetAll / GetPublished / GetById / Insert / Update.
   usp_Product_Update, for each of the four columns:
       NULL = keep the stored path, N'' = remove the picture, any other value = the new path.

   The backfill at the bottom fills the four columns for the products that already exist, using the
   same pictures the site was showing before (only where a column is still NULL).
   ===================================================================== */
USE MoguMogu_DB;
GO

IF COL_LENGTH(N'dbo.Products', N'Image500Path')   IS NULL ALTER TABLE dbo.Products ADD Image500Path   NVARCHAR(260) NULL;
IF COL_LENGTH(N'dbo.Products', N'FruitImagePath') IS NULL ALTER TABLE dbo.Products ADD FruitImagePath NVARCHAR(260) NULL;
IF COL_LENGTH(N'dbo.Products', N'ColdImagePath')  IS NULL ALTER TABLE dbo.Products ADD ColdImagePath  NVARCHAR(260) NULL;
IF COL_LENGTH(N'dbo.Products', N'WideImagePath')  IS NULL ALTER TABLE dbo.Products ADD WideImagePath  NVARCHAR(260) NULL;
GO

/* ---------- Readers: same rows as before plus the four picture columns ---------- */
CREATE OR ALTER PROCEDURE dbo.usp_Product_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ProductId, ProductName, Flavor, ShortDescription, FullDescription, ImagePath,
           SortOrder, IsPublished, CreatedAt, UpdatedAt, BackgroundColor,
           Image500Path, FruitImagePath, ColdImagePath, WideImagePath
    FROM   dbo.Products
    ORDER BY SortOrder, ProductId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Product_GetPublished
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ProductId, ProductName, Flavor, ShortDescription, FullDescription, ImagePath,
           SortOrder, IsPublished, CreatedAt, UpdatedAt, BackgroundColor,
           Image500Path, FruitImagePath, ColdImagePath, WideImagePath
    FROM   dbo.Products
    WHERE  IsPublished = 1
    ORDER BY SortOrder, ProductId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Product_GetById
    @ProductId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ProductId, ProductName, Flavor, ShortDescription, FullDescription, ImagePath,
           SortOrder, IsPublished, CreatedAt, UpdatedAt, BackgroundColor,
           Image500Path, FruitImagePath, ColdImagePath, WideImagePath
    FROM   dbo.Products
    WHERE  ProductId = @ProductId;
END
GO

/* ---------- Writers ---------- */
CREATE OR ALTER PROCEDURE dbo.usp_Product_Insert
    @ProductName      NVARCHAR(100),
    @Flavor           NVARCHAR(50)  = NULL,
    @ShortDescription NVARCHAR(250) = NULL,
    @FullDescription  NVARCHAR(MAX) = NULL,
    @ImagePath        NVARCHAR(260) = NULL,
    @SortOrder        INT           = NULL,
    @IsPublished      BIT           = 1,
    @BackgroundColor  NVARCHAR(7)   = NULL,
    @Image500Path     NVARCHAR(260) = NULL,
    @FruitImagePath   NVARCHAR(260) = NULL,
    @ColdImagePath    NVARCHAR(260) = NULL,
    @WideImagePath    NVARCHAR(260) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF LEN(LTRIM(RTRIM(ISNULL(@ProductName, N'')))) = 0
        THROW 50001, 'Product name is required.', 1;

    INSERT INTO dbo.Products (ProductName, Flavor, ShortDescription, FullDescription, ImagePath, SortOrder, IsPublished, BackgroundColor,
                              Image500Path, FruitImagePath, ColdImagePath, WideImagePath)
    VALUES (LTRIM(RTRIM(@ProductName)), NULLIF(LTRIM(RTRIM(@Flavor)), N''), @ShortDescription, @FullDescription, @ImagePath,
            ISNULL(@SortOrder, (SELECT ISNULL(MAX(SortOrder), 0) + 10 FROM dbo.Products)),
            ISNULL(@IsPublished, 1),
            NULLIF(LTRIM(RTRIM(@BackgroundColor)), N''),
            NULLIF(LTRIM(RTRIM(@Image500Path)), N''),
            NULLIF(LTRIM(RTRIM(@FruitImagePath)), N''),
            NULLIF(LTRIM(RTRIM(@ColdImagePath)), N''),
            NULLIF(LTRIM(RTRIM(@WideImagePath)), N''));

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Product_Update
    @ProductId        INT,
    @ProductName      NVARCHAR(100),
    @Flavor           NVARCHAR(50)  = NULL,
    @ShortDescription NVARCHAR(250) = NULL,
    @FullDescription  NVARCHAR(MAX) = NULL,
    @ImagePath        NVARCHAR(260) = NULL,   -- NULL = keep current image
    @SortOrder        INT           = NULL,   -- NULL = keep current order
    @IsPublished      BIT           = NULL,   -- NULL = keep current status
    @BackgroundColor  NVARCHAR(7)   = NULL,   -- NULL = keep current colour, N'' = clear (automatic)
    @Image500Path     NVARCHAR(260) = NULL,   -- NULL = keep, N'' = remove the picture
    @FruitImagePath   NVARCHAR(260) = NULL,   -- NULL = keep, N'' = remove the picture
    @ColdImagePath    NVARCHAR(260) = NULL,   -- NULL = keep, N'' = remove the picture
    @WideImagePath    NVARCHAR(260) = NULL    -- NULL = keep, N'' = remove the picture
AS
BEGIN
    SET NOCOUNT ON;

    IF LEN(LTRIM(RTRIM(ISNULL(@ProductName, N'')))) = 0
        THROW 50001, 'Product name is required.', 1;

    UPDATE dbo.Products
    SET    ProductName      = LTRIM(RTRIM(@ProductName)),
           Flavor           = NULLIF(LTRIM(RTRIM(@Flavor)), N''),
           ShortDescription = @ShortDescription,
           FullDescription  = @FullDescription,
           ImagePath        = ISNULL(@ImagePath, ImagePath),
           SortOrder        = ISNULL(@SortOrder, SortOrder),
           IsPublished      = ISNULL(@IsPublished, IsPublished),
           BackgroundColor  = CASE WHEN @BackgroundColor IS NULL THEN BackgroundColor
                                   ELSE NULLIF(LTRIM(RTRIM(@BackgroundColor)), N'') END,
           Image500Path     = CASE WHEN @Image500Path   IS NULL THEN Image500Path
                                   ELSE NULLIF(LTRIM(RTRIM(@Image500Path)), N'') END,
           FruitImagePath   = CASE WHEN @FruitImagePath IS NULL THEN FruitImagePath
                                   ELSE NULLIF(LTRIM(RTRIM(@FruitImagePath)), N'') END,
           ColdImagePath    = CASE WHEN @ColdImagePath  IS NULL THEN ColdImagePath
                                   ELSE NULLIF(LTRIM(RTRIM(@ColdImagePath)), N'') END,
           WideImagePath    = CASE WHEN @WideImagePath  IS NULL THEN WideImagePath
                                   ELSE NULLIF(LTRIM(RTRIM(@WideImagePath)), N'') END,
           UpdatedAt        = SYSDATETIME()
    WHERE  ProductId = @ProductId;

    SELECT @@ROWCOUNT AS Affected;
END
GO

/* =====================================================================
   BACKFILL: the pictures the site already ships in FTQuiz2_Media/Products
   (only products whose ImagePath is FTQuiz2_Media/Products/product-<flavour>.png, and only
   where the column is still NULL, so nothing the Admin has set is overwritten).
     500 ML   -> FTQuiz2_Media/Products/500ml/product-<flavour>.png   (8 flavours have one)
     Fruit    -> FTQuiz2_Media/Products/Details/<key>-fruit.jpg
     Cold     -> FTQuiz2_Media/Products/Details/<key>-cold.jpg
     Wide     -> FTQuiz2_Media/Products/Details/wide-1..4.jpg  (rotating by ProductId, as before)
   <key> is the flavour with "product-" and every "-" removed (pink-guava -> pinkguava).
   Peach has no Fruit / Cold pictures, so it keeps the drawn cards.
   ===================================================================== */
;WITH src AS (
    SELECT p.ProductId,
           f.FileName,
           REPLACE(REPLACE(REPLACE(f.FileName, N'product-', N''), N'-', N''), N'.png', N'') AS FlavourKey
    FROM   dbo.Products p
    CROSS APPLY (SELECT SUBSTRING(p.ImagePath, LEN(N'FTQuiz2_Media/Products/') + 1, 260) AS FileName) f
    WHERE  p.ImagePath LIKE N'FTQuiz2_Media/Products/product-%.png'
)
UPDATE p
SET    Image500Path   = CASE WHEN p.Image500Path IS NULL
                                  AND s.FlavourKey IN (N'blackcurrant', N'coconut', N'grape', N'lychee', N'mango', N'melon', N'pineapple', N'strawberry')
                             THEN N'FTQuiz2_Media/Products/500ml/' + s.FileName ELSE p.Image500Path END,
       FruitImagePath = CASE WHEN p.FruitImagePath IS NULL
                                  AND s.FlavourKey IN (N'apple', N'blackcurrant', N'bubblegum', N'coconut', N'cottoncandy', N'grape', N'lychee', N'mango', N'melon',
                                                       N'orange', N'passionfruit', N'pinacolada', N'pineapple', N'pinkguava', N'raspberry', N'strawberry', N'watermelon', N'yogurt')
                             THEN N'FTQuiz2_Media/Products/Details/' + s.FlavourKey + N'-fruit.jpg' ELSE p.FruitImagePath END,
       ColdImagePath  = CASE WHEN p.ColdImagePath IS NULL
                                  AND s.FlavourKey IN (N'apple', N'blackcurrant', N'bubblegum', N'coconut', N'cottoncandy', N'grape', N'lychee', N'mango', N'melon',
                                                       N'orange', N'passionfruit', N'pinacolada', N'pineapple', N'pinkguava', N'raspberry', N'strawberry', N'watermelon', N'yogurt')
                             THEN N'FTQuiz2_Media/Products/Details/' + s.FlavourKey + N'-cold.jpg' ELSE p.ColdImagePath END
FROM   dbo.Products p
JOIN   src s ON s.ProductId = p.ProductId;
GO

UPDATE dbo.Products
SET    WideImagePath = N'FTQuiz2_Media/Products/Details/wide-' + CAST(ProductId % 4 + 1 AS NVARCHAR(1)) + N'.jpg'
WHERE  WideImagePath IS NULL
  AND  ImagePath IS NOT NULL;
GO

SELECT ProductId, ProductName, ImagePath, Image500Path, FruitImagePath, ColdImagePath, WideImagePath
FROM   dbo.Products ORDER BY SortOrder, ProductId;
GO
