using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using OrderService.Models;
using OrderService.Operation;

namespace OrderService.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderOperation _orderOperation;

        public OrderController(IOrderOperation orderOperation)
        {
            _orderOperation = orderOperation;
        }

        // GET: api/Orders
        [HttpGet]
        public IActionResult GetAllOrders()
        {
            var orders = _orderOperation.GetOrders();

            return Ok(orders);
        }
        // POST: api/Order
        [HttpPost]
        public IActionResult AddOrder(Order order)
        {
            Order order1 = _orderOperation.CreateOrder(order);

            if (order1 is not null)
            {
                return Ok("Order added successfully.");
            }

            return BadRequest("Unable to add Order.");
        }
    }
}