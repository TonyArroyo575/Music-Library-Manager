namespace Music_Library_Manager.Models
{
    public class Song
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public TimeOnly Duration { get; set; }
        public int TrackNumber { get; set; }
        public bool Explicit { get; set; }
        public int AlbumId { get; set; }
        public Album Album { get; set; }
    }
}
