using loguinsimple.Application.Dtos;
using loguinsimple.Application.Interfaces;
using loguinsimple.Domain.Entities;
namespace loguinsimple.Application.Services;

using loguinsimple.Application.Exceptions;
using loguinsimple.Application.Interfaces;
public class ProductosService : IProductosService
{
    private readonly IRepository<Productos> _repository;
    public ProductosService(IRepository<Productos> repository) => _repository = repository;
 
    public async Task<List<ProductosDto>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await _repository.GetAllAsync(null, ct);
        return items.OrderBy(x => x.Id).Select(ToDto).ToList();
    }
 
    public async Task<ProductosDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var e = await _repository.GetByIdAsync(id, ct);
        return e is null ? null : ToDto(e);
    }
 
    public async Task<ProductosDto> CreateAsync(ProductosDto dto, CancellationToken ct = default)
    {
        var e = new Productos();
        Apply(e, dto);
        await _repository.AddAsync(e, ct);
        return ToDto(e);
    }
 
    public async Task<ProductosDto?> UpdateAsync(int id, ProductosDto dto, CancellationToken ct = default)
    {
        var e = await _repository.GetByIdAsync(id, ct);
        if (e is null) return null;
        Apply(e, dto);
        await _repository.UpdateAsync(e, ct);
        return ToDto(e);
    }
 
    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var e = await _repository.GetByIdAsync(id, ct);
        if (e is null) return false;
        await _repository.DeleteAsync(e, ct);
        return true;
    }
 
    public async Task<List<LookupDto>> LookupAsync(CancellationToken ct = default)
    {
        var items = await _repository.GetAllAsync(null, ct);
        return items.OrderBy(x => x.Nombre).Select(x => new LookupDto(x.Id, x.Nombre)).ToList();
    }
 
 private static ProductosDto ToDto(Productos e) => new()
    {
        Id = e.Id, Nombre = e.Nombre, Precio = e.Precio, CategoriaId = e.CategoriaId
    };
 
private static void Apply(Productos e, ProductosDto d)
    {
        if (d.Precio < 0) throw new BusinessException("El precio no puede ser negativo.");
        e.Nombre = d.Nombre.Trim();
        e.Precio = d.Precio;
        e.CategoriaId = d.CategoriaId;
    }


}