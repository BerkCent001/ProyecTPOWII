using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("PRODUCTO_FINAL")]
public class ProductoFinal
{
    [Key]
    public int IdProducto { get; set; }
    public int IdProcesamiento { get; set; }
    public required string TipoProducto { get; set; }
    public decimal PesoProducto { get; set; }
    public decimal PrecioKg { get; set; }
    public DateTime FechaEmpaque { get; set; }
    public DateTime FechaCaducidad { get; set; }
}
