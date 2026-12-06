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
        public async Task<ActionResult<UserDTOResponse>> Get(int id)
        {
            
            User user= await userservice.GetUserById(id);
            if (user != null)
            {
                UserDTOResponse newUser =_mapper.Map<UserDTOResponse>(user);
                return Ok(newUser);
            }
            return NoContent();
        }

        // POST api/<UsersController>
        [HttpPost]
        public async Task<ActionResult<UserDTOResponse>> Post([FromBody] UserDTORequest user)
        {
            int score = userservice.CheckPassword(user.Password);
            if (score < configuration.GetValue<int>("password",3))
                return BadRequest("הסיסמה חלשה מדי");
            User UserTo=_mapper.Map<User>(user);
            User newuser= await userservice.AddUser(UserTo);
            if (newuser == null)
            {
                return BadRequest("Invalid user data");
            }
     
            UserDTOResponse added =_mapper.Map<User,UserDTOResponse>(newuser);


            return CreatedAtAction(nameof(Get), new { id = added.Id }, added);
        }

        //POST api/<Users>/login
        [HttpPost("login")]
        public async Task<ActionResult<LogInUserDTO>> Login([FromBody] Userin userin)
        { 
            User inUser= await userservice.UserLogIn(userin);
          
            if(inUser == null)
            {
                return NoContent();
            }
            logger.LogInformation("user succesfully login");
            LogInUserDTO newUser = _mapper.Map<LogInUserDTO>(inUser);
            return Ok(newUser);


        }




        



        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult<UserDTOResponse>> Put(int id, [FromBody] UserDTORequest user)
        {
            int score = userservice.CheckPassword(user.Password);
            //The assignment asks to keep the password strength parameter in appsettings and read it with IConfiguration, not to write it in the code
            if (score < 3)
                return BadRequest("הסיסמה חלשה מדי");
            User UserTo = _mapper.Map<User>(user);
            User updateUser= await userservice.UpdateUserById(id,UserTo);
            if(updateUser == null)
            {
                return NoContent();
            }
            UserDTOResponse newUser = _mapper.Map<UserDTOResponse>(updateUser);
            return Ok(newUser);
            
        }

       
    }
}
