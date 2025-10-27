using System.ComponentModel.DataAnnotations;

namespace ApiProducto.Models
{
    public class Productos
    {
        [Key]
        public Int32 id_producto { get; set; }
        
        public string? codigo { get; set; }
        
        public string? producto { get; set; }
        
        public string? description { get; set; }
        
        public string? presentation { get; set; }
        
        public decimal? precio_costo { get; set; }
        
        public DateTime? fecha_vencimiento { get; set; }
    }
}