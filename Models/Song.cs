using Microsoft.AspNetCore.Mvc.Formatters;
using System.ComponentModel.DataAnnotations;

namespace MoodPlaylistGenerator.Models
{
    public class Song
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Artist { get; set; } = string.Empty;

        // Add a property to store the media type
        [Required]
        public MediaType MediaType { get; set; }

        // Make YouTubeUrl nullable and add the [Url] attribute
        [Url]
        public string? YouTubeUrl { get; set; }

        // Add a nullable property for the local file path
        public string? LocalFilePath { get; set; }

        // Add a property to store the original file name
        public string? FileName { get; set; }

        public int UserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public User User { get; set; } = null!;
        public List<SongMood> SongMoods { get; set; } = new();
        public List<PlaylistSong> PlaylistSongs { get; set; } = new();
    }
}