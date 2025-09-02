using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace AplicacionPOWII.Models
{
    [Table("PROVEEDOR")]
    public class Proveedor
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_proveedor")]
        public int IdProveedor { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("nombre")]
        [UnconditionalSuppressMessage("Trimming", "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code", Justification = "<Pending>")]
        public required string Nombre { get; set; }

        [MaxLength(100)]
        [Column("contacto")]
        [UnconditionalSuppressMessage("Trimming", "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code", Justification = "<Pending>")]
        public required string Contacto { get; set; }

        [MaxLength(15)]
        [Column("telefono")]
        [UnconditionalSuppressMessage("Trimming", "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code", Justification = "<Pending>")]
        public required string Telefono { get; set; }

        [MaxLength(100)]
        [Column("tipo_producto")]
        [UnconditionalSuppressMessage("Trimming", "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code", Justification = "<Pending>")]
        public required string TipoProducto { get; set; }

        // Relación con InventarioAlimento (opcional, si la necesitas)
        public virtual required ICollection<InventarioAlimento> InventariosAlimentos { get; set; }
    }
}