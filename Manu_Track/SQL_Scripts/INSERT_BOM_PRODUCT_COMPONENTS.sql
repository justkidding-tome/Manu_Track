-- ========================================================================
-- Bill of Materials (BOM) Population Script
-- ========================================================================
-- This script populates the BOM table with product-component relationships
-- for computer hardware products already in the database.
--
-- PREREQUISITES:
-- 1. Products must already exist in ProductItems table
-- 2. Run this script against your database
--
-- WHAT THIS SCRIPT DOES:
-- 1. Creates component items in ProductItems table (if they don't exist)
-- 2. Links products to their components in BillOfMaterials table
-- ========================================================================

-- ========================================================================
-- STEP 1: Insert Components into ProductItems Table
-- ========================================================================
-- Components are stored as ProductItems with Category = 'Component' or 'Raw Material'

-- Check if components exist, if not insert them
IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'Memory Chips')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('Memory Chips', 'Component', 'pcs', 5.00, 'RAM memory integrated circuits', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'PCB Board')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('PCB Board', 'Component', 'pcs', 3.00, 'Printed Circuit Board for various components', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'SPD EEPROM')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('SPD EEPROM', 'Component', 'pcs', 0.50, 'Serial Presence Detect memory chip', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'Gold Connector')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('Gold Connector', 'Component', 'pcs', 1.50, 'Gold-plated edge connector', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'Heat Spreader')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('Heat Spreader', 'Component', 'pcs', 2.00, 'Metal heat dissipation component', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'Magnetic Platters')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('Magnetic Platters', 'Component', 'pcs', 8.00, 'Magnetic storage disks for HDDs', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'Spindle Motor')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('Spindle Motor', 'Component', 'pcs', 12.00, 'Motor that spins HDD platters', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'Read/Write Head')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('Read/Write Head', 'Component', 'pcs', 6.00, 'Magnetic read/write head assembly', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'Actuator Arm')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('Actuator Arm', 'Component', 'pcs', 4.00, 'Mechanical arm for HDD head positioning', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'Controller Board')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('Controller Board', 'Component', 'pcs', 7.00, 'Electronic controller for storage devices', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'NAND Flash Memory')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('NAND Flash Memory', 'Component', 'pcs', 15.00, 'Non-volatile flash memory chips', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'SSD Controller')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('SSD Controller', 'Component', 'pcs', 10.00, 'SSD management and control chip', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'DRAM Cache')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('DRAM Cache', 'Component', 'pcs', 3.00, 'Cache memory for SSDs', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'SATA Connector')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('SATA Connector', 'Component', 'pcs', 1.00, 'SATA interface connector', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'NVMe Controller')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('NVMe Controller', 'Component', 'pcs', 12.00, 'High-speed NVMe protocol controller', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'M.2 PCB Board')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('M.2 PCB Board', 'Component', 'pcs', 4.00, 'M.2 form factor circuit board', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'CPU Core Chip')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('CPU Core Chip', 'Component', 'pcs', 50.00, 'Central processing unit silicon chip', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'Silicon Die')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('Silicon Die', 'Component', 'pcs', 30.00, 'Raw silicon semiconductor wafer', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'Integrated Heat Spreader')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('Integrated Heat Spreader', 'Component', 'pcs', 5.00, 'Metal heat spreader integrated into CPU package', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'Substrate PCB')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('Substrate PCB', 'Component', 'pcs', 8.00, 'CPU package substrate board', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'Gold Pins')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('Gold Pins', 'Component', 'pcs', 2.00, 'Gold-plated contact pins for CPU socket', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'Contact Pads')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('Contact Pads', 'Component', 'pcs', 1.50, 'Electrical contact pads for LGA sockets', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'Chipset Controller')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('Chipset Controller', 'Component', 'pcs', 20.00, 'Motherboard chipset controller IC', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'CPU Socket')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('CPU Socket', 'Component', 'pcs', 8.00, 'CPU mounting socket on motherboard', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'RAM Slots')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('RAM Slots', 'Component', 'pcs', 3.00, 'DIMM memory slot connectors', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'Capacitors')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('Capacitors', 'Component', 'pcs', 0.20, 'Electronic capacitors for power regulation', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'VRM Modules')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('VRM Modules', 'Component', 'pcs', 15.00, 'Voltage Regulator Module for CPU power delivery', GETDATE(), GETDATE());

