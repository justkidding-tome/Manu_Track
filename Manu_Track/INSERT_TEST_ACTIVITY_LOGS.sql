-- ============================================
-- Production Activity Logs - Test Data
-- Run this script to populate sample logs
-- ============================================

USE [manutrack_db]; -- Change to your database name if different
GO

-- Insert sample production activity logs
INSERT INTO ProductionActivityLogs 
    (Timestamp, Category, EventType, EventDetails, ReferenceId, ReferenceType, UserId, UserName, Severity, IPAddress)
VALUES 
    -- Production Events
    (DATEADD(MINUTE, -5, GETDATE()), 'Production', 'Production Started', 'Assembly line #4 initiated for Order #ORD-001', 'ORD-001', 'ProductOrder', 1, 'John Smith', 'Info', '192.168.1.100'),
    (DATEADD(MINUTE, -30, GETDATE()), 'Production', 'Material Consumed', 'Consumed 50 units of OLED-55-B for Order #ORD-001', 'ORD-001', 'ProductOrder', 1, 'John Smith', 'Info', '192.168.1.100'),
    (DATEADD(HOUR, -2, GETDATE()), 'Production', 'Status Updated: In Progress', 'Order #ORD-002 status changed to In Progress. Progress: 45%', 'ORD-002', 'ProductOrder', 2, 'Jane Doe', 'Info', '192.168.1.101'),
    (DATEADD(HOUR, -3, GETDATE()), 'Production', 'Production Completed', 'Order #ORD-003 successfully completed', 'ORD-003', 'ProductOrder', 1, 'John Smith', 'Info', '192.168.1.100'),
    
    -- Quality Events
    (DATEADD(MINUTE, -15, GETDATE()), 'Quality', 'QC Inspection Passed', 'Functional Test inspection passed for Order #ORD-001. Inspector: Sarah Johnson', 'ORD-001', 'QualityControl', 3, 'Sarah Johnson', 'Info', '192.168.1.102'),
    (DATEADD(HOUR, -1, GETDATE()), 'Quality', 'QC Inspection Failed', 'Visual Inspection inspection failed for Order #ORD-004. Immediate attention required. Reason: Screen defect detected', 'ORD-004', 'QualityControl', 3, 'Sarah Johnson', 'Critical', '192.168.1.102'),
    (DATEADD(HOUR, -4, GETDATE()), 'Quality', 'Defect Recorded', 'Minor Cosmetic Issue defect detected: Minor scratch on casing', 'ORD-002', 'QualityControl', 3, 'Sarah Johnson', 'Warning', '192.168.1.102'),
    
    -- Inventory Events
    (DATEADD(MINUTE, -45, GETDATE()), 'Inventory', 'Low Stock Alert', 'OLED-55-B dropped below minimum stock. Current: 380, Minimum: 500', 'OLED-55-B', 'Inventory', NULL, 'System', 'Warning', NULL),
    (DATEADD(HOUR, -2, GETDATE()), 'Inventory', 'Stock In', 'CPU-INTEL-I9: Adjusted from 100 to 150. Reason: New shipment received', 'CPU-INTEL-I9', 'Inventory', 4, 'Mike Wilson', 'Info', '192.168.1.103'),
    (DATEADD(HOUR, -5, GETDATE()), 'Inventory', 'Low Stock Alert', 'RAM-DDR5-32GB is below minimum stock level. Current: 45, Minimum: 100', 'RAM-DDR5-32GB', 'Inventory', NULL, 'System', 'Warning', NULL),
    
    -- System Events
    (DATEADD(MINUTE, -10, GETDATE()), 'System', 'Sync Completed', 'ERP cloud synchronization completed successfully', NULL, 'System', NULL, 'System', 'Info', NULL),
    (DATEADD(HOUR, -6, GETDATE()), 'System', 'Maintenance Started', 'Daily system maintenance routine initiated', NULL, 'System', NULL, 'System', 'Info', NULL),
    (DATEADD(HOUR, -6, GETDATE()), 'System', 'Maintenance Completed', 'Daily system maintenance completed successfully', NULL, 'System', NULL, 'System', 'Info', NULL),
    (DATEADD(HOUR, -12, GETDATE()), 'System', 'Database Backup', 'Automated database backup completed successfully', NULL, 'System', NULL, 'System', 'Info', NULL),
    
    -- More Production Events (for timeline variety)
    (DATEADD(MINUTE, -20, GETDATE()), 'Production', 'Stage Transition', 'Order #ORD-001 transitioned from Assembly to Testing. Performed by John Smith', 'ORD-001', 'ProductOrder', 1, 'John Smith', 'Info', '192.168.1.100'),
    (DATEADD(MINUTE, -50, GETDATE()), 'Production', 'Production Start', 'Order #ORD-005 started on assembly line', 'ORD-005', 'ProductOrder', 2, 'Jane Doe', 'Info', '192.168.1.101'),
    
    -- Critical Events
    (DATEADD(HOUR, -1, GETDATE()), 'Inventory', 'Insufficient Inventory', 'Cannot consume 100 units of GPU-RTX-4090. Only 25 available', 'ORD-006', 'Inventory', 1, 'John Smith', 'Critical', '192.168.1.100'),
    (DATEADD(HOUR, -8, GETDATE()), 'System', 'Sync Failed', 'ERP synchronization failed: Connection timeout', NULL, 'System', NULL, 'System', 'Critical', NULL);

GO

-- Verify the data was inserted
SELECT 
    COUNT(*) AS TotalLogs,
    SUM(CASE WHEN Category = 'Production' THEN 1 ELSE 0 END) AS ProductionLogs,
    SUM(CASE WHEN Category = 'Quality' THEN 1 ELSE 0 END) AS QualityLogs,
    SUM(CASE WHEN Category = 'Inventory' THEN 1 ELSE 0 END) AS InventoryLogs,
    SUM(CASE WHEN Category = 'System' THEN 1 ELSE 0 END) AS SystemLogs,
    SUM(CASE WHEN Severity = 'Critical' THEN 1 ELSE 0 END) AS CriticalLogs
FROM ProductionActivityLogs;
GO

-- View recent logs
SELECT TOP 10 
    Timestamp,
    Category,
    EventType,
    EventDetails,
    ReferenceId,
    UserName,
    Severity
FROM ProductionActivityLogs
ORDER BY Timestamp DESC;
GO

PRINT '? Test data inserted successfully!'
PRINT '?? Check the results above to verify'
PRINT '?? Now navigate to: https://localhost:5001/Manufacturer/ProductionActivityLogs'
