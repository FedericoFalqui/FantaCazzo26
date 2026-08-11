using FantaCazzo26.Data;
using FantaCazzo26.Models;
using FantaCazzo26.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FantaCazzo26.Controllers;

public class PlayersPageController : Controller
{
    private readonly FantaCazzo26Context _context;
    private readonly IAcquisitionService _acquisitionService;
    public PlayersPageController(
        FantaCazzo26Context context,
        IAcquisitionService acquisitionService)
    {
        _context = context;
        _acquisitionService = acquisitionService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.Players
            .Where(p => !p.Sold)
            .AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(p =>
                p.Name.Contains(search) ||
                p.Squad.Contains(search) ||
                p.Role.Contains(search));
        }

        var model = new PlayersViewModel
        {
            Players = await query.ToListAsync(),
            Squads = await _context.Squads
                .OrderBy(s => s.Name)
                .ToListAsync(),
            Search = search ?? ""
        };

        return View(model);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Buy(
        long playerId,
        long teamId,
        int acquisitionPrice)
    {
        try
        {
            await _acquisitionService.BuyPlayer(
                playerId,
                teamId,
                acquisitionPrice);

            TempData["Success"] =
                "Giocatore acquistato con successo!";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

}