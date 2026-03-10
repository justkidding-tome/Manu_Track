using Manu_Track.Services;
using Manu_Track.Models;
using Manu_Track.Repositories;
using Manu_Track.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add HTTP context accessor for IP address capture
builder.Services.AddHttpContextAccessor();

// Add session support
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddDbContext<ApplicationDBContext>(options => {
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    options.UseSqlServer(connectionString);
});

// Register repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();
builder.Services.AddScoped<IProductOrderRepository, ProductOrderRepository>();
builder.Services.AddScoped<IProductItemRepository, ProductItemRepository>();
builder.Services.AddScoped<IProductTaskRepository, ProductTaskRepository>();
builder.Services.AddScoped<IStockTransactionRepository, StockTransactionRepository>();
builder.Services.AddScoped<IProductIssueRepository, ProductIssueRepository>();
// Phase 1: Manufacturing repositories
builder.Services.AddScoped<IBillOfMaterialRepository, BillOfMaterialRepository>();
builder.Services.AddScoped<IProductionStatusRepository, ProductionStatusRepository>();
builder.Services.AddScoped<IMaterialConsumptionRepository, MaterialConsumptionRepository>();
// Phase 2: Quality Control and Advanced Manufacturing repositories
builder.Services.AddScoped<IQualityControlRepository, QualityControlRepository>();
builder.Services.AddScoped<IProductDefectRepository, ProductDefectRepository>();
builder.Services.AddScoped<IQCInspectionPointRepository, QCInspectionPointRepository>();
builder.Services.AddScoped<IProductionStageTransitionRepository, ProductionStageTransitionRepository>();
builder.Services.AddScoped<IProductionTimeTrackingRepository, ProductionTimeTrackingRepository>();
builder.Services.AddScoped<IWorkInProgressRepository, WorkInProgressRepository>();
builder.Services.AddScoped<IMaterialShortageAlertRepository, MaterialShortageAlertRepository>();
builder.Services.AddScoped<IProductionCostTrackingRepository, ProductionCostTrackingRepository>();
// Production Activity Log repository
builder.Services.AddScoped<IProductionActivityLogRepository, ProductionActivityLogRepository>();

// Register services
builder.Services.AddScoped<AuditLogService>();
builder.Services.AddScoped<PermissionService>();
// Phase 1: Manufacturing service
builder.Services.AddScoped<ManufacturingService>();
// Phase 2: Quality Control and Advanced Manufacturing services
builder.Services.AddScoped<QualityControlService>();
builder.Services.AddScoped<ProductionWorkflowService>();
builder.Services.AddScoped<MaterialsCostService>();
// Production Activity Log service
builder.Services.AddScoped<IProductionActivityLogService, ProductionActivityLogService>();
// Inventory services
builder.Services.AddScoped<ILowStockAlertService, LowStockAlertService>();
builder.Services.AddScoped<IInventoryExportService, InventoryExportService>();
// Unified alert service (replaces redundant LowStockAlertService and MaterialShortageAlerts)
builder.Services.AddScoped<IUnifiedAlertService, UnifiedAlertService>();
// Report services
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IReportExportService, ReportExportService>();
// Email service
builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("SmtpSettings"));
builder.Services.AddScoped<IEmailService, EmailService>();

var app = builder.Build();

