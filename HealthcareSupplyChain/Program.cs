using HealthcareSupplyChain.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.IO;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<SupplyContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SupplyDb"))); 

builder.Services.AddControllersWithViews();

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SupplyContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Seed");

    await db.Database.MigrateAsync();

    var xmlPath = Path.Combine(app.Environment.ContentRootPath, "data", "seed.supply.xml");
    if (File.Exists(xmlPath))
        await XmlSupplySeeder.ImportAsync(db, xmlPath, logger);
}


app.MapGet("/admin/export-xml", async (SupplyContext db) =>
{
    var xdoc = await XmlSupplySeeder.ExportAsync(db);
    using var ms = new MemoryStream();
    xdoc.Save(ms);
    return Results.File(ms.ToArray(), "application/xml", "export.supply.xml");
});

app.Run();
