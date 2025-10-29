namespace KlienciAppWeb.Models
{
    public class Klient
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string PESEL { get; set; }
        public int BirthYear { get; set; }
        public int Gender { get; set; } // 0 - mężczyzna, 1 - kobieta
    }
}
