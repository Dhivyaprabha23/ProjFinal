using InvestmentPortfolioApp.Data;
using InvestmentPortfolioApp.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
string conString = builder.Configuration.GetConnectionString("sqlcon");
builder.Services.AddDbContextPool<InvestmentDbContext>(options => options.UseSqlServer(conString));
builder.Services.AddTransient<IUserService, UserService>();
builder.Services.AddTransient<IPortfolioService, PortfolioService>();
builder.Services.AddTransient<IPerformanceService, PerformanceService>();
builder.Services.AddTransient<IAssetService, AssetService>();
builder.Services.AddTransient<IRiskService, RiskService>();
builder.Services.AddTransient<IReportService, ReportService>();
builder.Services.AddSession();
builder.Services.AddDistributedMemoryCache();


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
app.UseRouting();
app.UseSession();

app.UseAuthorization();

app.UseStaticFiles();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllers(); // Enables attribute routing for API controllers

app.Run();
