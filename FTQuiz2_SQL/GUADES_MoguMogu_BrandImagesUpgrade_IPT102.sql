/* MoguMogu_DB - editable brand images (Admin > Manage Content > Brand Media).
   Run AFTER the earlier upgrade scripts. Safe to run again.
   A row exists only for an image the Admin has replaced; no row = the original file in FTQuiz2_Media. */
USE MoguMogu_DB;
GO

IF OBJECT_ID(N'dbo.BrandImages', N'U') IS NULL
    CREATE TABLE dbo.BrandImages
    (
        SlotKey   NVARCHAR(50)  NOT NULL CONSTRAINT PK_BrandImages PRIMARY KEY,
        ImagePath NVARCHAR(260) NOT NULL,
        UpdatedAt DATETIME2     NOT NULL CONSTRAINT DF_BrandImages_UpdatedAt DEFAULT SYSDATETIME()
    );
GO

CREATE OR ALTER PROCEDURE dbo.usp_BrandImage_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT SlotKey, ImagePath FROM dbo.BrandImages;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_BrandImage_Save
    @SlotKey NVARCHAR(50), @ImagePath NVARCHAR(260)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.BrandImages SET ImagePath = @ImagePath, UpdatedAt = SYSDATETIME() WHERE SlotKey = @SlotKey;
    IF @@ROWCOUNT = 0
        INSERT INTO dbo.BrandImages (SlotKey, ImagePath) VALUES (@SlotKey, @ImagePath);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_BrandImage_Reset
    @SlotKey NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.BrandImages WHERE SlotKey = @SlotKey;
END
GO
