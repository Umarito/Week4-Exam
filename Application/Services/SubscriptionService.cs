using System.Net;
using Microsoft.Extensions.Logging;
using AutoMapper;

public class SubscriptionService(IMapper mapper,ISubscriptionRepository SubscriptionRepository) : ISubscriptionService
{
    private readonly ISubscriptionRepository _SubscriptionRepository = SubscriptionRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<Response<string>> AddSubscriptionAsync(SubscriptionInsertDto SubscriptionInsertDto)
    {
        var Subscription = _mapper.Map<Subscription>(SubscriptionInsertDto);
        return await _SubscriptionRepository.AddSubscriptionAsync(Subscription);
    }

    public async Task<Response<string>> CancelSubscriptionAsync(int SubscriptionId)
    {
        return await _SubscriptionRepository.CancelSubscriptionAsync(SubscriptionId);
    }

    public async Task<Response<List<SubscriptionGetDto>>> GetAllSubscriptionsAsync()
    {
        var Subscriptions = await _SubscriptionRepository.GetAllSubscriptionsAsync();
        return _mapper.Map<Response<List<SubscriptionGetDto>>>(Subscriptions);
    }

    public async Task<Response<SubscriptionGetDto>> GetSubscriptionByIdAsync(int SubscriptionId)
    {
        var Subscription = await _SubscriptionRepository.GetSubscriptionByIdAsync(SubscriptionId);
        return _mapper.Map<Response<SubscriptionGetDto>>(Subscription);
    }

    public async Task<Response<string>> UpdateAsync(int SubscriptionId,SubscriptionUpdateDto SubscriptionUpdateDto)
    {
        var Subscription = _mapper.Map<Subscription>(SubscriptionUpdateDto); 
        return await _SubscriptionRepository.UpdateAsync(SubscriptionId,Subscription);
    }
    public async Task<List<SubscriptionGetWithUsersDto>> GetSubscriptionByUserId(int userId)
    {
        var Subscription = await _SubscriptionRepository.GetSubscriptionByUserIdAsync(userId);
        return _mapper.Map<List<SubscriptionGetWithUsersDto>>(Subscription);
    }
}