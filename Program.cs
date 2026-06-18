using BookStore.Filters;
using BookStore.Repositories;
using Microsoft.AspNetCore.Authentication.Cookies;
using BookStore.Data;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services
    .AddAuthentication(
        CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
    });

builder.Services
    .AddControllersWithViews(options =>
    {
        options.Filters.Add<
            LoggingActionFilter>();
    });
builder.Services.AddDbContext<ApplicationDbContext>(
    options =>
        options.UseSqlServer(
            builder.Configuration.GetConnectionString(
                "DefaultConnection")));
builder.Services.AddScoped<IBookRepository, BookRepositoryDb>();
builder.Services.AddScoped<
    ICategoryRepository,
    CategoryRepositoryDb>();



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
//app.UseExceptionHandler("/Home/Error");
//app.UseStatusCodePagesWithReExecute("/Home/NotFoundPage");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
