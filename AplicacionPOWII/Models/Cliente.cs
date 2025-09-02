using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace AplicacionPOWII.Models;

[Table("CLIENTE")]
public class Cliente
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id_cliente")]
    public int IdCliente { get; set; }

    [Required(ErrorMessage = "El nombre del cliente es obligatorio")]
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

    [Required(ErrorMessage = "El tipo de cliente es obligatorio")]
    [MaxLength(20, ErrorMessage = "El tipo no puede exceder 20 caracteres")]
    [Column("tipo")]
    [UnconditionalSuppressMessage("Trimming", "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code", Justification = "<Pending>")]
    public string Tipo { get; set; } = "Minorista";

    // Navegación
    public virtual ICollection<Pedido>? Pedidos { get; set; }

    // Métodos útiles
    public bool EsMayorista() => Tipo == "Mayorista";
    public bool TienePedidosActivos() => Pedidos?.Any(p => p.Estado != "Entregado" && p.Estado != "Cancelado") ?? false;
}