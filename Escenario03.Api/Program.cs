using Escenario03.Dominio.Entidades;
using Escenario03.Dominio.Interfaces;
using Escenario03.Dominio.Mediator;

IChatMediator sala = new SalaChat();

var ana = new UsuarioChat(new Usuario(Guid.NewGuid(), "Ana"), sala);
var luis = new UsuarioChat(new Usuario(Guid.NewGuid(), "Luis"), sala);
var marta = new UsuarioChat(new Usuario(Guid.NewGuid(), "Marta"), sala);

sala.RegistrarUsuario(ana);
sala.RegistrarUsuario(luis);
sala.RegistrarUsuario(marta);

Console.WriteLine("=== Demo Mediator ===");
ana.Enviar("Hola a todos!");
luis.Enviar("Hola Ana, ¿cómo estás?");

Console.WriteLine("\nBandeja de Luis:");
foreach (var m in luis.ObtenerMensajesRecibidos())
    Console.WriteLine($"  {m}");

Console.WriteLine("\nBandeja de Marta:");
foreach (var m in marta.ObtenerMensajesRecibidos())
    Console.WriteLine($"  {m}");
Console.WriteLine("=====================\n");

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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
