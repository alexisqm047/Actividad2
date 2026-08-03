namespace Escenario03.Dominio.Entidades
{
    public class Usuario
    {
        public Guid id { get; set; }
        public string nombre { get; set; }

        public Usuario(Guid id, string nombre)
        {
            this.id = id;
            this.nombre = nombre;
        }
    }
} 