IF NOT EXISTS (SELECT 1 FROM ProductItems WHERE ProdName = 'B550 Chipset')
    INSERT INTO ProductItems (ProdName, Category, Unit, UnitCost, Description, CreatedAt, UpdatedAt)
    VALUES ('B550 Chipset', 'Component', 'pcs', 25.00, 'AMD B550 chipset controller', GETDATE(), GETDATE());

PRINT 'Components inserted successfully into ProductItems table.';
GO

-- ========================================================================
-- STEP 2: Link Products to Components in BillOfMaterials Table
-- ========================================================================

-- ========================================================================
-- Product: 16GB DDR4 RAM 3200MHz
-- ========================================================================
DECLARE @Product_16GB_RAM INT = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = '16GB DDR4 RAM 3200MHz');

IF @Product_16GB_RAM IS NOT NULL
BEGIN
    -- Memory Chips
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_16GB_RAM, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'Memory Chips'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_16GB_RAM AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'Memory Chips'));

    -- PCB Board
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_16GB_RAM, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'PCB Board'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_16GB_RAM AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'PCB Board'));

    -- SPD EEPROM
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_16GB_RAM, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'SPD EEPROM'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_16GB_RAM AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'SPD EEPROM'));

    -- Gold Connector
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_16GB_RAM, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'Gold Connector'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_16GB_RAM AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'Gold Connector'));

    -- Heat Spreader
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_16GB_RAM, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'Heat Spreader'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_16GB_RAM AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'Heat Spreader'));

    PRINT 'BOM entries created for 16GB DDR4 RAM 3200MHz';
END
ELSE
    PRINT 'WARNING: Product "16GB DDR4 RAM 3200MHz" not found in database. Skipping BOM entries.';
GO

-- ========================================================================
-- Product: 1TB HDD
-- ========================================================================
DECLARE @Product_1TB_HDD INT = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = '1TB HDD');

IF @Product_1TB_HDD IS NOT NULL
BEGIN
    -- Magnetic Platters
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_1TB_HDD, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'Magnetic Platters'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_1TB_HDD AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'Magnetic Platters'));

    -- Spindle Motor
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_1TB_HDD, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'Spindle Motor'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_1TB_HDD AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'Spindle Motor'));

    -- Read/Write Head
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_1TB_HDD, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'Read/Write Head'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_1TB_HDD AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'Read/Write Head'));

    -- Actuator Arm
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_1TB_HDD, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'Actuator Arm'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_1TB_HDD AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'Actuator Arm'));

    -- Controller Board
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_1TB_HDD, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'Controller Board'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_1TB_HDD AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'Controller Board'));

    PRINT 'BOM entries created for 1TB HDD';
END
ELSE
    PRINT 'WARNING: Product "1TB HDD" not found in database. Skipping BOM entries.';
GO

-- ========================================================================
-- Product: 256GB SSD SATA
-- ========================================================================
DECLARE @Product_256GB_SSD_SATA INT = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = '256GB SSD SATA');

IF @Product_256GB_SSD_SATA IS NOT NULL
BEGIN
    -- NAND Flash Memory
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_256GB_SSD_SATA, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'NAND Flash Memory'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_256GB_SSD_SATA AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'NAND Flash Memory'));

    -- SSD Controller
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_256GB_SSD_SATA, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'SSD Controller'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_256GB_SSD_SATA AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'SSD Controller'));

    -- DRAM Cache
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_256GB_SSD_SATA, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'DRAM Cache'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_256GB_SSD_SATA AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'DRAM Cache'));

    -- PCB Board
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_256GB_SSD_SATA, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'PCB Board'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_256GB_SSD_SATA AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'PCB Board'));

    -- SATA Connector
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_256GB_SSD_SATA, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'SATA Connector'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_256GB_SSD_SATA AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'SATA Connector'));

    PRINT 'BOM entries created for 256GB SSD SATA';
END
ELSE
    PRINT 'WARNING: Product "256GB SSD SATA" not found in database. Skipping BOM entries.';
GO

-- ========================================================================
-- Product: 512GB SSD NVMe
-- ========================================================================
DECLARE @Product_512GB_SSD_NVMe INT = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = '512GB SSD NVMe');

