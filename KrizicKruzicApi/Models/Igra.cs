namespace KrizicKruzicApi.Models
{
    public class Igra
    {
        public int Id { get; set; }

        public int PrviIgracId { get; set; }
        public Korisnik PrviIgrac { get; set; }

        public int? DrugiIgracId { get; set; }
        public Korisnik DrugiIgrac { get; set; }

        public string Ploca { get; set; } = "_________"; 
        public int Status { get; set; } 
        public int? PobjednikId { get; set; }
        public Korisnik Pobjednik { get; set; }
        public DateTime VrijemePocetka { get; set; } = DateTime.Now;

        public ICollection<Potez> Potezi { get; set; }
    }
}
