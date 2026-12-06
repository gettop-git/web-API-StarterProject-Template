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
        //The assignment asks for a product search with LINQ: filter by description, minimum and maximum price and category ids, page with Skip and Take, and return the total count with CountAsync
        public async Task<IEnumerable<Product>> GetAllProducts(string? name, int? minPrice, int? maxPrice, string? desc, int[]? categoriesId, int position = 1, int skip = 8)
        {

          

            return await _context.Products.Where(product =>
                        (desc == null ? (true) : (product.Description.Contains(desc)))
                        && (name == null ? (true) : (product.ProductName.Contains(name)))
                  && ((minPrice == null) ? (true) : (product.Price >= minPrice))
                 && ((maxPrice == null) ? (true) : (product.Price <= maxPrice))
                 && ((categoriesId.Length == 0) ? (true) : (categoriesId.Contains(product.CategoryId))))
                .OrderBy(product => product.Price).ToListAsync();
        }
        public async Task<Product> GetProduct(int id)
        {
            Product product = await _context.Products.Include(product => product.Category).Where(p => p.Id == id).FirstOrDefaultAsync();
            return product;
        }
    }
}
