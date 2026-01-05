using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace BidMasters.Models;

public class Auction
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Başlık Zorunludur.")]
    public string Title { get; set; } = string.Empty;
    [Required(ErrorMessage = "Açıklama Zorunludur.")]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "Fiyat 0'dan büyük olmalıdır.")]
    public decimal StartingPrice { get; set; }
    [Required(ErrorMessage = "Bitiş zamanı zorunludur.")]
    public DateTime EndTime { get; set; }
    public bool IsClosed { get; set; }

    public List<Bid> Bids { get; set; } = new();

    public string? ImageUrl { get; set; }
}