using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ChromeIconConverter.Core;

namespace ChromeIconConverter.UI
{
    /// <summary>
    /// 预览框：自带棋盘格/白底背景，显示指定尺寸的缩略图，并标注尺寸与格式。
    /// </summary>
    public class PreviewBox : UserControl
    {
        private readonly int _size;
        private readonly OutputFormat _format;
        private Bitmap _image;

        public PreviewBox(int size, OutputFormat format)
        {
            _size = size;
            _format = format;

            SetStyle(ControlStyles.AllPaintingInWmPaint
                   | ControlStyles.UserPaint
                   | ControlStyles.OptimizedDoubleBuffer
                   | ControlStyles.ResizeRedraw, true);

            // 显示位尺寸：小尺寸放大显示以便观察
            int displaySize = GetDisplaySize(size);
            int totalW = displaySize + 16;
            int totalH = displaySize + 30;
            Size = new Size(totalW, totalH);
            BackColor = ModernTheme.Surface;
        }

        public void SetImage(Bitmap bmp)
        {
            _image?.Dispose();
            _image = bmp;
            Invalidate();
        }

        public void DisposeImage()
        {
            _image?.Dispose();
            _image = null;
        }

        private static int GetDisplaySize(int target)
        {
            // 小尺寸放大显示，大尺寸限制最大显示位
            if (target <= 16) return 48;
            if (target <= 48) return 64;
            if (target <= 128) return 96;
            return 128;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int displaySize = GetDisplaySize(_size);
            var imgRect = new Rectangle(8, 8, displaySize, displaySize);

            // 背景：透明格式画棋盘格，非透明格式画白底
            if (_format.SupportsTransparency())
                ModernTheme.DrawCheckerboard(g, imgRect, 8);
            else
            {
                using (var b = new SolidBrush(Color.White))
                    g.FillRectangle(b, imgRect);
            }

            // 边框
            using (var pen = new Pen(ModernTheme.Border, 1))
                g.DrawRectangle(pen, imgRect);

            // 图片（等比缩放居中绘制到 imgRect）
            if (_image != null)
            {
                var fit = ImageProcessor.ComputeFitRect(_image.Size, displaySize);
                fit.X += imgRect.X;
                fit.Y += imgRect.Y;
                g.DrawImage(_image, fit);
            }

            // 底部标注：尺寸 + 格式（2 字符以内完整显示）
            var labelRect = new Rectangle(0, imgRect.Bottom + 2, Width, 18);
            using (var b = new SolidBrush(ModernTheme.TextPrimary))
            {
                var sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center,
                    Trimming = StringTrimming.EllipsisCharacter,
                    FormatFlags = StringFormatFlags.NoWrap
                };
                var text = $"{_size}×{_size} {_format.DisplayName()}";
                g.DrawString(text, ModernTheme.FontSmall, b, labelRect, sf);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _image?.Dispose();
            base.Dispose(disposing);
        }
    }
}
