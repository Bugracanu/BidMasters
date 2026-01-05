using Microsoft.AspNetCore.SignalR;

namespace BidMasters.Hubs;

public class AuctionHub : Hub
{
    // Bir kullanıcı teklif verdiğinde bu metodu çağıracağı
    // auctionId:Hangi ürün, user:Kim teklif verdi, amount: Ne kadar
    public async Task SendBiUpdate(int auctionId, string user, decimal amount)
    {
        // "ReceiverBiUpdate" ismindeki dinleyiciye (client-side) veriyi gönderiyoruz
        await Clients.All.SendAsync("ReceiveBiUpdate", auctionId, user, amount);
    }
}