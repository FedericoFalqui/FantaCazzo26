using FantaCazzo26.Models;
using Microsoft.AspNetCore.Mvc;
using FantaCazzo26.Services;
using FantaCazzo26.Services.Interfaces;

namespace FantaCazzo26.Controllers{
    [ApiController]
    [Route("players")]
    public class PlayersController : Controller
    {
        private readonly IPlayersService _playersService;

        public PlayersController(IPlayersService playersService)
        {
            _playersService = playersService;
        }


        [HttpPost("load-players")]
        public async Task<IActionResult> LoadPlayers(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    TempData["Error"] = "File non valido";
                    return RedirectToAction("Index", "Dashboard");
                }


                List<Player> players = await _playersService.LoadPlayers(file);


                /*if (players.Count > 0)
                {
                    return Ok(new
                    {
                        message = "Giocatori caricati con successo",
                        count = players.Count
                    });
                }


                return Ok(new
                {
                    message = "Non è stato letto niente"
                });*/
                TempData["Success"] = 
                    $"Caricati {players.Count} giocatori";


                return RedirectToAction("Index", "Dashboard");
            }
            catch (Exception e)
            {
                return BadRequest(new
                {
                    message = e.Message
                });
            }
        }


        [HttpGet("find-all")]
        public async Task<ActionResult<List<Player>>> GetAllPlayers()
        {
            List<Player> players = await _playersService.GetAllPlayers();

            return Ok(players);
        }


        [HttpGet("find-by-squad")]
        public async Task<IActionResult> FindPlayersBySquad(
            [FromQuery(Name = "squad")] string squad)
        {
            List<Player> players = await _playersService.FindBySquad(squad);

            if (players.Count > 0)
            {
                return Ok(players);
            }

            return Ok(new
            {
                message = $"Non ci sono giocatori che appartengono alla squadra: {squad}"
            });
        }


        [HttpDelete("delete-all")]
        public async Task<IActionResult> DeleteAllPlayers()
        {
            await _playersService.DeleteAllPlayers();

            return Ok(new
            {
                message = "Tutti i giocatori sono stati cancellati"
            });
        }
    }
}