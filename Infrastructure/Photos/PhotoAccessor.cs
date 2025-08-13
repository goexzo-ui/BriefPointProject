using Application.Interfaces;
using Application.Photos;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Infrastructure.Photos
{
    public class PhotoAccessor : IPhotoAccessor
    {
        public async Task<PhotoUploadResult> AddPhoto(IFormFile file)
        {
            if (file.Length > 0)
            {
                var base64 = await Task.Run(() => ImageHelper.ConvertToBase64(file));

                return new PhotoUploadResult
                {
                    PublicId = Guid.NewGuid().ToString(),
                    Url = base64
                };
            }

            return null;
        }
    }
}