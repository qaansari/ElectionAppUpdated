
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using SkiaSharp;
using System.Text;
namespace ElectionApp.Helpers
{
    public static class AppHelper
    {
        public static string HashWithSalt(this string password)
        {
            string saltstring = "CHYzqeN4plZekNC88Umm1Q==";
            // Generate a 128-bit salt using a sequence of
            // cryptographically strong random bytes.
            byte[] salt = Encoding.ASCII.GetBytes(saltstring);

            // derive a 256-bit subkey (use HMACSHA256 with 100,000 iterations)
            string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: password!,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 100000,
                numBytesRequested: 256 / 8));
            return hashed;
        }

        public static async Task CreateImage(string imageString, string imgPath)
        {
            var imageFile = imageString.Split('~');
            var imageBytes = Convert.FromBase64String(imageFile[1]);
            using var bitmap = SKBitmap.Decode(imageBytes);
            using var image = SKImage.FromBitmap(bitmap);
            using var data = image.Encode(SKEncodedImageFormat.Jpeg, quality: 90);
            await using var fileStream = File.OpenWrite(imgPath);
            data.SaveTo(fileStream);
        }
    }
}
