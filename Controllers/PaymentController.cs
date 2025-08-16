using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PaymentRequest.DAL;
using PaymentRequest.Models;

namespace PaymentRequest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PaymentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("all")]

        public async Task<ActionResult<Payment>> GetAllPayments()
        {
            var payments = await _context.Payments.ToListAsync();
            if (payments.Count==0 )
            {
                return Ok(new List<Payment>());
            }
            return Ok(payments);
        }

        [HttpPost("pay")]
        public async Task<ActionResult<Payment>> Pay([FromBody] PaymentRQST request)
        {
            if (request.Amount <= 0)
                return BadRequest("Məbləğ düzgün deyil!");

            var payment = new Payment
            {
                UserId = Convert.ToString(request.UserId),
                Amount = request.Amount,
                Currency = request.Currency,
                TransactionId = Guid.NewGuid().ToString(),
                Status = "Success"
            };

            await _context.Payments.AddAsync(payment);
            await _context.SaveChangesAsync();

            return payment;
        }

        [HttpPut("{id}")]

        public async Task<ActionResult<Payment>> UpdatePayment(int id, [FromBody] PaymentRQST request)
        {
            var payment = await _context.Payments.FindAsync(id);
            if (payment == null)
                return NotFound("Movcud deyil!");

            payment.Amount= request.Amount;
            payment.Currency= request.Currency;
            payment.UserId= Convert.ToString(request.UserId);

            _context.Payments.Update(payment);
            await _context.SaveChangesAsync();
            return Ok("Ugurla Redakte olundu");
        }

        [HttpDelete("{id}")]

        public async Task<ActionResult> DeletePayment(int id)
        {
            var paymentid = await _context.Payments.FindAsync(id);
            if (paymentid == null)
            {
                return NotFound("Bele bir Idli payment movcud deyil!!");
            }

           _context.Payments.Remove(paymentid);
            await _context.SaveChangesAsync();

            return Ok("Silindi");
        }

    }
}
