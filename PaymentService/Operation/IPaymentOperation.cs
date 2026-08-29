using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PaymentService.Model;

namespace PaymentService.Operation
{
    public interface IPaymentOperation
    {
        Payment CreatePayment(Payment payment);
        IEnumerable<Payment> GetPayments();
    }
}