using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace PrimeVideoApp.Models;

[Table("favoritos")]
public class Favorito
{
    [Key]
    public int IdFavorito { get; set; }

    [Required]
    public string UserId { get; set; } = null!;          // FK -> AspNetUsers.Id

    [ForeignKey(nameof(UserId))]
    public IdentityUser? Usuario { get; set; }

    // Id del contenido (contexto Database First). Sin FK porque vive en otro DbContext.
    public int IdContenido { get; set; }

    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
}