IF @Product_512GB_SSD_NVMe IS NOT NULL
BEGIN
    -- NAND Flash Memory
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_512GB_SSD_NVMe, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'NAND Flash Memory'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_512GB_SSD_NVMe AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'NAND Flash Memory'));

    -- NVMe Controller
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_512GB_SSD_NVMe, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'NVMe Controller'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_512GB_SSD_NVMe AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'NVMe Controller'));

    -- DRAM Cache
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_512GB_SSD_NVMe, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'DRAM Cache'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_512GB_SSD_NVMe AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'DRAM Cache'));

    -- M.2 PCB Board
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_512GB_SSD_NVMe, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'M.2 PCB Board'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_512GB_SSD_NVMe AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'M.2 PCB Board'));

    -- Gold Connector
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_512GB_SSD_NVMe, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'Gold Connector'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_512GB_SSD_NVMe AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'Gold Connector'));

    PRINT 'BOM entries created for 512GB SSD NVMe';
END
ELSE
    PRINT 'WARNING: Product "512GB SSD NVMe" not found in database. Skipping BOM entries.';
GO

-- ========================================================================
-- Product: 8GB DDR4 RAM 2400MHz
-- ========================================================================
DECLARE @Product_8GB_RAM INT = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = '8GB DDR4 RAM 2400MHz');

IF @Product_8GB_RAM IS NOT NULL
BEGIN
    -- Memory Chips
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_8GB_RAM, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'Memory Chips'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_8GB_RAM AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'Memory Chips'));

    -- PCB Board
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_8GB_RAM, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'PCB Board'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_8GB_RAM AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'PCB Board'));

    -- SPD EEPROM
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_8GB_RAM, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'SPD EEPROM'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_8GB_RAM AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'SPD EEPROM'));

    -- Gold Connector
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_8GB_RAM, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'Gold Connector'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_8GB_RAM AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'Gold Connector'));

    -- Heat Spreader
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_8GB_RAM, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'Heat Spreader'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_8GB_RAM AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'Heat Spreader'));

    PRINT 'BOM entries created for 8GB DDR4 RAM 2400MHz';
END
ELSE
    PRINT 'WARNING: Product "8GB DDR4 RAM 2400MHz" not found in database. Skipping BOM entries.';
GO

-- ========================================================================
-- Product: AMD Ryzen 5 5600X
-- ========================================================================
DECLARE @Product_AMD_Ryzen5 INT = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'AMD Ryzen 5 5600X');

IF @Product_AMD_Ryzen5 IS NOT NULL
BEGIN
    -- CPU Core Chip
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_AMD_Ryzen5, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'CPU Core Chip'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_AMD_Ryzen5 AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'CPU Core Chip'));

    -- Silicon Die
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_AMD_Ryzen5, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'Silicon Die'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_AMD_Ryzen5 AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'Silicon Die'));

    -- Integrated Heat Spreader
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_AMD_Ryzen5, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'Integrated Heat Spreader'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_AMD_Ryzen5 AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'Integrated Heat Spreader'));

    -- Substrate PCB
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_AMD_Ryzen5, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'Substrate PCB'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_AMD_Ryzen5 AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'Substrate PCB'));

    -- Gold Pins
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_AMD_Ryzen5, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'Gold Pins'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_AMD_Ryzen5 AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'Gold Pins'));

    PRINT 'BOM entries created for AMD Ryzen 5 5600X';
END
ELSE
    PRINT 'WARNING: Product "AMD Ryzen 5 5600X" not found in database. Skipping BOM entries.';
GO

-- ========================================================================
-- Product: ASUS B450 Motherboard
-- ========================================================================
DECLARE @Product_ASUS_B450 INT = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'ASUS B450 Motherboard');

IF @Product_ASUS_B450 IS NOT NULL
BEGIN
    -- PCB Board
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_ASUS_B450, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'PCB Board'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_ASUS_B450 AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'PCB Board'));

    -- Chipset Controller
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_ASUS_B450, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'Chipset Controller'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_ASUS_B450 AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'Chipset Controller'));

    -- CPU Socket
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_ASUS_B450, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'CPU Socket'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_ASUS_B450 AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'CPU Socket'));

    -- RAM Slots (typically 4 slots)
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_ASUS_B450, ProductItem_Id, 4, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'RAM Slots'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_ASUS_B450 AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'RAM Slots'));

    -- Capacitors (multiple units)
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_ASUS_B450, ProductItem_Id, 50, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'Capacitors'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_ASUS_B450 AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'Capacitors'));

    -- VRM Modules
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_ASUS_B450, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'VRM Modules'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_ASUS_B450 AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'VRM Modules'));

    PRINT 'BOM entries created for ASUS B450 Motherboard';
END
ELSE
    PRINT 'WARNING: Product "ASUS B450 Motherboard" not found in database. Skipping BOM entries.';
GO

