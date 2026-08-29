using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PaymentService.Model;
using PaymentService.Operation;

namespace PaymentService.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {private readonly IPaymentOperation _paymentOperation;

        public PaymentController(IPaymentOperation paymentOperation)
        {
            _paymentOperation = paymentOperation;
        }

        [HttpPost]
        public IActionResult CreatePayment(Payment payment)
        {
   
            var result = _paymentOperation.CreatePayment(payment);

            if (result != null)
            {
                return Ok("Payment created successfully.");
            }

            return BadRequest("Payment creation failed.");
        }

        [HttpGet]
        public ActionResult<IEnumerable<Payment>> GetPayments()
        {
            return Ok(_paymentOperation.GetPayments());
        }
    }
}