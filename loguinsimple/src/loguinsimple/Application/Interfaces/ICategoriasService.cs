using loguinsimple.Application.Dtos;
namespace loguinsimple.Application.Interfaces;
 
public interface ICategoriaService
{
    Task<List<CategoriasDto>> GetAllAsync(CancellationToken ct = default);
    Task<CategoriasDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<CategoriasDto> CreateAsync(CategoriasDto dto, CancellationToken ct = default);
    Task<CategoriasDto?> UpdateAsync(int id, CategoriasDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    Task<List<LookupDto>> LookupAsync(CancellationToken ct = default);
}