namespace AdopcionesLima.Domain
{
    public class UsuarioRol : BaseDomain
    {
        public string Nombre { get; set; }

        public ICollection<Usuario> Usuarios { get; set; }
    }
}