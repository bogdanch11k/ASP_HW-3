using Microsoft.EntityFrameworkCore;

using HW_3_ASP.Data;
using HW_3_ASP.Models;

namespace HW_3_ASP.Services;

public class UserService
{
    private readonly AppDbContext _context;
    public UserService(AppDbContext context) => _context = context;
    
    public async Task<List<User>> GetUsersStartingWithA() => await _context.Users.Where(u => u.FirstName.Contains('A')).ToListAsync();
    
    public async Task<List<User>> GetUsersWithSubscriptions() => await _context.Users.Where(u => u.Subscriptions.Any()).ToListAsync();
    
    public async Task<List<string>> GetTop5PremiumNames() =>
        await _context.Users
            .Where(u => u.Subscriptions.Any(s => s.Type == SubscriptionType.Premium))
            .Take(5)
            .Select(u => u.FirstName)
            .ToListAsync();
    public async Task<User?> GetUserWithMostSubscriptions() =>
        await _context.Users
            .OrderByDescending(u => u.Subscriptions.Count)
            .FirstOrDefaultAsync();
    public async Task<List<Subscription>> GetExpiredFreeSubscriptions() =>
        await _context.Subscriptions
            .Where(s => s.Type == SubscriptionType.Free && s.EndDate < DateTime.Now)
            .ToListAsync();
    public async Task<object> GetSubscriptionCounts() =>
        await _context.Subscriptions
            .GroupBy(s => s.Type)
            .Select(g => new {Type = g.Key, Count = g.Count()})
            .ToListAsync();
    public async Task<object> GetUserCountBySubscriptionType() => 
        await _context.Users
            .SelectMany(u => u.Subscriptions)
            .GroupBy(s => s.Type)
            .Select(g => new {Type = g.Key, UserCount = g.Select(s => s.UserId).Distinct().Count()})
            .ToListAsync();

    public async Task<List<Subscription>> GetExpensiveSubscriptions()
    {
        var average = await _context.Subscriptions.AverageAsync(s => s.Price);
        return await _context.Subscriptions.Where(s => s.Price >  average).ToListAsync();
    }
}