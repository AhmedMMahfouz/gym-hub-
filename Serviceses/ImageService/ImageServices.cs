using static System.Net.Mime.MediaTypeNames;

namespace Gym_Hub.Serviceses.ImageService
{
    public class ImageServices
    {
        private readonly IWebHostEnvironment _environment;

        public ImageServices(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> SavePhotoAsync(IFormFile file,string location)
        {
            var filename = $"{Guid.NewGuid().ToString()}{Path.GetExtension(file.FileName).ToLower()}";
            var folderPath = Path.Combine(_environment.WebRootPath, "Assets", "Image", location );
            Directory.CreateDirectory(folderPath);
            var filepath = Path.Combine(folderPath, filename);
            using (var stream = new FileStream(filepath, FileMode.Create))
                await file.CopyToAsync(stream);
            return filename;
        }
        public async Task<bool> DeletePhotoAsync(string imagename,string location)
        {
            if (String.IsNullOrWhiteSpace(imagename) || String.IsNullOrWhiteSpace(location))
                return false;
            var filePath = Path.Combine(
                                       _environment.WebRootPath,
                                       "Assets",
                                       "Image",
                                       location,
                                       imagename
                                   );

            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
            return true;
        }
    }
}
