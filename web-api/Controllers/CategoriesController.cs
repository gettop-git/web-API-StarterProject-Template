using AutoMapper;
using DTO;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace web_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly IMapper _mapper;
        ICategoriesService categoriesservice;
        public CategoriesController(ICategoriesService categoriesservice, IMapper mapper)
        {
            _mapper = mapper;
            this.categoriesservice = categoriesservice;
        }
        // GET: api/<CategoriesController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDTO>>> Get()
        {
            IEnumerable<Category> newListCategory= await categoriesservice.GetAllCategories();
            if (newListCategory == null)
                return NotFound();
            IEnumerable<CategoryDTO> categoriesDTO = _mapper.Map<IEnumerable<Category>, IEnumerable<CategoryDTO>>(newListCategory);
            return Ok(categoriesDTO);
            //return _mapper.Map < IEnumerable<CategoryDTO>>(newListCategory);
           
        }

        

       
    }
}
