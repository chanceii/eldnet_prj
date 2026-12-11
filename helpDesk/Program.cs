using helpDesk.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("HelpDesk")
    ?? throw new InvalidOperationException("Connection string 'HelpDesk' not found.");

builder.Services.AddDbContext<HelpDeskDbContext>(options =>
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 4, 0))));
builder.Services.AddScoped<HelpDeskStore>();

var app = builder.Build();

// Applies any pending migrations at startup (and creates the database if it doesn't exist)
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<HelpDeskDbContext>().Database.Migrate();
}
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

app.Run();
// ...the rest of your Program.cs stays as it is