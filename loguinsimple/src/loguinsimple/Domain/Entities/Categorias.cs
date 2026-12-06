namespace loguinsimple.Domain.Entities;
 
public class Categorias
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public ICollection<Productos> Productos { get; set; } = new List<Productos>();
}