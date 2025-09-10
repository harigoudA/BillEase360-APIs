using BillEase360.Application.DTOs;
using BillEase360.Application.Interfaces;
using BillEase360.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BillEase360.Infrastructure.Repositories;

public class ProductRepository : IProductService
{
    private readonly BillEase360Context _context;

    public ProductRepository(BillEase360Context context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
    {
        return await _context.Products
             .Select(p => new ProductDto
             {
                 ProductID = p.ProductID,
                 Name = p.Name,
                 SalesPrice = p.SalesPrice,
                 GST_Rate = p.GST_Rate
             })
             .ToListAsync();
    }

    public async Task<ProductDto> GetProductByIdAsync(Guid id)
    {
        return await _context.Products
             .Where(p => p.ProductID == id)
             .Select(p => new ProductDto
             {
                 ProductID = p.ProductID,
                 Name = p.Name,
                 SalesPrice = p.SalesPrice,
                 GST_Rate = p.GST_Rate
             })
             .FirstOrDefaultAsync();
    }
}
