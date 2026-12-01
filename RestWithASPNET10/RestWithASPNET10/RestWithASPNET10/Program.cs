using RestWithASPNET10.Services;
using RestWithASPNET10.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddScoped<ICalculatorServices, CalculatorService>();
builder.Services.AddScoped<IPersonServices, PersonServices>();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
