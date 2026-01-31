using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class SubscriptionsController(ISubscriptionService SubscriptionService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(SubscriptionInsertDto Subscription)
    {
        return await SubscriptionService.AddSubscriptionAsync(Subscription);
    }
    [HttpPut("{SubscriptionId}")]
    public async Task<Response<string>> UpdateAsync(int SubscriptionId,SubscriptionUpdateDto Subscription)
    {
        return await SubscriptionService.UpdateAsync(SubscriptionId,Subscription);
    }
    [HttpPatch("{SubscriptionId}")]
    public async Task<Response<string>> CancelSubscriptionAsync(int SubscriptionId)
    {
        return await SubscriptionService.CancelSubscriptionAsync(SubscriptionId);
    }
    [HttpGet]
    public async Task<Response<List<SubscriptionGetDto>>> GetAllSubscriptionsAsync()
    {
        return await SubscriptionService.GetAllSubscriptionsAsync();
    }
    [HttpGet("{SubscriptionId}")]
    public async Task<Response<SubscriptionGetDto>> GetSubscriptionByIdAsync(int SubscriptionId)
    {
        return await SubscriptionService.GetSubscriptionByIdAsync(SubscriptionId);
    }
    // [HttpGet("{UserId}")]
    // public async Task<List<SubscriptionGetWithUsersDto>> GetSubscriptionByUserId(int UserId)
    // {
    //     return await SubscriptionService.GetSubscriptionByUserId(UserId);
    // }
}