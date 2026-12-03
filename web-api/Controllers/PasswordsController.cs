using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace web_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PasswordsController : ControllerBase
        
    {
        private readonly IMapper _mapper;
        IUserService passwordservice;
        public PasswordsController(IUserService userservice, IMapper mapper)
        {
            _mapper = mapper;
            this.passwordservice = userservice;
        }
      

        // POST api/<PasswordsController>
        [HttpPost ("password")]
        public IActionResult Post([FromBody] string password)
        {
            var result = passwordservice.CheckPassword(password);

            return Ok(result);
        }

        
    }
}
