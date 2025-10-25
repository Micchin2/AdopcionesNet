namespace AdopcionesLima.Domain
{
    public class Animal : BaseDomain
    {
        public string Nombre { get; set; }
        public Guid TipoId { get; set; }
        public Tipo Tipo { get; set; }
        public int Edad { get; set; }
        public Estado Estado { get; set; }
        public Genero Genero { get; set; }
        public string Descripcion { get; set; }
        public Vacunas Vacunas { get; set; }
        public Guid FundacionId { get; set; }
        public Fundacion Fundacion { get; set; }
        public ICollection<Imagen> Imagenes { get; set; }

    }
}