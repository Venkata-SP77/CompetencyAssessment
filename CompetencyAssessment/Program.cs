using DLCompetencyAssessments.DLAbstract;
using DLCompetencyAssessments.DLRepository;
using DLCompetencyAssessments.Model; // Your namespace for UserContext
using Microsoft.AspNetCore.Authentication.Cookies; // Add this import
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IDLUserDetails, DLUserDetails>();



builder.Services.AddDbContext<UserContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("UserContext")));
 

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
    });
builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();  // Needed for session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // session timeout
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.UseSession(); // <-- add this BEFORE MapControllerRoute


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=CaseStudyMapping}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
