namespace AdopcionesLima.Domain
{
    public class Imagen : BaseDomain
    {
        public string? Image { get; set; }
        public Guid AnimalId { get; set; }
        public Animal Animal { get; set; }
    }
}