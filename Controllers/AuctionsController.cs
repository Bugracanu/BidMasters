using BidMasters.Data;
using BidMasters.Hubs;
using BidMasters.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace BidMasters.Controllers;

public class AuctionsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _usermanager;
    private readonly IHubContext<AuctionHub> _hubcontext;
    private readonly IWebHostEnvironment _hostEnvironment;
    public AuctionsController(
    ApplicationDbContext context,
    UserManager<IdentityUser> userManager,
    IHubContext<AuctionHub> hubContext,
    IWebHostEnvironment hostEnvironment)
    {
        _context = context;
        _usermanager = userManager;
        _hubcontext = hubContext;
        _hostEnvironment = hostEnvironment;
    }

    public async Task<IActionResult> Index()
    {
        var auctions = await _context.Auctions.Include(a => a.Bids).ToListAsync();
        return View(auctions);
    }
    public async Task<IActionResult> Details(int id)
    {
        var auction = await _context.Auctions
            .Include(a => a.Bids)
            .ThenInclude(b => b.User)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (auction == null) return NotFound();
        return View(auction);
    }

    [Authorize]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Auction auction, IFormFile? imageFile)
    {
        if (ModelState.IsValid)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_hostEnvironment.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(fileStream);
                }
                auction.ImageUrl = "/uploads/" + uniqueFileName;
            }

            _context.Add(auction);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(auction);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> PlaceBid(int auctionId, decimal amount)
    {
        var user = await _usermanager.GetUserAsync(User);
        if (user == null) return Unauthorized();

        var auction = await _context.Auctions.FindAsync(auctionId);
        if (auction == null) return NotFound();

        //Basit kontrol Teklif başlangıç fiyatından büyük mü?
        if (amount <= auction.StartingPrice)
            return BadRequest("Teklif başlangıç fiyatından yüksek olmalı.");

        var bid = new Bid
        {
            AuctionId = auctionId,
            Amount = amount,
            TimeStamp = DateTime.Now,
            UserId = user.Id
        };

        _context.Bids.Add(bid);
        await _context.SaveChangesAsync();

        //SignalR diğer tüm kullanıcılara bu yeni teklifi gönder!
        await _hubcontext.Clients.All.SendAsync("ReceiveBidUpdate", auctionId, user.UserName, amount);

        return Ok();
    }
}