using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OrderService.Models
{
    public class Order
    {
        public Guid OrderId{get;set;}
        public string? OrderName{get;set;}
        public string? OrderStatus{get;set;}
        public DateTime? CreatedAt{get;set;}
    }
}