namespace AdopcionesLima.Domain
{
    public abstract class BaseDomain
    {
        public Guid Id { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}