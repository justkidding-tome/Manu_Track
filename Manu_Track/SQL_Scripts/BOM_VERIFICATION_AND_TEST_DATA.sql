-- =====================================================
-- BOM Test Data Verification and Setup Script
-- =====================================================

-- 1. VERIFY CURRENT DATA STRUCTURE
-- =====================================================

-- Check all finished products (products that have BOM entries as parent)
SELECT DISTINCT 
    pi.ProductItem_Id,
    pi.ProdName AS 'Finished Product',
    pi.Category,
    COUNT(bom.BOM_Id) AS 'Number of Components'
FROM ProductItems pi
INNER JOIN BillOfMaterials bom ON pi.ProductItem_Id = bom.ProductItem_Id
GROUP BY pi.ProductItem_Id, pi.ProdName, pi.Category
ORDER BY pi.ProdName;

-- Check all raw materials/components (products used as components in BOMs)
SELECT DISTINCT 
    pi.ProductItem_Id,
    pi.ProdName AS 'Raw Material / Component',
    pi.Category,
    COUNT(bom.BOM_Id) AS 'Used in # of Products'
FROM ProductItems pi
INNER JOIN BillOfMaterials bom ON pi.ProductItem_Id = bom.RawMaterial_Id
GROUP BY pi.ProductItem_Id, pi.ProdName, pi.Category
ORDER BY pi.ProdName;

-- Check products that are NEITHER finished products NOR components
SELECT 
    pi.ProductItem_Id,
    pi.ProdName AS 'Product Name',
    pi.Category,
    'Not in BOM' AS Status
FROM ProductItems pi
WHERE pi.ProductItem_Id NOT IN (SELECT ProductItem_Id FROM BillOfMaterials)
  AND pi.ProductItem_Id NOT IN (SELECT RawMaterial_Id FROM BillOfMaterials)
ORDER BY pi.ProdName;


-- 2. VIEW COMPLETE BOM STRUCTURE
-- =====================================================

-- View complete BOM with product and component names
SELECT 
    bom.BOM_Id,
    fp.ProdName AS 'Finished Product',
    fp.Category AS 'Product Category',
    rm.ProdName AS 'Raw Material / Component',
    rm.Category AS 'Component Category',
    bom.QuantityRequired,
    bom.Unit,
    bom.Version,
    bom.Status,
    bom.IsActive
FROM BillOfMaterials bom
INNER JOIN ProductItems fp ON bom.ProductItem_Id = fp.ProductItem_Id
INNER JOIN ProductItems rm ON bom.RawMaterial_Id = rm.ProductItem_Id
ORDER BY fp.ProdName, rm.ProdName;


-- 3. VERIFY SPECIFIC PRODUCT BOMS (EXAMPLES FROM USER REQUIREMENTS)
-- =====================================================

-- 16GB DDR4 RAM 3200MHz Components
SELECT 
    fp.ProdName AS 'Product',
    rm.ProdName AS 'Component',
    bom.QuantityRequired,
    bom.Unit
FROM BillOfMaterials bom
INNER JOIN ProductItems fp ON bom.ProductItem_Id = fp.ProductItem_Id
INNER JOIN ProductItems rm ON bom.RawMaterial_Id = rm.ProductItem_Id
WHERE fp.ProdName LIKE '%16GB DDR4 RAM%3200%'
ORDER BY rm.ProdName;

-- 1TB HDD Components
SELECT 
    fp.ProdName AS 'Product',
    rm.ProdName AS 'Component',
    bom.QuantityRequired,
    bom.Unit
FROM BillOfMaterials bom
INNER JOIN ProductItems fp ON bom.ProductItem_Id = fp.ProductItem_Id
INNER JOIN ProductItems rm ON bom.RawMaterial_Id = rm.ProductItem_Id
WHERE fp.ProdName LIKE '%1TB%HDD%'
ORDER BY rm.ProdName;


-- 4. SAMPLE DATA INSERTION (IF NEEDED)
-- =====================================================
-- Uncomment and run these if you need to set up test data

