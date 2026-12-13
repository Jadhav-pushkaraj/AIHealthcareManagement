using AIHealthcareManagement.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    
    // Ensure database and tables exist
    context.Database.EnsureCreated();

    // If no users exist, insert a default doctor user
    if (!context.Users.Any())
    {
        context.Roles.Add(new AIHealthcareManagement.Models.Role { RoleName = "Doctor" });
        context.SaveChanges();

        context.Users.Add(new AIHealthcareManagement.Models.User
        {
            Username = "drsmith",
            Email = "smith@test.com",
            PasswordHash = "hash123",
            RoleId = 1,
            IsActive = true,
            IsEmailVerified = true,
            CreatedAt = DateTime.Now
        });
        context.SaveChanges();
    }
}
app.Run();