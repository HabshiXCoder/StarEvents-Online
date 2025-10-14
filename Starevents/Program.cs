using Microsoft.EntityFrameworkCore;
using Starevents.Data;
using Starevents.Models;
using Microsoft.AspNetCore.Identity;
using Starevents.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<StareventsDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"))
// .UseLazyLoadingProxies() // Uncomment if using lazy loading
);

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<StareventsDbContext>()
    .AddDefaultTokenProviders()
    .AddDefaultUI();

builder.Services.AddControllersWithViews();

// Register custom services for loose coupling
builder.Services.AddScoped<IEmailSender, EmailSender>();
builder.Services.AddScoped<IStripePaymentService, StripePaymentService>();
builder.Services.AddScoped<IQRCodeGenerator, QRCodeGenerator>();

var app = builder.Build();

// Auto-migrate database (for dev/local, not recommended for production)
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<StareventsDbContext>();
    dbContext.Database.Migrate();

    // --- Seed or update default roles (Admin, Customer, Organizer) ---
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    // Ensure required roles exist
    string[] roles = new[] { "Admin", "Customer", "Organizer" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    // --- Seed or update default Admin user ---
    var adminEmail = "admin@starevents.lk";
    var adminPassword = "AdminPassword123!";
    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser == null)
    {
        var newAdmin = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FullName = "Default Admin",
            Address = "123 Admin Street",
            ProfileImage = null,
            DateOfBirth = DateTime.Now.AddYears(-30),
            CreatedAt = DateTime.Now
        };
        var createResult = await userManager.CreateAsync(newAdmin, adminPassword);
        if (createResult.Succeeded)
        {
            await userManager.AddToRoleAsync(newAdmin, "Admin");
        }
    }
    else
    {
        // Update admin fields if needed
        bool updated = false;
        if (adminUser.FullName != "Default Admin") { adminUser.FullName = "Default Admin"; updated = true; }
        if (adminUser.Address != "123 Admin Street") { adminUser.Address = "123 Admin Street"; updated = true; }
        if (adminUser.ProfileImage != null) { adminUser.ProfileImage = null; updated = true; }
        if (adminUser.DateOfBirth != DateTime.Now.AddYears(-30)) { adminUser.DateOfBirth = DateTime.Now.AddYears(-30); updated = true; }
        if (adminUser.CreatedAt.Date != DateTime.Now.Date) { adminUser.CreatedAt = DateTime.Now; updated = true; }

        if (updated)
        {
            await userManager.UpdateAsync(adminUser);
        }

        // Update admin password (if needed)
        // Only reset if you want to force the known password every time you deploy.
        var token = await userManager.GeneratePasswordResetTokenAsync(adminUser);
        var passwordResult = await userManager.ResetPasswordAsync(adminUser, token, adminPassword);
        // Optionally check passwordResult.Succeeded

        // Ensure admin role assignment
        if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
    // --- End admin seeding ---
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();