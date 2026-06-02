USE AmazonCloneDb;
GO

IF OBJECT_ID('dbo.usp_PIM_Category_Insert', 'P') IS NOT NULL
    DROP PROCEDURE dbo.usp_PIM_Category_Insert;
GO

CREATE PROCEDURE dbo.usp_PIM_Category_Insert
    @CategoryName NVARCHAR(100),
    @IsActive BIT = 1
AS
BEGIN

    IF EXISTS (
        SELECT 1
        FROM dbo.Categories
        WHERE CategoryName = @CategoryName
          AND IsDeleted = 0
    )
    BEGIN
        ;THROW 50002, 'Category already exists.', 1;
    END;

    INSERT INTO dbo.Categories
    (
        CategoryName,
        IsActive,
        IsDeleted,
        CreatedAt
    )
    VALUES
    (
        @CategoryName,
        @IsActive,
        0,
        GETDATE()
    );
END;
GO