// Apply migrations and seed data
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDBContext>();
        
        // Test database connection first
        logger.LogInformation("=== DATABASE INITIALIZATION STARTED ===");
        logger.LogInformation("Testing database connection...");
        
        var canConnect = false;
        try
        {
            canConnect = dbContext.Database.CanConnect();
        }
        catch (Exception connEx)
        {
            logger.LogError(connEx, "Database connection test threw exception: {Message}", connEx.Message);
        }
        
        if (!canConnect)
        {
            var connectionString = dbContext.Database.GetConnectionString();
            var sanitized = connectionString?
                .Replace("password=", "password=***")
                .Replace("Password=", "Password=***")
                .Replace("Pwd=", "Pwd=***")
                .Replace("pwd=", "pwd=***");
            
            logger.LogError("??????????????????????????????????????????????????????????????????");
            logger.LogError("?  CRITICAL: Cannot connect to database!                        ?");
            logger.LogError("??????????????????????????????????????????????????????????????????");
            logger.LogError("Connection String: {ConnectionString}", sanitized);
            logger.LogError("");
            logger.LogError("Possible causes:");
            logger.LogError("1. Database server is not accessible from this hosting environment");
            logger.LogError("2. Incorrect credentials or connection string");
            logger.LogError("3. Firewall blocking the connection");
            logger.LogError("4. Database does not exist");
            logger.LogError("");
            logger.LogError("Application will start in LIMITED MODE - database features unavailable");
            logger.LogError("Please update connection string in appsettings.json and restart");
            logger.LogError("????????????????????????????????????????????????????????????????");
            return; // Exit early but allow app to start
        }
        
        logger.LogInformation("? Database connection successful!");
        logger.LogInformation("Applying migrations...");
        dbContext.Database.Migrate();
        logger.LogInformation("? Migrations applied successfully");

        // Seed or update default roles
        var rolesToCreate = new[] { "superadmin", "admin", "manufacturer", "inventory", "sales" };
        foreach (var roleName in rolesToCreate)
        {
            if (!dbContext.Roles.Any(r => r.RoleName == roleName))
            {
                dbContext.Roles.Add(new Role
                {
                    RoleName = roleName,
                    Description = $"{roleName.ToUpper()} Role",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }
        }
        dbContext.SaveChanges();

        // Migrate existing users to UserRole relationship
        var usersWithoutRoles = dbContext.Users.Where(u => !u.UserRoles.Any()).ToList();
        foreach (var user in usersWithoutRoles)
        {
            if (!string.IsNullOrEmpty(user.Role))
            {
                var role = dbContext.Roles.FirstOrDefault(r => r.RoleName == user.Role.ToLower());
                if (role != null)
                {
                    dbContext.UserRoles.Add(new UserRole
                    {
                        User_Id = user.User_Id,
                        Role_Id = role.Role_Id,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }
        }
        dbContext.SaveChanges();

        // Seed default users if they don't exist
        if (!dbContext.Users.Any(u => u.Email == "superadmin@manutrack.com"))
        {
            var defaultUsers = new[]
            {
                new User
                {
                    Email = "superadmin@manutrack.com",
                    FirstName = "Super",
                    LastName = "Admin",
                    Role = "superadmin",
                    Password = "SuperAdmin123",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new User
                {
                    Email = "admin@manutrack.com",
                    FirstName = "Admin",
                    LastName = "User",
                    Role = "admin",
                    Password = "Admin123",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new User
                {
                    Email = "manufacturer@manutrack.com",
                    FirstName = "Manufacturer",
                    LastName = "User",
                    Role = "manufacturer",
                    Password = "Manufacturer123",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new User
                {
                    Email = "inventory@manutrack.com",
                    FirstName = "Inventory",
                    LastName = "User",
                    Role = "inventory",
                    Password = "Inventory123",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new User
                {
                    Email = "sales@manutrack.com",
                    FirstName = "Sales",
                    LastName = "User",
                    Role = "sales",
                    Password = "Sales123",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };

            foreach (var user in defaultUsers)
            {
                user.HashPassword();
                dbContext.Users.Add(user);
            }

            dbContext.SaveChanges();

            // Assign roles to newly created users
            foreach (var user in defaultUsers)
            {
                var userWithId = dbContext.Users.First(u => u.Email == user.Email);
                if (!dbContext.UserRoles.Any(ur => ur.User_Id == userWithId.User_Id))
                {
                    var role = dbContext.Roles.First(r => r.RoleName == user.Role.ToLower());
                    dbContext.UserRoles.Add(new UserRole
                    {
                        User_Id = userWithId.User_Id,
                        Role_Id = role.Role_Id,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }

            dbContext.SaveChanges();
        }

        // Seed default permissions
        PermissionSeeder.SeedDefaultPermissions(dbContext);
        
        logger.LogInformation("? Database initialization completed successfully");
        logger.LogInformation("????????????????????????????????????????????????????????????????");
    }
    catch (Exception ex)
    {
        logger.LogError("??????????????????????????????????????????????????????????????????");
        logger.LogError("?  ERROR during database initialization                          ?");
        logger.LogError("??????????????????????????????????????????????????????????????????");
        logger.LogError(ex, "Exception: {Message}", ex.Message);
        logger.LogError("Stack Trace: {StackTrace}", ex.StackTrace);
        
        if (ex.InnerException != null)
        {
            logger.LogError("Inner Exception: {InnerMessage}", ex.InnerException.Message);
            logger.LogError("Inner Stack Trace: {InnerStackTrace}", ex.InnerException.StackTrace);
        }
        
        logger.LogError("");
        logger.LogError("Application will start in LIMITED MODE");
        logger.LogError("Database features may not be available");
        logger.LogError("Please review the error above and update configuration");
        logger.LogError("????????????????????????????????????????????????????????????????");
        
        // Don't throw - allow app to start for troubleshooting
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Account/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

// Add session middleware
app.UseSession();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllers();

app.MapControllerRoute(
name: "default",
pattern: "{controller=Account}/{action=Login}/{id?}")
.WithStaticAssets();


app.Run();

