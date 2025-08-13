using Microsoft.AspNetCore.Http;
using System.Drawing;
using System.Drawing.Imaging;

namespace Infrastructure.Photos
{
    public static class ImageHelper
    {
        public static string ConvertToBase64(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Файл не может быть пустым");

            using (var inputStream = file.OpenReadStream())
            {
                // Читаем байты из файла
                using (var memoryStream = new MemoryStream())
                {
                    inputStream.CopyTo(memoryStream);
                    var fileBytes = memoryStream.ToArray();

                    // Конвертируем байты в строку Base64
                    return Convert.ToBase64String(fileBytes);
                }
            }
        }
    }
}
