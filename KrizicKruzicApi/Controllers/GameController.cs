using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KrizicKruzicApi.Data;
using KrizicKruzicApi.Models;

namespace KrizicKruzicApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] 
    public class GameController : ControllerBase
    {
        private readonly AplikacijaKontekst _context;

        public GameController(AplikacijaKontekst context)
        {
            _context = context;
        }

        [HttpPost("start")]
        public IActionResult StartGame([FromQuery] int prviIgracId)
        {
            var igra = new Igra
            {
                PrviIgracId = prviIgracId,
                Ploca = "_________", 
                Status = 0,
                VrijemePocetka = DateTime.UtcNow
            };

            _context.Igre.Add(igra);
            _context.SaveChanges();

            return Ok(igra);
        }

        [HttpPost("join/{gameId}")]
        public IActionResult JoinGame(int gameId, [FromQuery] int drugiIgracId)
        {
            var igra = _context.Igre.FirstOrDefault(i => i.Id == gameId);
            if (igra == null) return NotFound("Igra ne postoji.");
            if (igra.DrugiIgracId != null) return BadRequest("Igra je već popunjena.");

            igra.DrugiIgracId = drugiIgracId;
            _context.SaveChanges();

            return Ok(igra);
        }

        [HttpGet("{gameId}")]
        public IActionResult GetGame(int gameId)
        {
            var igra = _context.Igre
                .Include(i => i.PrviIgrac)
                .Include(i => i.DrugiIgrac)
                .Include(i => i.Potezi)
                .FirstOrDefault(i => i.Id == gameId);

            if (igra == null) return NotFound("Igra ne postoji.");
            return Ok(igra);
        }

        [HttpPost("move")]
        public IActionResult MakeMove([FromQuery] int gameId, [FromQuery] int igracId, [FromQuery] int pozicija)
        {
            var igra = _context.Igre.Include(i => i.Potezi).FirstOrDefault(i => i.Id == gameId);
            if (igra == null) return NotFound("Igra ne postoji.");
            if (igra.Status != 0) return BadRequest("Igra je završena.");
            if (pozicija < 0 || pozicija > 8) return BadRequest("Nevažeća pozicija.");

            if (igra.Ploca[pozicija] != '_') return BadRequest("Polje je već zauzeto.");

            string znak = (igra.Potezi.Count % 2 == 0) ? "X" : "O";

            var potez = new Potez
            {
                IgraId = gameId,
                IgracId = igracId,
                Pozicija = pozicija,
                Znak = znak,
                Vrijeme = DateTime.UtcNow
            };

            _context.Potezi.Add(potez);

            char[] ploca = igra.Ploca.ToCharArray();
            ploca[pozicija] = znak[0];
            igra.Ploca = new string(ploca);

            if (CheckWinner(igra.Ploca, znak[0]))
            {
                igra.Status = 1; 
                igra.PobjednikId = igracId;
            }
            else if (!igra.Ploca.Contains('_'))
            {
                igra.Status = 2; 
            }

            _context.SaveChanges();

            return Ok(new { igra.Id, igra.Ploca, igra.Status, igra.PobjednikId });
        }

        [HttpGet]
        public async Task<IActionResult> GetGames(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] int? igracId = null,
            [FromQuery] int? status = null,
            [FromQuery] DateTime? odDatuma = null,
            [FromQuery] DateTime? doDatuma = null)
        {
            var query = _context.Igre.AsQueryable();

            if (igracId.HasValue)
            {
                query = query.Where(i => i.PrviIgracId == igracId.Value || i.DrugiIgracId == igracId.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(i => i.Status == status.Value);
            }

            if (odDatuma.HasValue)
            {
                query = query.Where(i => i.VrijemePocetka >= odDatuma.Value);
            }

            if (doDatuma.HasValue)
            {
                query = query.Where(i => i.VrijemePocetka <= doDatuma.Value);
            }

            var totalCount = await query.CountAsync();

            var igre = await query
                .OrderByDescending(i => i.VrijemePocetka)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                Ukupno = totalCount,
                Stranica = page,
                VelicinaStranice = pageSize,
                Podaci = igre
            });
        }

        private bool CheckWinner(string ploca, char znak)
        {
            int[,] winPatterns = new int[,]
            {
                {0,1,2},{3,4,5},{6,7,8}, 
                {0,3,6},{1,4,7},{2,5,8}, 
                {0,4,8},{2,4,6}          
            };

            for (int i = 0; i < winPatterns.GetLength(0); i++)
            {
                if (ploca[winPatterns[i,0]] == znak &&
                    ploca[winPatterns[i,1]] == znak &&
                    ploca[winPatterns[i,2]] == znak)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
