using Escenario03.Dominio.Entidades;
using Escenario03.Dominio.Interfaces;

namespace Escenario03.Dominio.Mediator;

public class UsuarioChat : IUsuarioChat
{
    private readonly IChatMediator _mediador;
    private readonly List<string> _mensajesRecibidos = new();

    public Usuario Usuario { get; }

    public UsuarioChat(Usuario usuario, IChatMediator mediador)
    {
        Usuario = usuario;
        _mediador = mediador;
    }

    public void Enviar(string mensaje)
    {
        _mediador.EnviarMensaje(mensaje, this);
    }

    public void Recibir(string mensaje, string remitente)
    {
        _mensajesRecibidos.Add($"{remitente}: {mensaje}");
    }

    public List<string> ObtenerMensajesRecibidos()
    {
        return _mensajesRecibidos;
    }
}