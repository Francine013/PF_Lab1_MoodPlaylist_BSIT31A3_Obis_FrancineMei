namespace MoodPlaylist.SQLite.Repositoryyy.Models
{
    public class EditSongViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Artist { get; set; }
        public string Album { get; set; }
        public int Duration { get; set; }
        public string Genre { get; set; }
        // Add other properties as needed
    }
}