-- ========================================================================
-- Product: Intel Core i5-12400
-- ========================================================================
DECLARE @Product_Intel_i5 INT = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'Intel Core i5-12400');

IF @Product_Intel_i5 IS NOT NULL
BEGIN
    -- CPU Core Chip
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_Intel_i5, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'CPU Core Chip'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_Intel_i5 AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'CPU Core Chip'));

    -- Silicon Die
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_Intel_i5, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'Silicon Die'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_Intel_i5 AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'Silicon Die'));

    -- Integrated Heat Spreader
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_Intel_i5, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'Integrated Heat Spreader'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_Intel_i5 AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'Integrated Heat Spreader'));

    -- Substrate PCB
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_Intel_i5, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'Substrate PCB'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_Intel_i5 AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'Substrate PCB'));

    -- Contact Pads
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_Intel_i5, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'Contact Pads'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_Intel_i5 AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'Contact Pads'));

    PRINT 'BOM entries created for Intel Core i5-12400';
END
ELSE
    PRINT 'WARNING: Product "Intel Core i5-12400" not found in database. Skipping BOM entries.';
GO

-- ========================================================================
-- Product: MSI B550 Motherboard
-- ========================================================================
DECLARE @Product_MSI_B550 INT = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'MSI B550 Motherboard');

IF @Product_MSI_B550 IS NOT NULL
BEGIN
    -- PCB Board
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_MSI_B550, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'PCB Board'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_MSI_B550 AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'PCB Board'));

    -- B550 Chipset
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_MSI_B550, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'B550 Chipset'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_MSI_B550 AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'B550 Chipset'));

    -- CPU Socket
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_MSI_B550, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'CPU Socket'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_MSI_B550 AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'CPU Socket'));

    -- RAM Slots (typically 4 slots)
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_MSI_B550, ProductItem_Id, 4, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'RAM Slots'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_MSI_B550 AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'RAM Slots'));

    -- Capacitors (multiple units)
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_MSI_B550, ProductItem_Id, 50, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'Capacitors'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_MSI_B550 AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'Capacitors'));

    -- VRM Modules
    INSERT INTO BillOfMaterials (ProductItem_Id, RawMaterial_Id, QuantityRequired, Unit, Status, Version, IsActive, CreatedAt, UpdatedAt)
    SELECT @Product_MSI_B550, ProductItem_Id, 1, 'pcs', 'Active', '1.0', 1, GETDATE(), GETDATE()
    FROM ProductItems WHERE ProdName = 'VRM Modules'
    AND NOT EXISTS (SELECT 1 FROM BillOfMaterials WHERE ProductItem_Id = @Product_MSI_B550 AND RawMaterial_Id = (SELECT ProductItem_Id FROM ProductItems WHERE ProdName = 'VRM Modules'));

    PRINT 'BOM entries created for MSI B550 Motherboard';
END
ELSE
    PRINT 'WARNING: Product "MSI B550 Motherboard" not found in database. Skipping BOM entries.';
GO

-- ========================================================================
-- VERIFICATION QUERY
-- ========================================================================
-- Run this query to verify the BOM entries were created successfully

SELECT 
    p.ProdName AS 'Product',
    rm.ProdName AS 'Component',
    bom.QuantityRequired,
    bom.Unit,
    bom.Status,
    bom.Version
FROM BillOfMaterials bom
INNER JOIN ProductItems p ON bom.ProductItem_Id = p.ProductItem_Id
INNER JOIN ProductItems rm ON bom.RawMaterial_Id = rm.ProductItem_Id
WHERE p.ProdName IN (
    '16GB DDR4 RAM 3200MHz',
    '1TB HDD',
    '256GB SSD SATA',
    '512GB SSD NVMe',
    '8GB DDR4 RAM 2400MHz',
    'AMD Ryzen 5 5600X',
    'ASUS B450 Motherboard',
    'Intel Core i5-12400',
    'MSI B550 Motherboard'
)
ORDER BY p.ProdName, rm.ProdName;

PRINT '';
PRINT '========================================================================';
PRINT 'BOM Population Complete!';
PRINT '========================================================================';
PRINT 'All components have been added to ProductItems table.';
PRINT 'All product-component relationships have been created in BillOfMaterials table.';
PRINT '';
PRINT 'NEXT STEPS:';
PRINT '1. Review the verification query results above';
PRINT '2. Test the BOM module in your application';
PRINT '3. When selecting a product, only its related components should appear';
PRINT '========================================================================';
