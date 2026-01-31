public interface ISubscriptionService
{
    Task<Response<string>> AddSubscriptionAsync(SubscriptionInsertDto SubscriptionInsertDto);
    Task<Response<SubscriptionGetDto>> GetSubscriptionByIdAsync(int SubscriptionId);
    Task<Response<List<SubscriptionGetDto>>> GetAllSubscriptionsAsync();
    Task<Response<string>> CancelSubscriptionAsync(int SubscriptionId);
    Task<Response<string>> UpdateAsync(int SubscriptionId,SubscriptionUpdateDto SubscriptionUpdateDto);
    Task<List<SubscriptionGetWithUsersDto>> GetSubscriptionByUserId(int userId);
}