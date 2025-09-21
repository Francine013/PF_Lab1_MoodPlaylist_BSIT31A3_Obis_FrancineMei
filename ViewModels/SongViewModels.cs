//using Microsoft.AspNetCore.Mvc.Formatters;
using MoodPlaylistGenerator.Models;
using System.ComponentModel.DataAnnotations;

namespace MoodPlaylistGenerator.ViewModels
{
    public class CreateSongViewModel
    {
        [Required(ErrorMessage = "Song title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        [Display(Name = "Song Title")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Artist name is required")]
        [StringLength(100, ErrorMessage = "Artist name cannot exceed 100 characters")]
        [Display(Name = "Artist")]
        public string Artist { get; set; } = string.Empty;

        // Media type selection
        [Display(Name = "Media Type")]
        public MediaType MediaType { get; set; } = MediaType.YouTube;

        // YouTube URL (required if MediaType is YouTube)
        [Display(Name = "YouTube URL")]
        public string? YouTubeUrl { get; set; }

        // Local file upload (required if MediaType is Local)
        [Display(Name = "Audio/Video File")]
        public IFormFile? LocalFile { get; set; }

        [Required(ErrorMessage = "Please select at least one mood")]
        [MinLength(1, ErrorMessage = "Please select at least one mood")]
        [Display(Name = "Moods")]
        public List<int> SelectedMoodIds { get; set; } = new();

        public List<Mood> AvailableMoods { get; set; } = new();

        // File upload constraints
        public const long MaxFileSize = 100 * 1024 * 1024; // 100MB
        public static readonly string[] AllowedExtensions = { ".mp3", ".mp4", ".wav", ".m4a", ".ogg", ".webm" };
        public static readonly string[] AllowedContentTypes = {
            "audio/mpeg", "audio/mp3", "audio/wav", "audio/x-wav", "audio/m4a",
            "video/mp4", "video/webm", "audio/ogg", "video/ogg"
        };
    }

    public class EditSongViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Song title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        [Display(Name = "Song Title")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Artist name is required")]
        [StringLength(100, ErrorMessage = "Artist name cannot exceed 100 characters")]
        [Display(Name = "Artist")]
        public string Artist { get; set; } = string.Empty;

        // Media type (read-only for editing to maintain data integrity)
        public MediaType MediaType { get; set; }

        // YouTube URL (editable only for YouTube songs)
        [Display(Name = "YouTube URL")]
        public string? YouTubeUrl { get; set; }

        // Local file replacement (optional)
        [Display(Name = "Replace Audio/Video File")]
        public IFormFile? NewLocalFile { get; set; }

        // Current file info (for display)
        public string? CurrentFileName { get; set; }
        public long? CurrentFileSize { get; set; }

        [Required(ErrorMessage = "Please select at least one mood")]
        [MinLength(1, ErrorMessage = "Please select at least one mood")]
        [Display(Name = "Moods")]
        public List<int> SelectedMoodIds { get; set; } = new();

        public List<Mood> AvailableMoods { get; set; } = new();
    }

    public class SongListViewModel
    {
        public List<Song> Songs { get; set; } = new();
        public List<Mood> Moods { get; set; } = new();
        public int? SelectedMoodId { get; set; }
        public string SearchTerm { get; set; } = string.Empty;

        // Filter by media type
        public MediaType? FilterMediaType { get; set; }

        // Statistics
        public int YouTubeSongsCount { get; set; }
        public int LocalSongsCount { get; set; }
    }

    public class SongDetailViewModel
    {
        public Song Song { get; set; } = null!;
        public string? YouTubeVideoId { get; set; }
        public List<Mood> AssignedMoods { get; set; } = new();

        // Local file playback info
        public string? LocalFileUrl { get; set; }
        public bool CanPlayLocal { get; set; }
        public string? FileExtension { get; set; }
        public string FormattedFileSize { get; set; } = "";

        // Rick Roll fallback
        public const string RickRollVideoId = "dQw4w9WgXcQ";
        public const string RickRollUrl = "https://www.youtube.com/watch?v=dQw4w9WgXcQ";
    }

    public class MediaUploadResult
    {
        public bool Success { get; set; }
        public string? FilePath { get; set; }
        public string? FileName { get; set; }
        public long FileSize { get; set; }
        public string? ContentType { get; set; }
        public string? ErrorMessage { get; set; }
    }
}