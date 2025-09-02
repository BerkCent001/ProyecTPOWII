using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace AplicacionPOWII.Models
{
    [Table("PEDIDO")]
    public class Pedido
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_pedido")]
        public int IdPedido { get; set; }

        [ForeignKey("Cliente")]
        [Column("id_cliente")]
        public int IdCliente { get; set; }

        [Column("fecha_pedido")]
        public DateTime FechaPedido { get; set; }

        [Column("fecha_entrega")]
        public DateTime? FechaEntrega { get; set; }

        [MaxLength(20)]
        [Column("estado")]
        [UnconditionalSuppressMessage("Trimming", "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code", Justification = "<Pending>")]
        public string Estado { get; set; } = "Pendiente";

        [Column("total", TypeName = "decimal(10,2)")]
        public decimal Total { get; set; }

        // Navegación
        public virtual required Cliente Cliente { get; set; }
        public virtual required ICollection<DetallePedido> DetallesPedido { get; set; }
    }
}