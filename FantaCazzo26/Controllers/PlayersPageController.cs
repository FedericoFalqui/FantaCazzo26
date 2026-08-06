using FantaCazzo26.Data;
using FantaCazzo26.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FantaCazzo26.Controllers;


public class PlayersPageController : Controller
{

    private readonly FantaCazzo26Context _context;


    public PlayersPageController(FantaCazzo26Context context)
    {
        _context = context;
    }



    public async Task<IActionResult> Index(string? search)
    {

        var query = _context.Players.AsQueryable();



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
            Search = search ?? ""
        };


        return View(model);
    }

}