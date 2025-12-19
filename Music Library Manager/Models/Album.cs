using System.Reflection.Metadata;

namespace Music_Library_Manager.Models
{
    public class Album
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public DateOnly ReleaseDate { get; set; }
        public string Genre { get; set; }
        public string? CoverImagePath { get; set; }
        public int ArtistId { get; set; }
        public Artist Artist { get; set; } = null!;

        public ICollection<Song> Songs { get; set; } = new List<Song>();

    }
}
