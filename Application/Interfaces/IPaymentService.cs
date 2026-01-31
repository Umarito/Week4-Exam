public interface IPaymentService
{
    Task<Response<string>> AddPaymentAsync(PaymentInsertDto Payment);
    Task<Response<PaymentGetDto>> GetPaymentByIdAsync(int PaymentId);
    Task<Response<List<PaymentGetDto>>> GetAllPaymentsAsync();
    Task<Response<string>> DeleteAsync(int PaymentId);
    Task<Response<string>> UpdateAsync(int PaymentId,PaymentUpdateDto Payment);
}