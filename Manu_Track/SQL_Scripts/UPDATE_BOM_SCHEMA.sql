-- =====================================================
-- BOM Schema Update Script
-- Adds versioning and status management fields
-- =====================================================

-- Add new columns to BillOfMaterials table
ALTER TABLE BillOfMaterials 
ADD 
    Version NVARCHAR(50) NOT NULL DEFAULT '1.0',
    Status NVARCHAR(50) NOT NULL DEFAULT 'Draft',
    EffectiveDate DATETIME2 NULL,
    ExpiryDate DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedBy NVARCHAR(100) NULL,
    ApprovedBy NVARCHAR(100) NULL,
    ApprovedAt DATETIME2 NULL;

GO

-- =====================================================
-- Update existing BOMs to Active status
-- (Makes them immediately usable in production)
-- =====================================================

UPDATE BillOfMaterials
SET 
    Version = '1.0',
    Status = 'Active',
    IsActive = 1,
    EffectiveDate = CreatedAt,
    CreatedBy = 'System'
WHERE Version IS NULL OR Version = '';

GO

-- =====================================================
-- Create index for faster BOM lookups
-- =====================================================

CREATE NONCLUSTERED INDEX IX_BillOfMaterials_ProductItem_Active
ON BillOfMaterials (ProductItem_Id, IsActive, Status)
INCLUDE (RawMaterial_Id, QuantityRequired, Unit, Version);

GO

CREATE NONCLUSTERED INDEX IX_BillOfMaterials_Version_Status
ON BillOfMaterials (Version, Status, IsActive)
INCLUDE (ProductItem_Id, RawMaterial_Id);

GO

-- =====================================================
-- Create view for active BOMs (for easy querying)
-- =====================================================

CREATE OR ALTER VIEW vw_ActiveBOMs AS
SELECT 
    b.BOM_Id,
    b.ProductItem_Id,
    p.ProdName AS ProductName,
    p.Category AS ProductCategory,
    b.RawMaterial_Id,
    r.ProdName AS RawMaterialName,
    r.Category AS RawMaterialCategory,
    b.QuantityRequired,
    b.Unit,
    r.UnitCost,
    (b.QuantityRequired * r.UnitCost) AS TotalCost,
    b.Version,
    b.Status,
    b.IsActive,
    b.EffectiveDate,
    b.CreatedBy,
    b.ApprovedBy,
    b.ApprovedAt,
    b.CreatedAt
FROM BillOfMaterials b
INNER JOIN ProductItems p ON b.ProductItem_Id = p.ProductItem_Id
INNER JOIN ProductItems r ON b.RawMaterial_Id = r.ProductItem_Id
WHERE b.IsActive = 1 AND b.Status = 'Active';

GO

-- =====================================================
-- Create stored procedure for material requirements
-- =====================================================

CREATE OR ALTER PROCEDURE sp_CalculateMaterialRequirements
    @ProductItemId INT,
    @Quantity INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        bom.BOM_Id,
        bom.RawMaterial_Id,
        r.ProdName AS RawMaterialName,
        r.Category,
        bom.QuantityRequired AS RequiredPerUnit,
        (bom.QuantityRequired * @Quantity) AS TotalRequired,
        bom.Unit,
        r.UnitCost,
        (bom.QuantityRequired * @Quantity * r.UnitCost) AS TotalCost,
        ISNULL(i.CurrentQuantity, 0) AS Available,
        CASE 
            WHEN ISNULL(i.CurrentQuantity, 0) >= (bom.QuantityRequired * @Quantity) 
            THEN 1 
            ELSE 0 
        END AS IsSufficient,
        CASE 
            WHEN ISNULL(i.CurrentQuantity, 0) < (bom.QuantityRequired * @Quantity) 
            THEN ((bom.QuantityRequired * @Quantity) - ISNULL(i.CurrentQuantity, 0))
            ELSE 0 
        END AS Shortage,
        bom.Version,
        bom.Status
    FROM BillOfMaterials bom
    INNER JOIN ProductItems r ON bom.RawMaterial_Id = r.ProductItem_Id
    LEFT JOIN Inventories i ON i.ProductItem_Id = bom.RawMaterial_Id
    WHERE bom.ProductItem_Id = @ProductItemId
      AND bom.IsActive = 1
      AND bom.Status = 'Active'
    ORDER BY r.ProdName;

    -- Return summary
    SELECT 
        @ProductItemId AS ProductItemId,
        p.ProdName AS ProductName,
        @Quantity AS QuantityToProduce,
        COUNT(*) AS MaterialCount,
        SUM(bom.QuantityRequired * @Quantity * r.UnitCost) AS TotalCost,
        CASE 
            WHEN MIN(CASE 
                WHEN ISNULL(i.CurrentQuantity, 0) >= (bom.QuantityRequired * @Quantity) 
                THEN 1 ELSE 0 END) = 1 
            THEN 1 
            ELSE 0 
        END AS AllMaterialsAvailable
    FROM BillOfMaterials bom
    INNER JOIN ProductItems p ON bom.ProductItem_Id = p.ProductItem_Id
    INNER JOIN ProductItems r ON bom.RawMaterial_Id = r.ProductItem_Id
    LEFT JOIN Inventories i ON i.ProductItem_Id = bom.RawMaterial_Id
    WHERE bom.ProductItem_Id = @ProductItemId
      AND bom.IsActive = 1
      AND bom.Status = 'Active'
    GROUP BY p.ProdName;
