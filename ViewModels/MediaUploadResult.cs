namespace MoodPlaylist.SQLite.Repositoryyy.Models
{
    public class MediaUploadResult
    {
        public bool Success { get; set; }
        public string FilePath { get; set; }
        public string ErrorMessage { get; set; }
        public string FileName { get; set; }
    }
}