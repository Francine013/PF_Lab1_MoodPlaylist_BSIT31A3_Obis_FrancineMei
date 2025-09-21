using MoodPlaylistGenerator.ViewModels;

namespace MoodPlaylistGenerator.Services
{
    public interface IMediaService
    {
        Task<MediaUploadResult> UploadLocalFileAsync(IFormFile file, int userId);
        string GetLocalFileUrl(string filePath);
        bool FileExists(string filePath);
        Task<bool> DeleteLocalFileAsync(string filePath);
        string FormatFileSize(long bytes);
        bool IsValidMediaFile(IFormFile file);
        string GetFileExtension(string fileName);
    }

    public class MediaService : IMediaService
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<MediaService> _logger;
        private readonly string _uploadsPath;

        public MediaService(IWebHostEnvironment environment, ILogger<MediaService> logger)
        {
            _environment = environment;
            _logger = logger;
            _uploadsPath = Path.Combine(_environment.WebRootPath, "uploads", "media");

            // Ensure uploads directory exists
            if (!Directory.Exists(_uploadsPath))
            {
                Directory.CreateDirectory(_uploadsPath);
            }
        }

        public async Task<MediaUploadResult> UploadLocalFileAsync(IFormFile file, int userId)
        {
            try
            {
                // Validate file
                if (!IsValidMediaFile(file))
                {
                    return new MediaUploadResult
                    {
                        Success = false,
                        ErrorMessage = "Invalid file type. Only audio and video files are allowed."
                    };
                }

                if (file.Length > CreateSongViewModel.MaxFileSize)
                {
                    return new MediaUploadResult
                    {
                        Success = false,
                        ErrorMessage = $"File size exceeds the maximum limit of {FormatFileSize(CreateSongViewModel.MaxFileSize)}."
                    };
                }

                // Generate unique filename
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                var uniqueFileName = $"{userId}_{DateTime.UtcNow:yyyyMMddHHmmss}_{Guid.NewGuid():N}{fileExtension}";
                var filePath = Path.Combine(_uploadsPath, uniqueFileName);

                // Save file
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                _logger.LogInformation("File uploaded successfully: {FileName} for user {UserId}", uniqueFileName, userId);

                return new MediaUploadResult
                {
                    Success = true,
                    FilePath = Path.Combine("uploads", "media", uniqueFileName).Replace('\\', '/'),
                    FileName = file.FileName,
                    FileSize = file.Length,
                    ContentType = file.ContentType
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading file for user {UserId}", userId);
                return new MediaUploadResult
                {
                    Success = false,
                    ErrorMessage = "An error occurred while uploading the file."
                };
            }
        }

        public string GetLocalFileUrl(string filePath)
        {
            return $"/{filePath.Replace('\\', '/')}";
        }

        public bool FileExists(string filePath)
        {
            try
            {
                var fullPath = Path.Combine(_environment.WebRootPath, filePath.Replace('/', Path.DirectorySeparatorChar));
                return File.Exists(fullPath);
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteLocalFileAsync(string filePath)
        {
            try
            {
                var fullPath = Path.Combine(_environment.WebRootPath, filePath.Replace('/', Path.DirectorySeparatorChar));
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    _logger.LogInformation("Deleted file: {FilePath}", filePath);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting file: {FilePath}", filePath);
                return false;
            }
        }

        public string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }

        public bool IsValidMediaFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return false;

            // Check file extension
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!CreateSongViewModel.AllowedExtensions.Contains(extension))
                return false;

            // Check content type
            if (!CreateSongViewModel.AllowedContentTypes.Contains(file.ContentType.ToLowerInvariant()))
                return false;

            return true;
        }

        public string GetFileExtension(string fileName)
        {
            return Path.GetExtension(fileName).ToLowerInvariant();
        }
    }
}