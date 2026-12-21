using GymSystemDemo.Services.Interfaces;
using System.Diagnostics.Eventing.Reader;

namespace GymSystemDemo.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxFileSize = 5 * 1024 * 1024;
        private static readonly string[] AllowedExtentions = { ".png", ".jpg", ".jpeg" };
        private readonly IWebHostEnvironment env;
        public AttachmentService(IWebHostEnvironment env)
        {
            this.env = env;
        }

        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            // 1) Check Stream 
            if (fileStream is null || !fileStream.CanRead) return null;
            if (fileStream.Length == 0) return null;

            // 2) Check File Size
            if (fileStream.Length > MaxFileSize) return null;

            // 3) Check File Extension [jpg , jpeg , png]
            var Extension = Path.GetExtension(fileName);
            if (string.IsNullOrEmpty(Extension) || !AllowedExtentions.Contains(Extension)) return null;

            // 4) Locate The Folder 
            // C:\Users\RTX\Desktop\Route\ProjectMVC\GymSystem08\GymDemo01\GymSystemDemo.csproj
            var uploadFolderPath = GetFolderPath(folderName);
            // Create The Folder Automatic
            Directory.CreateDirectory(uploadFolderPath); // This If I don't Have Folder To Upload in  

            // 5) Make The Name Of The File Unique
            var storedFileName = $"{Guid.NewGuid()}{Extension}"; // Stored In The DB
                                                                 // Guid : 32 char and Num      
                                                                 // Ahmed.png
                                                                 //21726gjdhjaskjsakdlsads.png
                                                                 // Ahmed.png
                                                                 //73298eiuwdh8qyd87qudiqw.png

            // 6) Build Full Path
            // C:\Users\RTX\Desktop\Route\ProjectMVC\GymSystem08\GymDemo01\MembersPhoto///73298eiuwdh8qyd87qudiqw.png
            var fileFullPath = Path.Combine(uploadFolderPath , storedFileName);
            
            // 7) Copy To File Stream
            try
            {
                // Stream -> Hwa 3obara 3n Connection .
                using var fs = new FileStream(fileFullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await fileStream.CopyToAsync(fs , ct);

                return storedFileName;  // In Guid
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }

        }
        private string GetFolderPath(string folderName)
        {
            return Path.Combine(env.ContentRootPath, folderName);
        }
        public bool Delete(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return false;

            try
            {
                var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));

                if (!File.Exists(fullPath)) return false;

                File.Delete(fullPath);  // Delete The Photo From The Application Not From Database.
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false; 
            }
        }

        public (Stream stream, string ContentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return null;

            var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));

            if (!File.Exists(fullPath)) return null;

            var contentType = Path.GetExtension(fullPath).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet"
            };

            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);

            return (stream, contentType);
        }
    }
}
