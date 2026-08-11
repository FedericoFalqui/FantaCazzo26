using FantaCazzo26.Models.ViewModels;
using FantaCazzo26.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FantaCazzo26.Controllers;

public class SquadsPageController : Controller
{
    private readonly ISquadsService _squadsService;

    public SquadsPageController(ISquadsService squadsService)
    {
        _squadsService = squadsService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var squads = await _squadsService.GetAll();

        var model = squads.Select(s => new SquadViewModel
        {
            Id = s.Id,
            Name = s.Name,
            President = s.President,
            NumGk = s.NumGk,
            NumDef = s.NumDef,
            NumMid = s.NumMid,
            NumStr = s.NumStr,
            Credits = s.Credits,
            Acquisitions = s.Acquisitions.ToList()
        }).ToList();

        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateSquadViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var squad = await _squadsService.AddTeam(
            model.Name,
            model.President,
            model.Credits
        );

        TempData["Success"] =
            $"Partecipante {squad.President} aggiunto con successo!";

        return RedirectToAction(nameof(Index));
    }
    
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id)
    {
        await _squadsService.DeleteTeam(id);

        TempData["Success"] =
            "Partecipante eliminato con successo!";

        return RedirectToAction(nameof(Index));
    }


}