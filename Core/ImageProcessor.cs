using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace ChromeIconConverter.Core
{
    /// <summary>
    /// 高质量图片缩放核心：等比居中缩放，保留透明（PNG/ICO）或填白底（JPG/BMP）。
    /// </summary>
    public static class ImageProcessor
    {
        /// <summary>
        /// 把源图等比缩放到 targetSize×targetSize，居中放置，不足部分用背景色填充。
        /// </summary>
        public static Bitmap Resize(Image source, int targetSize, OutputFormat format)
        {
            var pf = format.GetPixelFormat();
            var bgColor = format.GetBackgroundColor();

            var bmp = new Bitmap(targetSize, targetSize, pf);
            using (var g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode   = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode       = SmoothingMode.HighQuality;
                g.PixelOffsetMode     = PixelOffsetMode.HighQuality;
                g.CompositingMode     = CompositingMode.SourceOver;
                g.CompositingQuality  = CompositingQuality.HighQuality;
                g.Clear(bgColor);

                var rect = ComputeFitRect(source.Size, targetSize);
                g.DrawImage(source, rect);
            }
            return bmp;
        }

        /// <summary>
        /// 计算等比缩放后的目标矩形（居中）。保持原图宽高比，缩放到 size 内接。
        /// </summary>
        public static Rectangle ComputeFitRect(Size sourceSize, int targetSize)
        {
            if (sourceSize.Width <= 0 || sourceSize.Height <= 0)
                return new Rectangle(0, 0, targetSize, targetSize);

            double scale = System.Math.Min(
                (double)targetSize / sourceSize.Width,
                (double)targetSize / sourceSize.Height);

            int w = (int)System.Math.Round(sourceSize.Width * scale);
            int h = (int)System.Math.Round(sourceSize.Height * scale);
            if (w < 1) w = 1;
            if (h < 1) h = 1;
            int x = (targetSize - w) / 2;
            int y = (targetSize - h) / 2;
            return new Rectangle(x, y, w, h);
        }

        /// <summary>生成预览用的缩略 Bitmap（供 PictureBox 显示）。</summary>
        public static Bitmap CreatePreview(Image source, int targetSize, OutputFormat format)
            => Resize(source, targetSize, format);
    }
}