END;

GO

-- =====================================================
-- Create function to get active BOM version
-- =====================================================

CREATE OR ALTER FUNCTION fn_GetActiveBOMVersion
(
    @ProductItemId INT,
    @RawMaterialId INT
)
RETURNS NVARCHAR(50)
AS
BEGIN
    DECLARE @Version NVARCHAR(50);

    SELECT TOP 1 @Version = Version
    FROM BillOfMaterials
    WHERE ProductItem_Id = @ProductItemId
      AND RawMaterial_Id = @RawMaterialId
      AND IsActive = 1
      AND Status = 'Active'
    ORDER BY EffectiveDate DESC, CreatedAt DESC;

    RETURN @Version;
END;

GO

-- =====================================================
-- Create trigger to maintain BOM version history
-- =====================================================

CREATE OR ALTER TRIGGER trg_BOM_VersionHistory
ON BillOfMaterials
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- When a BOM is activated, ensure only one version is active
    IF UPDATE(IsActive) OR UPDATE(Status)
    BEGIN
        UPDATE bom
        SET 
            IsActive = 0,
            Status = 'Inactive',
            ExpiryDate = GETUTCDATE()
        FROM BillOfMaterials bom
        INNER JOIN inserted i ON 
            bom.ProductItem_Id = i.ProductItem_Id AND
            bom.RawMaterial_Id = i.RawMaterial_Id AND
            bom.BOM_Id != i.BOM_Id
        WHERE i.IsActive = 1 
          AND i.Status = 'Active'
          AND bom.IsActive = 1;
    END;
END;

GO

-- =====================================================
-- Sample data for testing (optional)
-- =====================================================

-- Uncomment to insert sample BOMs
/*
-- Example: Gaming PC BOM
DECLARE @GamingPCId INT = (SELECT TOP 1 ProductItem_Id FROM ProductItems WHERE ProdName LIKE '%Gaming PC%');

IF @GamingPCId IS NOT NULL
BEGIN
    -- CPU
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Version, Status, IsActive, EffectiveDate, CreatedBy)
    SELECT @GamingPCId, ProductItem_Id, 1, 'pcs', '1.0', 'Active', 1, GETUTCDATE(), 'System'
    FROM ProductItems WHERE ProdName LIKE '%CPU%' OR ProdName LIKE '%Processor%';

    -- GPU
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Version, Status, IsActive, EffectiveDate, CreatedBy)
    SELECT @GamingPCId, ProductItem_Id, 1, 'pcs', '1.0', 'Active', 1, GETUTCDATE(), 'System'
    FROM ProductItems WHERE ProdName LIKE '%GPU%' OR ProdName LIKE '%Graphics%';

    -- RAM
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Version, Status, IsActive, EffectiveDate, CreatedBy)
    SELECT @GamingPCId, ProductItem_Id, 2, 'pcs', '1.0', 'Active', 1, GETUTCDATE(), 'System'
    FROM ProductItems WHERE ProdName LIKE '%RAM%' OR ProdName LIKE '%Memory%';

    -- Storage
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Version, Status, IsActive, EffectiveDate, CreatedBy)
    SELECT @GamingPCId, ProductItem_Id, 1, 'pcs', '1.0', 'Active', 1, GETUTCDATE(), 'System'
    FROM ProductItems WHERE ProdName LIKE '%SSD%' OR ProdName LIKE '%Storage%';

    PRINT 'Sample BOM created for Gaming PC';
END
*/

GO

-- =====================================================
-- Verification queries
-- =====================================================

-- Check schema changes
SELECT 
    COLUMN_NAME, 
    DATA_TYPE, 
    IS_NULLABLE, 
    COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'BillOfMaterials'
ORDER BY ORDINAL_POSITION;

-- Count active BOMs
SELECT 
    Status,
    COUNT(*) AS Count
FROM BillOfMaterials
GROUP BY Status;

-- Sample active BOMs
SELECT TOP 10
    b.BOM_Id,
    p.ProdName AS Product,
    r.ProdName AS RawMaterial,
    b.QuantityRequired,
    b.Unit,
    b.Version,
    b.Status,
    b.IsActive
FROM BillOfMaterials b
INNER JOIN ProductItems p ON b.ProductItem_Id = p.ProductItem_Id
INNER JOIN ProductItems r ON b.RawMaterial_Id = r.ProductItem_Id
WHERE b.IsActive = 1;

PRINT 'BOM schema update completed successfully!';
GO
