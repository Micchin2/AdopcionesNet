namespace AdopcionesLima.Domain
{
    public class Usuario : BaseDomain
    {
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string Password { get; set; }
        public Guid FundacionId { get; set; }
        public Fundacion? Fundacion { get; set; }
        public Guid RolId { get; set; }
        public UsuarioRol UsuarioRol { get; set; }
    }
}