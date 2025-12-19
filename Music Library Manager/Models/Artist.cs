namespace Music_Library_Manager.Models
{
    public class Artist
    {
        public int Id { get; set; }
        public string ArtistName { get; set; } = string.Empty;
        public string? ArtistGenre { get; set; }
        public string? Country { get; set; }
        public string? YearFounded { get; set; }
        public ICollection<Album> Albums { get; set; } = new List<Album>();
    }
}
