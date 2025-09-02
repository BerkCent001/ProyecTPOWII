using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace AplicacionPOWII.Models
{
    [Table("GALPON")]
    public class Galpon
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_galpon")]
        public int IdGalpon { get; set; }

        [ForeignKey("Granja")]
        [Column("id_granja")]
        public int IdGranja { get; set; }

        [Required]
        [Column("capacidad")]
        public int Capacidad { get; set; }

        [Column("temperatura_optima", TypeName = "decimal(4,2)")]
        public decimal? TemperaturaOptima { get; set; }

        [Column("humedad_optima", TypeName = "decimal(4,2)")]
        public decimal? HumedadOptima { get; set; }

        [MaxLength(20)]
        [Column("estado")]
        [UnconditionalSuppressMessage("Trimming", "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code", Justification = "<Pending>")]
        public string Estado { get; set; } = "Activo";

        // Navegación
        public virtual required Granja Granja { get; set; }
        public virtual required ICollection<InventarioAlimento> InventariosAlimentos { get; set; }
        public virtual required ICollection<Pollo> Pollos { get; set; }
    }
}