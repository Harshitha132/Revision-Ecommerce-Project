using Ecommerce.Application.Data;
using Ecommerce.Application.Models;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Application.Services
{
	public class ProductService
	{
		private readonly ECommerceDbContext _context;

		public ProductService(ECommerceDbContext context)
		{
			_context = context;
		}

		public async Task<List<Product>> GetAllProductsAsync()
		{
			return await _context.Products.ToListAsync();
		}
	}
}