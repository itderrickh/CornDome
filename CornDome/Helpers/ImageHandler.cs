using CornDome.Common;
using CornDome.Models.Cards;
using SkiaSharp;

namespace CornDome.Helpers
{
    public class ImageHandler(CardDweebConfiguration config)
    {
        public async Task<string> UploadImage(string cardName, IFormFile upload)
        {
            var uploadsFolder = config.AppData.UploadPath;
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var ext = Path.GetExtension(upload.FileName).ToLowerInvariant();
            var permittedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            if (!permittedExtensions.Contains(ext))
                return null;

            // Save with a unique filename
            var uniqueFileName = $"{cardName.Replace(" ", "_")}{ext}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);
            using (var stream = new FileStream(filePath, FileMode.OpenOrCreate))
            {
                await upload.CopyToAsync(stream);
            }

            var outputFileName = $"upload/{uniqueFileName}";

            return outputFileName;
        }

        public async Task<string> CreateResizedImage(IFormFile file, CardImageTypeEnum size, Guid guid)
        {
            var maxWidth = size == CardImageTypeEnum.Regular ? 600 : 227;
            var maxHeight = size == CardImageTypeEnum.Regular ? 850 : 320;
            var uploadLocation = size == CardImageTypeEnum.Regular ? "regular" : "small";

            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty or null");

            if (maxWidth <= 0 || maxHeight <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(maxWidth), "Image dimensions must be positive.");

            var uploadsFolder = config.AppData.ImagePath;
            var outputFolder = Path.Combine(uploadsFolder, uploadLocation);

            Directory.CreateDirectory(outputFolder);

            await using var inputStream = file.OpenReadStream();
            using var bitmap = SKBitmap.Decode(inputStream) ?? throw new ArgumentException("Invalid or unsupported image.");

            if (bitmap == null)
                throw new ArgumentException("Invalid or unsupported image.");

            // Calculate dimensions while preserving the aspect ratio.
            var scale = Math.Min(
                (double)maxWidth / bitmap.Width,
                (double)maxHeight / bitmap.Height);

            // Don't enlarge images that are already smaller.
            scale = Math.Min(scale, 1.0);

            var width = Math.Max(1, (int)Math.Round(bitmap.Width * scale));
            var height = Math.Max(1, (int)Math.Round(bitmap.Height * scale));

            using var resized = bitmap.Resize(
                new SKImageInfo(width, height),
                new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.None))
                ?? throw new InvalidOperationException("Image resize failed.");

            using var image = SKImage.FromBitmap(resized);
            using var encoded = image.Encode(SKEncodedImageFormat.Png, 100);

            var uniqueFileName = $"{guid}.png";
            var filePath = Path.Combine(outputFolder, uniqueFileName);
            await using (var outputStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                encoded.SaveTo(outputStream);
            }

            return $"{uploadLocation}/{uniqueFileName}";
        }
    }
}
