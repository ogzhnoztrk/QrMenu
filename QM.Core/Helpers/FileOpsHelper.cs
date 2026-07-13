using Microsoft.AspNetCore.Http;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;
using static System.Net.Mime.MediaTypeNames;
using Image = SixLabors.ImageSharp.Image;

namespace QM.Core.Helpers
{
    public class FileOpsHelper
    {


        public async Task<string> UploadFileAsync(IFormFile file, string folderName, string fileName)
        {
            if (file == null || file.Length == 0)
                throw new Exception("Dosya seçilmedi.");

            if (string.IsNullOrWhiteSpace(folderName))
                throw new Exception("Klasör adı boş olamaz.") { };


            if (string.IsNullOrWhiteSpace(fileName))
                throw new Exception("Dosya adı boş olamaz.") { };

            try
            {
                file = await SmartCompressAsync(file);


                // Hedef klasör yolu
                var folderPath = Path.Combine("wwwroot", folderName);
                //var folderPath = Path.Combine("C:\\Users\\PC\\Desktop\\fotograflar", folderName);

                // Klasör yoksa oluştur
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // Dosya uzantısını al
                var extension = Path.GetExtension(file.FileName);

                // Tam dosya yolu
                var filePath = Path.Combine(folderPath, fileName + extension);

                // Eğer dosya varsa sil
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                // Dosyayı kaydet
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                // 👇 Proje içi konum
                var projectRelativePath = Path.Combine("/", folderName, fileName + extension)
                                              .Replace("\\", "/");
                return projectRelativePath;
            }
            catch (Exception ex)
            {
                throw new Exception($"Hata oluştu: {ex.Message}");
            }
        }
       
        
       
        
        public void DeleteFile(IFormFile file, string folderName, string fileName)
        {
            if (file == null || file.Length == 0)
                throw new Exception("Dosya seçilmedi.");

            if (string.IsNullOrWhiteSpace(folderName))
                throw new Exception("Klasör adı boş olamaz.") { };


            if (string.IsNullOrWhiteSpace(fileName))
                throw new Exception("Dosya adı boş olamaz.") { };

            try
            {
                // wwwroot path
                //var rootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

                // Hedef klasör yolu
                var folderPath = Path.Combine("wwwroot", folderName);

                // Klasör yoksa oluştur
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // Dosya uzantısını al
                var extension = Path.GetExtension(file.FileName);

                // Tam dosya yolu
                var filePath = Path.Combine(folderPath, fileName + extension);

                // Eğer dosya varsa sil
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }


            }
            catch (Exception ex)
            {
                throw new Exception($"Hata oluştu: {ex.Message}");
            }
        }
        public void DeleteFileFromPath(string? filePath)// /companyId/product/productId
        {

            try
            {
                // wwwroot path
                //var rootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

                filePath = filePath.TrimStart('/', '\\');

                // Hedef klasör yolu
                filePath = Path.Combine("wwwroot", filePath);

                // dosya yoksa oluştur
                if (File.Exists(filePath))
                {


                    System.IO.File.Delete(filePath);

                }




            }
            catch (Exception ex)
            {
                throw new Exception($"Hata oluştu: {ex.Message}");
            }
        }

        public async Task<IFormFile> SmartCompressAsync(IFormFile file, bool useWebp = false)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Dosya boş.");

            if (!file.ContentType.StartsWith("image/"))
                throw new ArgumentException("Sadece görsel yüklenebilir.");

            // 50MB üstü reddet
            if (file.Length > 50 * 1024 * 1024)
                throw new ArgumentException("Dosya çok büyük.");

            // 2MB altına dokunma
            if (file.Length <= 2 * 1024 * 1024)
                return file;

            int quality;

            if (file.Length <= 10 * 1024 * 1024)
                quality = 80;
            else
                quality = 60;

            using var image = await Image.LoadAsync(file.OpenReadStream());

            // max 1600px resize
            image.Mutate(x => x.Resize(new ResizeOptions
            {
                Mode = ResizeMode.Max,
                Size = new Size(1600, 1600)
            }));

            var ms = new MemoryStream();

            string newFileName;
            string contentType;

            if (useWebp)
            {
                await image.SaveAsync(ms, new WebpEncoder
                {
                    Quality = quality
                });

                newFileName = Path.GetFileNameWithoutExtension(file.FileName) + ".webp";
                contentType = "image/webp";
            }
            else
            {
                await image.SaveAsync(ms, new JpegEncoder
                {
                    Quality = quality
                });

                newFileName = Path.GetFileNameWithoutExtension(file.FileName) + ".jpg";
                contentType = "image/jpeg";
            }

            ms.Position = 0;

            var compressedFile = new FormFile(ms, 0, ms.Length, file.Name, newFileName)
            {
                Headers = new HeaderDictionary(),
                ContentType = contentType
            };

            return compressedFile;
        }
    }
}