/*
-- Example: Insert Finished Products
INSERT INTO ProductItems (ProdName, Category, Brand, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
VALUES 
('16GB DDR4 RAM 3200MHz', 'RAM', 'Generic', 'pcs', 75.00, 'High-performance 16GB DDR4 RAM module', GETDATE(), GETDATE()),
('1TB HDD', 'Storage', 'Generic', 'pcs', 45.00, '1TB Hard Disk Drive', GETDATE(), GETDATE()),
('256GB SSD SATA', 'Storage', 'Generic', 'pcs', 65.00, '256GB SATA SSD', GETDATE(), GETDATE());

-- Example: Insert Raw Materials / Components
INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
VALUES 
('Memory Chips', 'Component', 'pcs', 20.00, 'Memory chip component', GETDATE(), GETDATE()),
('PCB Board', 'Component', 'pcs', 5.00, 'Printed Circuit Board', GETDATE(), GETDATE()),
('SPD EEPROM', 'Component', 'pcs', 2.00, 'Serial Presence Detect EEPROM', GETDATE(), GETDATE()),
('Gold Connector', 'Component', 'pcs', 3.00, 'Gold-plated connector', GETDATE(), GETDATE()),
('Heat Spreader', 'Component', 'pcs', 4.00, 'Aluminum heat spreader', GETDATE(), GETDATE()),
('Magnetic Platters', 'Component', 'pcs', 15.00, 'HDD magnetic platter', GETDATE(), GETDATE()),
('Spindle Motor', 'Component', 'pcs', 8.00, 'HDD spindle motor', GETDATE(), GETDATE()),
('Read/Write Head', 'Component', 'pcs', 10.00, 'HDD read/write head', GETDATE(), GETDATE());

-- Example: Insert BOM Entries for 16GB DDR4 RAM
DECLARE @RAMProductId INT = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = '16GB DDR4 RAM 3200MHz');

INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Version, Status, IsActive, Notes)
SELECT 
    @RAMProductId,
    ProductItem_Id,
    CASE 
        WHEN ProdName = 'Memory Chips' THEN 8
        ELSE 1
    END,
    'pcs',
    '1.0',
    'Active',
    1,
    'Standard BOM for 16GB DDR4 RAM'
FROM ProductItems
WHERE ProdName IN ('Memory Chips', 'PCB Board', 'SPD EEPROM', 'Gold Connector', 'Heat Spreader');
*/


-- 5. IDENTIFY POTENTIAL ISSUES
-- =====================================================

-- Find circular references (products that are both finished products AND components)
SELECT 
    pi.ProductItem_Id,
    pi.ProdName,
    'WARNING: Used as both finished product and component' AS Issue
FROM ProductItems pi
WHERE EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = pi.ProductItem_Id)
  AND EXISTS (SELECT 1 FROM BillOfMaterials WHERE RawMaterial_Id = pi.ProductItem_Id);

-- Find products with no BOMs (potential raw materials or new products)
SELECT 
    pi.ProductItem_Id,
    pi.ProdName,
    pi.Category,
    'No BOM defined' AS Status
FROM ProductItems pi
WHERE NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = pi.ProductItem_Id)
ORDER BY pi.Category, pi.ProdName;


-- 6. CLEANUP QUERIES (USE WITH CAUTION)
-- =====================================================

-- Remove duplicate BOM entries (if any)
/*
WITH CTE AS (
    SELECT 
        BOM_Id,
        ROW_NUMBER() OVER (
            PARTITION BY ProductItem_Id, RawMaterial_Id 
            ORDER BY BOM_Id
        ) AS rn
    FROM BillOfMaterials
)
DELETE FROM CTE WHERE rn > 1;
*/

-- Deactivate old BOM versions (keep only latest active)
/*
UPDATE bom1
SET IsActive = 0
FROM BillOfMaterials bom1
WHERE EXISTS (
    SELECT 1 
    FROM BillOfMaterials bom2
    WHERE bom1.ProductItem_Id = bom2.ProductItem_Id
      AND bom1.RawMaterial_Id = bom2.RawMaterial_Id
      AND bom2.BOM_Id > bom1.BOM_Id
      AND bom2.IsActive = 1
);
*/
