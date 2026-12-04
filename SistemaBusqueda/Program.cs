using Microsoft.EntityFrameworkCore;
using SistemaBusqueda.Data;
using SistemaBusqueda.Services;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<SGPAContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("SGPAConnection")));

// Add services to the container.
builder.Services.AddControllersWithViews();

//  Servicio para almacenamiento de PDFs
builder.Services.AddScoped<PdfStorageService>();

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

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
