using System.ComponentModel.DataAnnotations;
namespace Almacen.Application.Dtos;
 
public class ProductosDto
{
    public int? Id { get; set; }
 
    [Required(ErrorMessage = "Nombre es obligatorio.")]
    [MaxLength(500, ErrorMessage = "Nombre admite máximo 500 caracteres.")]
    public string Nombre { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Precio es obligatorio.")]
    [Range(0, double.MaxValue, ErrorMessage = "Precio debe ser un valor positivo.")]
    public decimal Precio { get; set; }
    
    [Required(ErrorMessage = "Categoria es obligatoria.")]
    public int CategoriaId { get; set; }
}
 