using System.Text.Json.Serialization;

namespace KrizicKruzicApi.Models
{
    public class Korisnik
    {
        public int Id { get; set; }
        public string KorisnickoIme { get; set; } = string.Empty;
        public string LozinkaHash { get; set; } = string.Empty;

        [JsonIgnore] 
        public ICollection<Igra> IgreKaoPrvi { get; set; } = new List<Igra>();

        [JsonIgnore] 
        public ICollection<Igra> IgreKaoDrugi { get; set; } = new List<Igra>();
    }
}
