var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// register repository + service
builder.Services.AddSingleton<FinalLabWeb.Repositories.IStaffRepository, FinalLabWeb.Repositories.InMemoryStaffRepository>();
builder.Services.AddScoped<FinalLabWeb.Services.IStaffService, FinalLabWeb.Services.StaffService>();



var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Staffs}/{action=Index}/{id?}");

app.Run();
public partial class Program { }
