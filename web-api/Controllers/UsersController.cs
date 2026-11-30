using AutoMapper;
using DTO;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Services;
using System.Numerics;
using System.Text.Json;
using Zxcvbn;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace web_api.Controllers
{
    

    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IMapper _mapper;
        ILogger<UsersController> logger;
        IUserService userservice; 
        IConfiguration configuration;
        public UsersController(IUserService userservice, IConfiguration configuration, ILogger<UsersController> logger, IMapper mapper)
        {
            _mapper = mapper;
            this.logger=logger;
            this.userservice = userservice;
            this.configuration = configuration;
        }
        //string Filepath = "Data.txt";
        // GET: api/<UsersController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "Chavi", "Giti" };
        }

        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDTOGet>> Get(int id)
        {
            
            User user= await userservice.GetUserById(id);
            if (user != null)
            {
                UserDTOGet newUser=_mapper.Map<UserDTOGet>(user);
                return Ok(newUser);
            }
            return NoContent();
        }

        // POST api/<UsersController>
        [HttpPost]
        //Why are FirstName, LastName and Email empty when the user is saved? The request returns 400 for these required fields: check how the mapping from UserDTOGetPost to User works in Mapper.cs
        public async Task<IActionResult> Post([FromBody] UserDTOGetPost user)
        {
            int score = userservice.CheckPassword(user.password);
            if (score < configuration.GetValue<int>("password",3))
                return BadRequest("הסיסמה חלשה מדי");
            //In C#, local variables are written in camelCase: userTo
            User UserTo=_mapper.Map<User>(user);
            User newuser= await userservice.AddUser(UserTo);
            if (newuser == null)
            {
                return BadRequest("Invalid user data");
            }

            UserDTOTo added=_mapper.Map<UserDTOTo>(newuser);


            return CreatedAtAction(nameof(Get), new { id = added.Id }, added);
        }

        //POST api/<Users>/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Userin userin)
        { 
            User inUser= await userservice.UserLogIn(userin);
          
            if(inUser == null)
            {
                return NoContent();
            }
            logger.LogInformation("user succesfully login");
            UserDTOGet newUser = _mapper.Map<UserDTOGet>(inUser);
            return Ok(newUser);


        }




        



        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] UserDTOGetPost user)
        {
            int score = userservice.CheckPassword(user.password);
            if (score < 3)
                return BadRequest("הסיסמה חלשה מדי");
            User UserTo = _mapper.Map<User>(user);
            User updateUser= await userservice.UpdateUserById(id,UserTo);
            if(updateUser == null)
            {
                return NoContent();
            }
            UserDTOGet newUser = _mapper.Map<UserDTOGet>(updateUser);
            return Ok(newUser);
            
        }

        // DELETE api/<UsersController>/5
        [HttpDelete("{id}")]
        //The assignment asks all functions to use async/await: return Task<IActionResult> and await the service
        public void Delete(int id)
        {
        }
    }
}
