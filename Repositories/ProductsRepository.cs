using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Repositories
{
    public class ProductsRepository : IProductsRepository
    {

      MyStorDBContext _context;
        public ProductsRepository(MyStorDBContext _context)
        {
            this._context = _context;

        }  
        //The assignment asks the product search to be paged with Skip and Take, and to return the total count with CountAsync: where are they?
        public async Task<IEnumerable<Product>> GetAllProducts(string? name, int? minPrice, int? maxPrice, string? desc, int[]? categoriesId, int position = 1, int skip = 8)
        {

          

            return await _context.Products.Include(product => product.Category).Where(product =>
                        (desc == null ? (true) : (product.Description.Contains(desc)))
                        && (name == null ? (true) : (product.ProductName.Contains(name)))
                  && ((minPrice == null) ? (true) : (product.Price >= minPrice))
                 && ((maxPrice == null) ? (true) : (product.Price <= maxPrice))
                 && ((categoriesId == null || categoriesId.Length == 0) ? (true) : (categoriesId.Contains(product.CategoryId))))
                .OrderBy(product => product.Price).ToListAsync();
        }
        public async Task<Product> GetProduct(int id)
        {
            Product product = await _context.Products.Include(product => product.Category).Where(p => p.Id == id).FirstOrDefaultAsync();
            return product;
        }

        public async Task<Dictionary<int, decimal>> GetProductPrices(IEnumerable<int> productIds)
        {
            return await _context.Products
                .Where(product => productIds.Contains(product.Id))
                .ToDictionaryAsync(product => product.Id, product => product.Price);
        }
    }
}
