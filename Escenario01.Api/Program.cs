using Escenario01.Aplicacion.Interfaces;
using Escenario01.Aplicacion.Servicios;
using Escenario01.Dominio.Builder;
using Escenario01.Dominio.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IAutomovilService, AutomovilService>();
// El Builder se crea nuevo cada vez que se solicita.
builder.Services.AddTransient<IAutomovilBuilder, AutomovilBuilder>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
