using System.Net;
using Microsoft.Extensions.Logging;
using Dapper;
using Microsoft.EntityFrameworkCore;
using AutoMapper;

public class SubscriptionRepository(ApplicationDBContext applicationDBContext,ILogger<SubscriptionRepository> logger) : ISubscriptionRepository
{
    private readonly ApplicationDBContext _context = applicationDBContext;
    private readonly ILogger<SubscriptionRepository> _logger = logger;

    public async Task<Response<string>> AddSubscriptionAsync(Subscription Subscription)
    {
        try
        {
            _context.Subscriptions.Add(Subscription);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Subscription was added successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> CancelSubscriptionAsync(int SubscriptionId)
    {
        try
        {
            var delete = await _context.Subscriptions.FindAsync(SubscriptionId);
            delete.Status = SubStatus.Canceled;
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Subscription was soft deleted successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<List<Subscription>>> GetAllSubscriptionsAsync()
    {
        var result = await _context.Subscriptions.ToListAsync();
        return new Response<List<Subscription>>(HttpStatusCode.OK,"ok",result);
    }

    public async Task<Response<Subscription>> GetSubscriptionByIdAsync(int SubscriptionId)
    {
        try
        {
            var res = await _context.Subscriptions.FindAsync(SubscriptionId);
            return new Response<Subscription>(HttpStatusCode.OK,"The data that you were searching for:",res);
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<Subscription>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(int SubscriptionId,Subscription Subscription)
    {
        try
        {
            await _context.Subscriptions.FindAsync(SubscriptionId);
            _context.Update(Subscription);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Subscription was updated successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
    public async Task<List<Subscription>> GetSubscriptionByUserIdAsync(int userId)
    {
        return await _context.Subscriptions.Include(a => a.User).Include(a => a.Plan).Where(a => a.UserId == userId).ToListAsync();
    }
}