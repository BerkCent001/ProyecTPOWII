using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace AplicacionPOWII.Models
{
    [Table("INVENTARIO_ALIMENTO")]
    public class InventarioAlimento
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_alimento")]
        public int IdAlimento { get; set; }

        [ForeignKey("Galpon")]
        [Column("id_galpon")]
        public int IdGalpon { get; set; }

        [ForeignKey("Proveedor")]
        [Column("id_proveedor")]
        public int? IdProveedor { get; set; }

        [MaxLength(100)]
        [Column("tipo_alimento")]
        [UnconditionalSuppressMessage("Trimming", "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code", Justification = "<Pending>")]
        public required string TipoAlimento { get; set; }

        [Column("cantidad_kg", TypeName = "decimal(8,2)")]
        public decimal CantidadKg { get; set; }

        [Column("fecha_compra")]
        public DateTime FechaCompra { get; set; }

        [Column("fecha_caducidad")]
        public DateTime FechaCaducidad { get; set; }

        [Column("costo", TypeName = "decimal(8,2)")]
        public decimal Costo { get; set; }

        // Navegación
        public virtual required Galpon Galpon { get; set; }
        public virtual required Proveedor Proveedor { get; set; }
    }
}