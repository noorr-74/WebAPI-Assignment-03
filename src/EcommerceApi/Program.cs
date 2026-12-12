using EcommerceApi.Data;
using EcommerceApi.Data.Seeding;
using EcommerceApi.Filters;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ActionTimingFilter>();
    options.Filters.Add<ActionLoggingFilter>();
    options.Filters.Add<ExceptionHandlingFilter>();
});
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=ecommerce.db"));

var app = builder.Build();

// Apply pending migrations, then seed the first-run data.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await StoreSeeder.SeedAsync(db);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program;
