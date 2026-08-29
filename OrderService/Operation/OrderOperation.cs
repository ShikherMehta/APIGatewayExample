using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OrderService.Data;
using OrderService.Models;

namespace OrderService.Operation
{
    public class OrderOperation : IOrderOperation
    {
        private readonly OrderDbContext context;
        public OrderOperation(OrderDbContext context)
        {
            this.context= context;
        }
          public Order CreateOrder(Order order)
        {
            order.CreatedAt = DateTime.UtcNow;
            context.Orders.Add(order);

            int result = context.SaveChanges();

            if (result > 0)
            {
                return order;
            }
            return new Order();
        }
        public IEnumerable<Order> GetOrders()
        {
            return context.Orders.ToList();
        }
    }
}