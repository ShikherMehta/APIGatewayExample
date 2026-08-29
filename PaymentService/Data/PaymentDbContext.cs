using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PaymentService.Model;

namespace PaymentService.Data
{
    public class PaymentDbContext : DbContext
    {
     public PaymentDbContext(DbContextOptions<PaymentDbContext> options):base(options)
     {
            
     }   
    public DbSet<Payment> Payments{get;set;}
    }
}