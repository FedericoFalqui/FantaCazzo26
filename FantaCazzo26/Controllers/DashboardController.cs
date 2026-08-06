using FantaCazzo26.Data;
using FantaCazzo26.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FantaCazzo26.Controllers;

public class DashboardController : Controller
{
    private readonly FantaCazzo26Context _context;

    public DashboardController(FantaCazzo26Context context)
    {
        _context = context;
    }
    public async Task<IActionResult> Index()
    {

        var model = new DashboardViewModel();

        model.TotalPlayers = await _context.Players.CountAsync();
        model.TotalTeams = await _context.Squads.CountAsync();

        model.Squads = await _context.Squads
            .Include(s => s.Acquisitions)
            .ThenInclude(a => a.Player)
            .ToListAsync();

        model.LatestTransfers = await _context.Acquisitions
            .Include(a => a.Player)
            .Include(a => a.Squad)
            .OrderByDescending(a => a.Id)
            .Take(10)
            .ToListAsync();


        return View(model);
    }

}