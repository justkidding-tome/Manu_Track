using Microsoft.EntityFrameworkCore;
using Manu_Track.Models;
using BCrypt.Net;

namespace Manu_Track.Services
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions options) : base(options)
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

        public DbSet<User> Users { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<ProductItem> ProductItems { get; set; }
        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<StockTransaction> StockTransactions { get; set; }
        public DbSet<ProductOrder> ProductOrders { get; set; }
        public DbSet<ProductTask> ProductTasks { get; set; }
        public DbSet<ProductIssue> ProductIssues { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        // Phase 1: Manufacturing enhancements
        public DbSet<BillOfMaterial> BillOfMaterials { get; set; }
        public DbSet<ProductionStatus> ProductionStatuses { get; set; }
        public DbSet<MaterialConsumption> MaterialConsumptions { get; set; }

        // Phase 2: Quality Control and Advanced Manufacturing
        public DbSet<QualityControl> QualityControls { get; set; }
        public DbSet<ProductDefect> ProductDefects { get; set; }
        public DbSet<QCInspectionPoint> QCInspectionPoints { get; set; }
        public DbSet<ProductionStageTransition> ProductionStageTransitions { get; set; }
        public DbSet<ProductionTimeTracking> ProductionTimeTrackings { get; set; }
        public DbSet<WorkInProgress> WorkInProgress { get; set; }
        public DbSet<MaterialShortageAlert> MaterialShortageAlerts { get; set; }
        public DbSet<ProductionCostTracking> ProductionCostTrackings { get; set; }

        // Production Activity Logs
        public DbSet<ProductionActivityLog> ProductionActivityLogs { get; set; }

        // Sales transactions
        public DbSet<SaleTransaction> SaleTransactions { get; set; }
        public DbSet<SaleItem> SaleItems { get; set; }
        public DbSet<SaleReturn> SaleReturns { get; set; }

        // Quick Wins: Material Waste Tracking and Production Alerts
        public DbSet<MaterialWaste> MaterialWastes { get; set; }
        public DbSet<ProductionAlert> ProductionAlerts { get; set; }

        // Supplier Management
        public DbSet<Supplier> Suppliers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure User entity
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Configure AuditLog relationships
            modelBuilder.Entity<AuditLog>()
                .HasOne(a => a.User)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(a => a.User_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure StockTransaction relationships
            modelBuilder.Entity<StockTransaction>()
                .HasOne(st => st.Inventory)
                .WithMany(i => i.StockTransactions)
                .HasForeignKey(st => st.Inventory_Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StockTransaction>()
                .HasOne(st => st.User)
                .WithMany(u => u.StockTransactions)
                .HasForeignKey(st => st.User_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure ProductTask relationships
            modelBuilder.Entity<ProductTask>()
                .HasOne(pt => pt.ProductOrder)
                .WithMany(po => po.ProductTasks)
                .HasForeignKey(pt => pt.ProductOrder_Id)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProductTask>()
                .HasOne(pt => pt.User)
                .WithMany(u => u.ProductTasks)
                .HasForeignKey(pt => pt.User_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure ProductIssue relationships
            modelBuilder.Entity<ProductIssue>()
                .HasOne(pi => pi.ProductOrder)
                .WithMany(po => po.ProductIssues)
                .HasForeignKey(pi => pi.ProductOrder_Id)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Inventory relationships
            modelBuilder.Entity<Inventory>()
                .HasOne(i => i.ProductItem)
                .WithMany(pi => pi.Inventories)
                .HasForeignKey(i => i.ProductItem_Id)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Role relationships
            modelBuilder.Entity<Role>()
                .HasMany(r => r.RolePermissions)
                .WithOne(rp => rp.Role)
                .HasForeignKey(rp => rp.Role_Id)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Permission relationships
            modelBuilder.Entity<Permission>()
                .HasMany(p => p.RolePermissions)
                .WithOne(rp => rp.Permission)
                .HasForeignKey(rp => rp.Permission_Id)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure RolePermission relationships
            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Role)
                .WithMany(r => r.RolePermissions)
                .HasForeignKey(rp => rp.Role_Id)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Permission)
                .WithMany(p => p.RolePermissions)
                .HasForeignKey(rp => rp.Permission_Id)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure UserRole relationships
            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.User_Id)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany()
                .HasForeignKey(ur => ur.Role_Id)
                .OnDelete(DeleteBehavior.Cascade);

            // Phase 1: Configure BOM relationships
            modelBuilder.Entity<BillOfMaterial>()
                .HasOne(bom => bom.ProductItem)
                .WithMany()
                .HasForeignKey(bom => bom.ProductItem_Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BillOfMaterial>()
                .HasOne(bom => bom.RawMaterial)
                .WithMany()
                .HasForeignKey(bom => bom.RawMaterial_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // Phase 1: Configure ProductionStatus relationships
            modelBuilder.Entity<ProductionStatus>()
                .HasOne(ps => ps.ProductOrder)
                .WithMany(po => po.ProductionStatuses)
                .HasForeignKey(ps => ps.ProductOrder_Id)
                .OnDelete(DeleteBehavior.Cascade);

            // Phase 1: Configure MaterialConsumption relationships
            modelBuilder.Entity<MaterialConsumption>()
                .HasOne(mc => mc.ProductOrder)
                .WithMany(po => po.MaterialConsumptions)
                .HasForeignKey(mc => mc.ProductOrder_Id)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MaterialConsumption>()
                .HasOne(mc => mc.Inventory)
                .WithMany()
                .HasForeignKey(mc => mc.Inventory_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // Phase 2: Configure QualityControl relationships
            modelBuilder.Entity<QualityControl>()
                .HasOne(qc => qc.ProductOrder)
                .WithMany()
                .HasForeignKey(qc => qc.ProdOrder_Id)
                .OnDelete(DeleteBehavior.Cascade);

            // Phase 2: Configure ProductDefect relationships
            modelBuilder.Entity<ProductDefect>()
                .HasOne(pd => pd.QualityControl)
                .WithMany()
                .HasForeignKey(pd => pd.QC_Id)
                .OnDelete(DeleteBehavior.Cascade);

            // Phase 2: Configure ProductionStageTransition relationships
            modelBuilder.Entity<ProductionStageTransition>()
                .HasOne(pst => pst.ProductOrder)
                .WithMany()
                .HasForeignKey(pst => pst.ProdOrder_Id)
                .OnDelete(DeleteBehavior.Cascade);

            // Phase 2: Configure ProductionTimeTracking relationships
            modelBuilder.Entity<ProductionTimeTracking>()
                .HasOne(ptt => ptt.ProductOrder)
                .WithMany()
                .HasForeignKey(ptt => ptt.ProdOrder_Id)
                .OnDelete(DeleteBehavior.Cascade);

            // Phase 2: Configure WorkInProgress relationships
            modelBuilder.Entity<WorkInProgress>()
                .HasOne(wip => wip.ProductOrder)
                .WithMany()
                .HasForeignKey(wip => wip.ProdOrder_Id)
                .OnDelete(DeleteBehavior.Cascade);

            // Phase 2: Configure MaterialShortageAlert relationships
            modelBuilder.Entity<MaterialShortageAlert>()
                .HasOne(msa => msa.ProductOrder)
                .WithMany()
                .HasForeignKey(msa => msa.ProdOrder_Id)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MaterialShortageAlert>()
                .HasOne(msa => msa.BillOfMaterial)
                .WithMany()
                .HasForeignKey(msa => msa.BOM_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // Phase 2: Configure ProductionCostTracking relationships
            modelBuilder.Entity<ProductionCostTracking>()
                .HasOne(pct => pct.ProductOrder)
                .WithMany()
                .HasForeignKey(pct => pct.ProdOrder_Id)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure decimal precision for monetary columns
            modelBuilder.Entity<ProductOrder>()
                .Property(po => po.Sales)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ProductItem>()
                .Property(pi => pi.UnitCost)
                .HasPrecision(18, 2);

            modelBuilder.Entity<BillOfMaterial>()
                .Property(bom => bom.QuantityRequired)
                .HasPrecision(18, 2);

            modelBuilder.Entity<MaterialConsumption>()
                .Property(mc => mc.QuantityConsumed)
                .HasPrecision(18, 2);

            modelBuilder.Entity<MaterialShortageAlert>()
                .Property(msa => msa.ShortageQuantity)
                .HasPrecision(18, 2);

            modelBuilder.Entity<MaterialShortageAlert>()
                .Property(msa => msa.AvailableQuantity)
                .HasPrecision(18, 2);

            modelBuilder.Entity<MaterialShortageAlert>()
                .Property(msa => msa.RequiredQuantity)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ProductionCostTracking>()
                .Property(pct => pct.BudgetedCost)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ProductionCostTracking>()
                .Property(pct => pct.MaterialCost)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ProductionCostTracking>()
                .Property(pct => pct.LaborCost)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ProductionCostTracking>()
                .Property(pct => pct.LaborRate)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ProductionCostTracking>()
                .Property(pct => pct.OverheadCost)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ProductionCostTracking>()
                .Property(pct => pct.TotalActualCost)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ProductionCostTracking>()
                .Property(pct => pct.CostVariancePercentage)
                .HasPrecision(18, 4);

            // Configure SaleTransaction relationships
            modelBuilder.Entity<SaleTransaction>()
                .HasOne(st => st.User)
                .WithMany()
                .HasForeignKey(st => st.User_Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SaleTransaction>()
                .HasMany(st => st.SaleItems)
                .WithOne(si => si.SaleTransaction)
                .HasForeignKey(si => si.SaleTransaction_Id)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure SaleItem relationships
            modelBuilder.Entity<SaleItem>()
                .HasOne(si => si.Inventory)
                .WithMany()
                .HasForeignKey(si => si.Inventory_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure decimal precision for SaleTransaction
            modelBuilder.Entity<SaleTransaction>()
                .Property(st => st.Subtotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleTransaction>()
                .Property(st => st.TaxAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleTransaction>()
                .Property(st => st.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleTransaction>()
                .Property(st => st.AmountTendered)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleTransaction>()
                .Property(st => st.ChangeAmount)
                .HasPrecision(18, 2);

            // Configure decimal precision for SaleItem
            modelBuilder.Entity<SaleItem>()
                .Property(si => si.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleItem>()
                .Property(si => si.TotalPrice)
                .HasPrecision(18, 2);

            // Quick Wins: Configure MaterialWaste relationships
            modelBuilder.Entity<MaterialWaste>()
                .HasOne(mw => mw.ProductOrder)
                .WithMany(po => po.MaterialWastes)
                .HasForeignKey(mw => mw.ProductOrder_Id)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MaterialWaste>()
                .HasOne(mw => mw.Inventory)
                .WithMany()
                .HasForeignKey(mw => mw.Inventory_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // Quick Wins: Configure decimal precision for MaterialWaste
            modelBuilder.Entity<MaterialWaste>()
                .Property(mw => mw.QuantityWasted)
                .HasPrecision(18, 2);

            // Quick Wins: Configure decimal precision for ProductOrder enhancements
            modelBuilder.Entity<ProductOrder>()
                .Property(po => po.YieldPercentage)
                .HasPrecision(5, 2);

            // Configure SaleReturn relationships
            modelBuilder.Entity<SaleReturn>()
                .HasOne(sr => sr.CreatedByUser)
                .WithMany()
                .HasForeignKey(sr => sr.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SaleReturn>()
                .HasOne(sr => sr.ProcessedByUser)
                .WithMany()
                .HasForeignKey(sr => sr.ProcessedBy)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SaleReturn>()
                .HasOne(sr => sr.SaleTransaction)
                .WithMany()
                .HasForeignKey(sr => sr.SaleTransaction_Id)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<SaleReturn>()
                .Property(sr => sr.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleReturn>()
                .HasIndex(sr => sr.ReturnNumber)
                .IsUnique();

            // Configure Supplier relationships
            modelBuilder.Entity<ProductItem>()
                .HasOne(pi => pi.SupplierEntity)
                .WithMany(s => s.ProductItems)
                .HasForeignKey(pi => pi.Supplier_Id)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}