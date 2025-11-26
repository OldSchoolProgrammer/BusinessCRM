using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.UI.Services;
using BusinessApp.Services;
var builder = WebApplication.CreateBuilder(args);
// Register IEmailSender using Gmail SMTP credentials from environment variables
var smtpUser = Environment.GetEnvironmentVariable("PANDORA_SMTP_USER");
var smtpPass = Environment.GetEnvironmentVariable("PANDORA_SMTP_PASS");

if (!string.IsNullOrWhiteSpace(smtpUser) && !string.IsNullOrWhiteSpace(smtpPass))
{
    // Configure real SMTP sender (Gmail)
    builder.Services.AddTransient<IEmailSender>(sp =>
        new SmtpEmailSender(
            smtpUser: smtpUser!,
            smtpPass: smtpPass!,
            host: "smtp.gmail.com",
            port: 587,
            enableSsl: true,
            logger: sp.GetRequiredService<ILogger<SmtpEmailSender>>()));
}
else
{
    // Fallback: no-op sender so app continues to work in dev without secrets
    builder.Services.AddSingleton<IEmailSender, BusinessApp.Services.NoOpEmailSender>();
    builder.Services.Configure<Microsoft.Extensions.Logging.LoggerFilterOptions>(options => { });
}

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
