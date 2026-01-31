using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController(IPaymentService PaymentService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(PaymentInsertDto Payment)
    {
        return await PaymentService.AddPaymentAsync(Payment);
    }
    [HttpPut("{PaymentId}")]
    public async Task<Response<string>> UpdateAsync(int PaymentId,PaymentUpdateDto Payment)
    {
        return await PaymentService.UpdateAsync(PaymentId,Payment);
    }
    [HttpDelete("{PaymentId}")]
    public async Task<Response<string>> DeleteAsync(int PaymentId)
    {
        return await PaymentService.DeleteAsync(PaymentId);
    }
    [HttpGet]
    public async Task<Response<List<PaymentGetDto>>> GetAllPaymentsAsync()
    {
        return await PaymentService.GetAllPaymentsAsync();
    }
    [HttpGet("{PaymentId}")]
    public async Task<Response<PaymentGetDto>> GetPaymentByIdAsync(int PaymentId)
    {
        return await PaymentService.GetPaymentByIdAsync(PaymentId);
    }
}