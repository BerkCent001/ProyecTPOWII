using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace AplicacionPOWII.Models
{
    [Table("POLLO")]
    public class Pollo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_pollo")]
        public int IdPollo { get; set; }

        [ForeignKey("Galpon")]
        [Column("id_galpon")]
        public int IdGalpon { get; set; }

        [ForeignKey("Raza")]
        [Column("id_raza")]
        public int IdRaza { get; set; }

        [Column("fecha_nacimiento")]
        public DateTime? FechaNacimiento { get; set; }

        [Column("peso_actual", TypeName = "decimal(5,2)")]
        public decimal PesoActual { get; set; }

        [MaxLength(20)]
        [Column("estado")]
        [UnconditionalSuppressMessage("Trimming", "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code", Justification = "<Pending>")]
        public string Estado { get; set; } = "Crecimiento";

        [Column("fecha_ingreso")]
        public DateTime FechaIngreso { get; set; } = DateTime.Now;

        // Navegación
        public virtual Galpon? Galpon { get; set; }
        public virtual Raza? Raza { get; set; }
        public virtual ICollection<RegistroSalud>? RegistrosSalud { get; set; }
        public virtual Procesamiento? Procesamiento { get; set; }

        // Métodos útiles
        public int EdadEnDias() => FechaNacimiento.HasValue ? 
            (DateTime.Now - FechaNacimiento.Value).Days : 0;

        public bool EstaListoParaProcesar() => Estado == "Listo";

        public bool RequiereAtencionMedica() => 
            RegistrosSalud?.Any(rs => rs.Tratamiento != null && !string.IsNullOrEmpty((string?)rs.Tratamiento)) ?? false;
    }

    public class Procesamiento
    {
    }

    public class RegistroSalud
    {
        public object? Tratamiento { get; internal set; }
    }
}