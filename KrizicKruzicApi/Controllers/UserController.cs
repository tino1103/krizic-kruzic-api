using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KrizicKruzicApi.Data;
using KrizicKruzicApi.Models;

namespace KrizicKruzicApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly AplikacijaKontekst _context;

        public UserController(AplikacijaKontekst context)
        {
            _context = context;
        }

        [HttpGet("{id}")]
        public IActionResult GetUser(int id)
        {
            var korisnik = _context.Korisnici.FirstOrDefault(k => k.Id == id);

            if (korisnik == null)
                return NotFound("Korisnik nije pronađen.");

            var ukupno = _context.Igre.Count(i => i.PrviIgracId == id || i.DrugiIgracId == id);
            var pobjede = _context.Igre.Count(i => i.PobjednikId == id);
            var porazi = _context.Igre.Count(i =>
                (i.PrviIgracId == id || i.DrugiIgracId == id) &&
                i.PobjednikId != null && i.PobjednikId != id);

            double winRate = ukupno > 0 ? (double)pobjede / ukupno * 100 : 0;

            return Ok(new
            {
                korisnik.Id,
                korisnik.KorisnickoIme,
                UkupnoIgara = ukupno,
                UkupnoPobjeda = pobjede,
                UkupnoPoraza = porazi,
                WinRate = $"{winRate:F2}%"
            });
        }

        [HttpGet]
        public IActionResult GetAllUsers()
        {
            var korisnici = _context.Korisnici
                .Select(k => new { k.Id, k.KorisnickoIme })
                .ToList();

            return Ok(korisnici);
        }
    }
}
