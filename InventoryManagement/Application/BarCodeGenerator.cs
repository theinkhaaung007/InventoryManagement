using System.Drawing;
using System.Drawing.Imaging;
using ZXing;
using ZXing.Common;

namespace InventoryManagement.Application
{
    public static class BarCodeGenerator
    {
        public static string GenerateBarcodeNumber(string sku)
        {
           
            string digits = new string(sku.Where(char.IsDigit).ToArray());

            Random rnd = new Random();
            while (digits.Length < 12) 
            {
                digits += rnd.Next(0, 9).ToString();
            }

            int sum = 0;
            for (int i = 0; i < 12; i++)
            {
                int num = int.Parse(digits[i].ToString());
                sum += (i % 2 == 0) ? num : num * 3;
            }
            int checkDigit = (10 - (sum % 10)) % 10;

            return digits + checkDigit;
        }

        public static byte[] GenerateBarcodeImage(string barcode)
        {
            var writer = new BarcodeWriterPixelData
            {
                Format = BarcodeFormat.CODE_128,
                Options = new EncodingOptions
                {
                    Height = 100,
                    Width = 300,
                    Margin = 2
                }
            };

            var pixelData = writer.Write(barcode);
            using (var bitmap = new Bitmap(pixelData.Width, pixelData.Height, PixelFormat.Format32bppRgb))
            {
                var bitmapData = bitmap.LockBits(
                    new Rectangle(0, 0, pixelData.Width, pixelData.Height),
                    ImageLockMode.WriteOnly,
                    PixelFormat.Format32bppRgb);
                try
                {
                    System.Runtime.InteropServices.Marshal.Copy(pixelData.Pixels, 0, bitmapData.Scan0, pixelData.Pixels.Length);
                }
                finally
                {
                    bitmap.UnlockBits(bitmapData);
                }

                using (var stream = new MemoryStream())
                {
                    bitmap.Save(stream, ImageFormat.Png);
                    return stream.ToArray(); // image bytes to return to client
                }
            }
        }
    }
}
