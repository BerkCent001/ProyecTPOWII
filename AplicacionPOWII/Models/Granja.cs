using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace AplicacionPOWII.Models
{
    [Table("GRANJA")]
    public class Granja
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_granja")]
        public int IdGranja { get; set; }

        [Required(ErrorMessage = "El nombre de la granja es obligatorio")]
        [MaxLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        [Column("nombre")]
        [UnconditionalSuppressMessage("Trimming", "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code", Justification = "<Pending>")]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(200, ErrorMessage = "La dirección no puede exceder 200 caracteres")]
        [Column("direccion")]
        [UnconditionalSuppressMessage("Trimming", "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code", Justification = "<Pending>")]
        public string? Direccion { get; set; }

        [MaxLength(15, ErrorMessage = "El teléfono no puede exceder 15 caracteres")]
        [Column("telefono")]
        [UnconditionalSuppressMessage("Trimming", "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code", Justification = "<Pending>")]
        public string? Telefono { get; set; }

        [Column("fecha_creacion")]
        public DateTime? FechaCreacion { get; set; }

        // Navegación
        public virtual ICollection<Galpon>? Galpones { get; set; }
        public virtual ICollection<Empleado>? Empleados { get; set; }

        // Métodos útiles
        public int TotalGalponesActivos() => Galpones?.Count(g => g.Estado == "Activo") ?? 0;
        public int CapacidadTotal() => Galpones?.Sum(g => g.Capacidad) ?? 0;
    }
}