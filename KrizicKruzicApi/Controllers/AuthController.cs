using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using KrizicKruzicApi.Data;
using KrizicKruzicApi.Models;

namespace KrizicKruzicApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AplikacijaKontekst _context;
        private readonly IConfiguration _config;

        public AuthController(AplikacijaKontekst context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] Korisnik korisnik)
        {
            if (_context.Korisnici.Any(x => x.KorisnickoIme == korisnik.KorisnickoIme))
                return BadRequest("Korisničko ime već postoji.");

            korisnik.LozinkaHash = BCrypt.Net.BCrypt.HashPassword(korisnik.LozinkaHash);
            _context.Korisnici.Add(korisnik);
            _context.SaveChanges();

            return Ok("Registracija uspješna!");
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] Korisnik korisnik)
        {
            var dbKorisnik = _context.Korisnici.FirstOrDefault(x => x.KorisnickoIme == korisnik.KorisnickoIme);
            if (dbKorisnik == null || !BCrypt.Net.BCrypt.Verify(korisnik.LozinkaHash, dbKorisnik.LozinkaHash))
                return Unauthorized("Pogrešno korisničko ime ili lozinka.");

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_config["Jwt:Key"]);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] {
                    new Claim(ClaimTypes.Name, dbKorisnik.KorisnickoIme),
                    new Claim(ClaimTypes.NameIdentifier, dbKorisnik.Id.ToString())
                }),
                Expires = DateTime.UtcNow.AddHours(24),
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return Ok(new { Token = tokenHandler.WriteToken(token) });
        }
    }
}
