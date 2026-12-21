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
        public async Task<ActionResult<OrderDTOResponse>> Get(int id)
        {
            Order order = await orderservice.GetOrderById(id);
            if (order != null)
            {
                OrderDTOResponse orderdto = _mapper.Map<OrderDTOResponse>(order);
                return Ok(orderdto);
            }
            return NoContent();
        }

        // POST api/<OrdersController>9
        [HttpPost]
        public async Task<ActionResult<OrderDTOResponse>> Post([FromBody] OrderDTORequest orderDTORequest)
        {
            Order order=_mapper.Map<Order>(orderDTORequest);
            Order neworder;
            try
            {
                neworder = await orderservice.AddOrder(order);
            }
            catch (OrderTotalMismatchException exception)
            {
                return BadRequest(exception.Message);
            }
            OrderDTOResponse orderdtoget = _mapper.Map<Order, OrderDTOResponse>(neworder);
            //OrderDTOResponse orderdtoget = _mapper.Map<OrderDTOResponse>(neworder);
            if (orderdtoget == null)
            {
                return BadRequest("Invalid order data");
            }



            return CreatedAtAction(nameof(Get), new { id = orderdtoget.Id }, orderdtoget);

        }

       

      
    }
}
