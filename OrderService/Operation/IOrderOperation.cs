using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OrderService.Models;

namespace OrderService.Operation
{
    public interface IOrderOperation
    {
        Order CreateOrder(Order order);
        IEnumerable<Order> GetOrders();
    }
}