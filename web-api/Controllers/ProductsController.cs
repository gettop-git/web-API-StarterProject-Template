using AutoMapper;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Services;
using DTO;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace web_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IMapper _mapper;
        IProductsService productsservice;
        public ProductsController (IProductsService productsservice, IMapper mapper)
        {
            _mapper = mapper;
            this.productsservice = productsservice;
        }
        // GET: api/<ProductsController>
        [HttpGet]
        public async Task<IEnumerable<ProductDTO>> Get( string? name, int? minPrice, int? maxPrice, string? desc,  [FromQuery] int[]? categoriesId ,int position = 1, int skip = 8)
        {

             IEnumerable < Product > newproductList=  await productsservice.GetAllProducts(name,minPrice,maxPrice,desc, categoriesId, position,skip);
            return _mapper.Map<IEnumerable<ProductDTO>>(newproductList);
        }

        // GET api/<ProductsController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<ProductsController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<ProductsController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ProductsController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
