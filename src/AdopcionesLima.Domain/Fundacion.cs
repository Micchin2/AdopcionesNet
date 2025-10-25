namespace AdopcionesLima.Domain
{
    public class Fundacion : BaseDomain
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string WebSite { get; set; }
        public string Imagen { get; set; }

        public ICollection<Animal> Animales { get; set; }
        public ICollection<Usuario> Usuarios { get; set; }
    }
}