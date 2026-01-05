using Microsoft.AspNetCore.Identity;

namespace BidMasters.Models;

public class Bid
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public DateTime TimeStamp { get; set; }

    //İlişkiler
    public string UserId { get; set; } = string.Empty;
    public IdentityUser? User { get; set; }

    public int AuctionId { get; set; }
    public Auction? Auction { get; set; }
}