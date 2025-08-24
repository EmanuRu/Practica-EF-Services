namespace ProbandoEF.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public Decimal Precio { get; set; }

        //clave foranea del cliente
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }
    }
}
