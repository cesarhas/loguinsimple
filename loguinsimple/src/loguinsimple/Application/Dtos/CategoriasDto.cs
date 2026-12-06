using System.ComponentModel.DataAnnotations;
namespace loguinsimple.Application.Dtos;
 
public class CategoriasDto
{
    public int? Id { get; set; }
 
    [Required(ErrorMessage = "Nombre es obligatorio.")]
    [MaxLength(100, ErrorMessage = "Nombre admite máximo 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;
}