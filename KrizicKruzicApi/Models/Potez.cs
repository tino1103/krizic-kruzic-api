namespace KrizicKruzicApi.Models
{
    public class Potez
    {
        public int Id { get; set; }
        public int IgraId { get; set; }
        public Igra Igra { get; set; }

        public int IgracId { get; set; }
        public Korisnik Igrac { get; set; }

        public int Pozicija { get; set; } 
        public string Znak { get; set; } 
        public DateTime Vrijeme { get; set; } = DateTime.Now;
    }
}
