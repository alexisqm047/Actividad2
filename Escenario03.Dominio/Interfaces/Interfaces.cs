using Escenario03.Dominio.Entidades;

namespace Escenario03.Dominio.Interfaces
{
    public interface IUsuarioChat
    {
        Usuario Usuario { get; }
        void Enviar(string mensaje);
        void Recibir(string mensaje, string remitente);
        List<string> ObtenerMensajesRecibidos();
    }

    public interface IChatMediator
    {
        void RegistrarUsuario(IUsuarioChat usuario);
        void EnviarMensaje(string mensaje, IUsuarioChat usuario);
        IUsuarioChat ObtenerUsuarioPorId(Guid id);

        IReadOnlyList<IUsuarioChat> ObtenerUsuariosRegistrados();
    }
}