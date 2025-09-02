using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace AplicacionPOWII.Models
{
    [Table("EMPLEADO")]
    public class Empleado
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_empleado")]
        public int IdEmpleado { get; set; }

        [ForeignKey("Granja")]
        [Column("id_granja")]
        public int IdGranja { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [MaxLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        [Column("nombre")]
        [UnconditionalSuppressMessage("Trimming", "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code", Justification = "<Pending>")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [MaxLength(100, ErrorMessage = "El apellido no puede exceder 100 caracteres")]
        [Column("apellido")]
        [UnconditionalSuppressMessage("Trimming", "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code", Justification = "<Pending>")]
        public string Apellido { get; set; } = string.Empty;

        [MaxLength(50, ErrorMessage = "El puesto no puede exceder 50 caracteres")]
        [Column("puesto")]
        [UnconditionalSuppressMessage("Trimming", "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code", Justification = "<Pending>")]
        public string? Puesto { get; set; }

        [Column("fecha_contratacion")]
        public DateTime? FechaContratacion { get; set; }

        [Column("salario", TypeName = "decimal(10,2)")]
        public decimal? Salario { get; set; }

        [MaxLength(15, ErrorMessage = "El teléfono no puede exceder 15 caracteres")]
        [Column("telefono")]
        [UnconditionalSuppressMessage("Trimming", "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code", Justification = "<Pending>")]
        public string? Telefono { get; set; }

        // Navegación
        public virtual Granja? Granja { get; set; }
        public virtual Usuario? Usuario { get; set; }
        public virtual ICollection<Procesamiento>? Procesamientos { get; set; }
        public virtual ICollection<TareaEmpleado>? Tareas { get; set; }

        // Métodos útiles
        public string NombreCompleto => $"{Nombre} {Apellido}";
        public int AntiguedadMeses() => FechaContratacion.HasValue ? 
            (DateTime.Now - FechaContratacion.Value).Days / 30 : 0;
    }

    public class TareaEmpleado
    {
    }

    public class Usuario
    {
    }
}