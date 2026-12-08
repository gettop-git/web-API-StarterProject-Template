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
        public async Task<ActionResult<IEnumerable<ProductDTO>>> Get( string? name, int? minPrice, int? maxPrice, string? desc,  [FromQuery] int[]? categoriesId ,int position = 1, int skip = 8)
        {

             IEnumerable < Product > newproductList=  await productsservice.GetAllProducts(name,minPrice,maxPrice,desc, categoriesId, position,skip);
            if (newproductList == null)
                return NotFound();
            IEnumerable<ProductDTO> productDTOs = _mapper.Map<IEnumerable<ProductDTO>>(newproductList);
            return Ok(productDTOs);
            //return _mapper.Map<IEnumerable<ProductDTO>>(newproductList);
        }

        // GET api/<ProductsController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDTO>> Get(int id)
        {
            Product product = await productsservice.GetProduct(id);
            if (product == null)
                return NotFound();
            ProductDTO productDTO = _mapper.Map<Product, ProductDTO>(product);
            return Ok(productDTO);
        }

        
    }
}
