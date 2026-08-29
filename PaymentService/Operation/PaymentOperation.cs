using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PaymentService.Data;
using PaymentService.Model;

namespace PaymentService.Operation
{
    public class PaymentOperation : IPaymentOperation
    {
       private readonly PaymentDbContext _context;

        public PaymentOperation(PaymentDbContext context)
        {
            _context = context;
        }

        public Payment CreatePayment(Payment payment)
        {
            payment.CreatedAt = DateTime.UtcNow;
            _context.Payments.Add(payment);

            int result = _context.SaveChanges();

            if (result > 0)
            {
                return payment;
            }

            return new Payment();
        }

        public IEnumerable<Payment> GetPayments()
        {
            return _context.Payments.ToList();
        }
    }
}