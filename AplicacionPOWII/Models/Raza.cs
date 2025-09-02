using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace AplicacionPOWII.Models
{
    [Table("RAZA")]
    public class Raza
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_raza")]
        public int IdRaza { get; set; }

        [Required(ErrorMessage = "El nombre de la raza es obligatorio")]
        [MaxLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
        [Column("nombre")]
        [UnconditionalSuppressMessage("Trimming", "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code", Justification = "<Pending>")]
        public string Nombre { get; set; } = string.Empty;

        [Column("descripcion")]
        public string? Descripcion { get; set; }

        [Column("tiempo_crecimiento_dias")]
        public int? TiempoCrecimientoDias { get; set; }

        [Column("peso_ideal", TypeName = "decimal(5,2)")]
        public decimal? PesoIdeal { get; set; }

        // Navegación
        public virtual ICollection<Pollo>? Pollos { get; set; }

        // Métodos útiles
        public bool AlcanzaPesoIdeal(decimal pesoActual) => 
            PesoIdeal.HasValue && pesoActual >= PesoIdeal.Value;
    }
}