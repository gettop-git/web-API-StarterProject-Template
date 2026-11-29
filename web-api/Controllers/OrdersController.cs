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
    public class OrdersController : ControllerBase
    {
        private readonly IMapper _mapper;
        IOrderService orderservice;
        public OrdersController(IOrderService orderservice, IMapper mapper)
        {
            _mapper = mapper;
            this.orderservice = orderservice;
        }
        // GET: api/<OrdersController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<OrdersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDTOGet>> Get(int id)
        {
            Order order = await orderservice.GetOrderById(id);
            if (order != null)
            {
               OrderDTOGet orderdto= _mapper.Map<OrderDTOGet>(order);
                return Ok(orderdto);
            }
            return NoContent();
        }

        // POST api/<OrdersController>9
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] OrderDTOCreate orderdto)
        {
            Order order=_mapper.Map<Order>(orderdto);
             Order neworder= await orderservice.AddOrder(order);
            OrderDTOGet orderdtoget= _mapper.Map<OrderDTOGet>(neworder);
            if (orderdtoget == null)
            {
                return BadRequest("Invalid order data");
            }



            return CreatedAtAction(nameof(Get), new { id = orderdtoget.UserId }, orderdtoget);

        }

        // PUT api/<OrdersController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<OrdersController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
