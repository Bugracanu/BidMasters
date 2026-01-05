using BidMasters.Data;
using Microsoft.EntityFrameworkCore;

namespace BidMasters.Services;

public class AuctionWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    public AuctionWorker(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using (var scope = _serviceProvider.CreateAsyncScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                //Süresi dolmuş ama hala açık görünen müzayedeleri bul
                var expiredAuctions = await context.Auctions
                    .Where(a => !a.IsClosed && a.EndTime <= DateTime.Now)
                    .ToListAsync();

                if (expiredAuctions.Any())
                {
                    foreach (var auction in expiredAuctions)
                    {
                        auction.IsClosed = true;
                    }
                    await context.SaveChangesAsync();
                }
            }

            //Her 1 dakikada bir kontrol et
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}