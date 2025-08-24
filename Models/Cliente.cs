using System.ComponentModel.DataAnnotations;

namespace ProbandoEF.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        [Required]
        public string? Nombre { get; set; }

        public List<Producto> Productos { get; set; } = new List<Producto>();
    }
}
