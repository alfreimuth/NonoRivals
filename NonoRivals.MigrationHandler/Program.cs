using NonoRivals.PL.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// Add service to project
builder.Services.AddDbContext<NonoRivalsEntities>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("NonoRivalsConnection"),
    builder =>
    {
        builder.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
    }
));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
        .CreateLogger("MigrationHandler");
    var db = scope.ServiceProvider.GetRequiredService<NonoRivalsEntities>();

    var connectionString = db.Database.GetConnectionString();
    logger.LogInformation("Using database connection: {ConnectionString}", connectionString);

    var applied = (await db.Database.GetAppliedMigrationsAsync()).ToList();
    var pending = (await db.Database.GetPendingMigrationsAsync()).ToList();

    logger.LogInformation("Applied migrations before update: {Count}", applied.Count);
    logger.LogInformation("Pending migrations before update: {Count}", pending.Count);

    foreach (var migration in pending)
    {
        logger.LogInformation("Pending migration: {Migration}", migration);
    }

    await db.Database.MigrateAsync();

    var appliedAfter = (await db.Database.GetAppliedMigrationsAsync()).ToList();
    logger.LogInformation("Applied migrations after update: {Count}", appliedAfter.Count);
}
