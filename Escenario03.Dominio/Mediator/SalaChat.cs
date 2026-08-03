using Escenario03.Dominio.Interfaces;

namespace Escenario03.Dominio.Mediator;

public class SalaChat : IChatMediator
{
    private readonly List<IUsuarioChat> _usuarios = new();

    public void RegistrarUsuario(IUsuarioChat usuario)
    {
        _usuarios.Add(usuario);
    }

    public void EnviarMensaje(string mensaje, IUsuarioChat remitente)
    {
        foreach (var usuario in _usuarios)
        {
            if (usuario != remitente)
            {
                usuario.Recibir(mensaje, remitente.Usuario.nombre);
            }
        }
    }

    public IUsuarioChat? ObtenerUsuario(Guid usuarioId)
    {
        return _usuarios.FirstOrDefault(u => u.Usuario.id == usuarioId);
    }

    public IReadOnlyList<IUsuarioChat> ObtenerUsuarios()
    {
        return _usuarios.AsReadOnly();
    }

    public IUsuarioChat ObtenerUsuarioPorId(Guid id)
    {
        throw new NotImplementedException();
    }

    public IReadOnlyList<IUsuarioChat> ObtenerUsuariosRegistrados()
    {
        throw new NotImplementedException();
    }
}