using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BusinessApp.Data;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("BusinessAppContextConnection") ?? throw new InvalidOperationException("Connection string 'BusinessAppContextConnection' not found.");;

builder.Services.AddDbContext<BusinessAppContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<BusinessAppContext>();

builder.Services.AddRazorPages(); // enable Razor Pages (Identity)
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

app.UseAuthentication(); // must come before UseAuthorization
app.UseAuthorization();

app.MapStaticAssets();

app.MapRazorPages(); // map Identity Razor Pages

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
