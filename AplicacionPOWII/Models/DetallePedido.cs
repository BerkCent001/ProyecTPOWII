using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace AplicacionPOWII.Models
{
    [Table("DETALLE_PEDIDO")]
    public class DetallePedido
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_detalle")]
        public int IdDetalle { get; set; }

        [ForeignKey("Pedido")]
        [Column("id_pedido")]
        public int IdPedido { get; set; }

        [ForeignKey("ProductoFinal")]
        [Column("id_producto")]
        public int IdProducto { get; set; }

        [Column("cantidad")]
        public int Cantidad { get; set; }

        [Column("precio_unitario", TypeName = "decimal(6,2)")]
        public decimal PrecioUnitario { get; set; }

        [Column("subtotal", TypeName = "decimal(10,2)")]
        public decimal Subtotal { get; set; }

        // Navegación
        public virtual required Pedido Pedido { get; set; }
        public virtual required ProductoFinal ProductoFinal { get; set; }
    }
}