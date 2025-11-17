using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Payments.Application.Contracts;
using Payments.Application.Dtos;

namespace Payments.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentsService _paymentsService;

        public PaymentsController(IPaymentsService paymentsService)
        {
            _paymentsService = paymentsService;
        }

        // POST /api/payments
        [HttpPost]
        public async Task<ActionResult<PaymentResponse>> Create(
            [FromBody] PaymentCreateRequest request)
        {
            try
            {
                var result = await _paymentsService.CreateAsync(request);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        // GET /api/payments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PaymentResponse>>> GetAll()
        {
            var items = await _paymentsService.GetAllAsync();
            return Ok(items);
        }

        // GET /api/payments/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<PaymentResponse>> GetById(int id)
        {
            var payment = await _paymentsService.GetByIdAsync(id);
            if (payment == null) return NotFound();
            return Ok(payment);
        }

        // PUT /api/payments/{id}
        [HttpPut("{id:int}")]
        public async Task<ActionResult<PaymentResponse>> Update(
            int id,
            [FromBody] PaymentUpdateRequest request)
        {
            try
            {
                var updated = await _paymentsService.UpdateAsync(id, request);
                if (updated == null) return NotFound();
                return Ok(updated);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        // DELETE /api/payments/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _paymentsService.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
