using Microsoft.EntityFrameworkCore;
using NonoRivals.PL.Data;
using NonoRivals.API.Services;
using NonoRivals.API.Helpers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add Entity Framework Core DbContext
var connectionString = builder.Configuration.GetConnectionString("NonoRivalsConnection");
builder.Services.AddDbContext<NonoRivalsEntities>(options =>
    options.UseSqlServer(connectionString));

// Add AppSettings configuration
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

// Add application services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITournamentRolloverService, TournamentRolloverService>();
builder.Services.AddHostedService<TournamentRolloverHostedService>();

// Add CORS to allow UI to call this API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorUI", policy =>
        policy.WithOrigins("https://localhost:7032")  // Your Blazor UI URL
              .AllowAnyMethod()
              .AllowAnyHeader());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Enable CORS before UseAuthorization
app.UseCors("AllowBlazorUI");

app.UseAuthorization();

app.MapControllers();

app.Run();
