using Microsoft.EntityFrameworkCore;
using Universidade.Application.Interfaces;
using Universidade.Application.Services;
using Universidade.Infrastructure;
using Universidade.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
    "Server=(localdb)\\MSSQLLocalDB;Database=UniversidadeDb;Trusted_Connection=True;MultipleActiveResultSets=true";

builder.Services.AddDbContext<UniversityDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddScoped<Universidade.Domain.Interfaces.IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IStudentService, StudentService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(name: "default", pattern: "{controller=Students}/{action=Index}/{id?}");

app.Run();
