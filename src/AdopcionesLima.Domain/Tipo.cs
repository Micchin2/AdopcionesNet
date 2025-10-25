namespace AdopcionesLima.Domain
{
    public class Tipo : BaseDomain
    {
        public string Nombre { get; set; }
        public ICollection<Animal> Animales { get; set; }
    }
}