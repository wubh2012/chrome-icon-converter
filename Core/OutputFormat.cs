using System.Drawing;
using System.Drawing.Imaging;

namespace ChromeIconConverter.Core
{
    /// <summary>输出图片格式。</summary>
    public enum OutputFormat
    {
        Png,
        Jpg,
        Bmp,
        Ico
    }

    /// <summary>输出格式适配：扩展名、透明支持、保存方法。</summary>
    public static class OutputFormatExtensions
    {
        public static string Extension(this OutputFormat f)
        {
            switch (f)
            {
                case OutputFormat.Png: return ".png";
                case OutputFormat.Jpg: return ".jpg";
                case OutputFormat.Bmp: return ".bmp";
                case OutputFormat.Ico: return ".ico";
                default: return ".png";
            }
        }

        public static string DisplayName(this OutputFormat f)
        {
            switch (f)
            {
                case OutputFormat.Png: return "PNG";
                case OutputFormat.Jpg: return "JPG";
                case OutputFormat.Bmp: return "BMP";
                case OutputFormat.Ico: return "ICO";
                default: return "PNG";
            }
        }

        /// <summary>该格式是否支持透明背景。</summary>
        public static bool SupportsTransparency(this OutputFormat f)
            => f == OutputFormat.Png || f == OutputFormat.Ico;

        /// <summary>该格式应使用的像素格式。</summary>
        public static PixelFormat GetPixelFormat(this OutputFormat f)
            => f.SupportsTransparency() ? PixelFormat.Format32bppArgb : PixelFormat.Format24bppRgb;

        /// <summary>该格式应填充的背景色。</summary>
        public static Color GetBackgroundColor(this OutputFormat f)
            => f.SupportsTransparency() ? Color.Transparent : Color.White;

        /// <summary>按格式保存 Bitmap 到指定路径。</summary>
        public static void Save(this Bitmap bmp, OutputFormat format, string path)
        {
            switch (format)
            {
                case OutputFormat.Png:
                    bmp.Save(path, ImageFormat.Png);
                    break;
                case OutputFormat.Jpg:
                    var jpgEncoder = GetEncoder(ImageFormat.Jpeg);
                    if (jpgEncoder != null)
                    {
                        var jpgParams = new EncoderParameters(1);
                        jpgParams.Param[0] = new EncoderParameter(Encoder.Quality, 95L);
                        bmp.Save(path, jpgEncoder, jpgParams);
                    }
                    else
                    {
                        bmp.Save(path, ImageFormat.Jpeg);
                    }
                    break;
                case OutputFormat.Bmp:
                    bmp.Save(path, ImageFormat.Bmp);
                    break;
                case OutputFormat.Ico:
                    // ICO 文件：写入 PNG 字节到 .ico 扩展名（现代 ICO 支持 PNG 容器）
                    bmp.Save(path, ImageFormat.Png);
                    break;
            }
        }

        private static ImageCodecInfo GetEncoder(ImageFormat format)
        {
            var codecs = ImageCodecInfo.GetImageEncoders();
            foreach (var c in codecs)
            {
                if (c.FormatID == format.Guid)
                    return c;
            }
            return null;
        }
    }
}
