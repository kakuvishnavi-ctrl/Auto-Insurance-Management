using AutoInsurance__Management_System.Data;
using AutoInsurance__Management_System.Services;
using AutoInsuranceManagementSystemProject.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

string conString = builder.Configuration.GetConnectionString("SqlCon");
builder.Services.AddDbContextPool<AutoInsuranceDbContext>(options => options.UseSqlServer(conString));
builder.Services.AddTransient<IPolicyService, PolicyService>();
builder.Services.AddTransient<IClaimService, ClaimService>();
builder.Services.AddTransient<IPaymentService, PaymentService>();
builder.Services.AddTransient<ISupportService, SupportService>();
// builder.Services.AddTransient(<IAuthService, AuthService >);

// Add session services
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Add session middleware
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
