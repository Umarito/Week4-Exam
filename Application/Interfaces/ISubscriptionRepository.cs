public interface ISubscriptionRepository
{
    Task<Response<string>> AddSubscriptionAsync(Subscription Subscription);
    Task<Response<Subscription>> GetSubscriptionByIdAsync(int SubscriptionId);
    Task<Response<List<Subscription>>> GetAllSubscriptionsAsync();
    Task<Response<string>> CancelSubscriptionAsync(int SubscriptionId);
    Task<Response<string>> UpdateAsync(int SubscriptionId,Subscription Subscription);
    Task<List<Subscription>> GetSubscriptionByUserIdAsync(int userId);
}