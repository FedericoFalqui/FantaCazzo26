using FantaCazzo26.Data;
using FantaCazzo26.Models;
using FantaCazzo26.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FantaCazzo26.Services
{
    public class PlayersService : IPlayersService
    {
        private readonly FantaCazzo26Context _context;

        public PlayersService(FantaCazzo26Context context)
        {
            _context = context;
        }


        public async Task<List<Player>> LoadPlayers(IFormFile file)
        {
            List<Player> lista = new();


            using StreamReader reader = new StreamReader(file.OpenReadStream());


            // Salto intestazione CSV
            await reader.ReadLineAsync();


            while (!reader.EndOfStream)
            {
                string? linea = await reader.ReadLineAsync();


                if (string.IsNullOrWhiteSpace(linea))
                    continue;


                string[] riga = linea.Split(';');


                if (riga.Length < 4)
                    continue;


                Player player = new Player
                {
                    Role = riga[0],
                    Name = riga[1],
                    Squad = riga[2],
                    SuggestedPrice = int.Parse(riga[3]),
                    IdApp = int.Parse(riga[4]),
                    Sold = false
                };


                await _context.Players.AddAsync(player);

                lista.Add(player);
            }


            await _context.SaveChangesAsync();


            return lista;
        }



        public async Task<List<Player>> FindBySquad(string squad)
        {
            return await _context.Players
                .Where(p => p.Squad == squad)
                .ToListAsync();
        }



        public async Task<Player?> FindById(long playerId)
        {
            return await _context.Players
                .FirstOrDefaultAsync(p => p.Id == playerId);
        }



        public async Task<List<Player>> GetAllPlayers()
        {
            return await _context.Players
                .ToListAsync();
        }



        public async Task DeleteAllPlayers()
        {
            var players = await _context.Players.ToListAsync();

            _context.Players.RemoveRange(players);

            await _context.SaveChangesAsync();
        }
    }
}