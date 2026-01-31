public interface IPaymentRepository
{
    Task<Response<string>> AddPaymentAsync(Payment Payment);
    Task<Response<Payment>> GetPaymentByIdAsync(int PaymentId);
    Task<Response<List<Payment>>> GetAllPaymentsAsync();
    Task<Response<string>> DeleteAsync(int PaymentId);
    Task<Response<string>> UpdateAsync(int PaymentId,Payment Payment);
}