using Microsoft.AspNetCore.Mvc;
using SmartParking.API.Models;
using SmartParking.API.Services;
using System.Threading.Tasks;

namespace SmartParking.API.Controllers
{
    [ApiController]
    [Route("api/payment")]
    public class PaymentController : ControllerBase
    {
        private readonly PaymentService _service;

        public PaymentController(PaymentService service)
        {
            _service = service;
        }

        [HttpPost("initiate")]
        public async Task<IActionResult> Initiate([FromBody] PaymentRequest request)
        {
            var payment = await _service.CreatePaymentAsync(request.BookingId, request.Provider);
            return Ok(payment);
        }

        [HttpPost("confirm")]
        public async Task<IActionResult> Confirm([FromBody] PaymentConfirmation confirmation)
        {
            var success = await _service.UpdatePaymentStatusAsync(
                confirmation.PaymentId,
                confirmation.Status,
                confirmation.ProviderPaymentId);
            return success ? Ok(new { message = "Payment updated" }) : BadRequest();
        }
    }

    public class PaymentRequest
    {
        public int BookingId { get; set; }
        public string Provider { get; set; }
    }

    public class PaymentConfirmation
    {
        public int PaymentId { get; set; }
        public string Status { get; set; }
        public string ProviderPaymentId { get; set; }
    }
}
