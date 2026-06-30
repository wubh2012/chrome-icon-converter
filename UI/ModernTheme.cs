using System.Drawing;
using System.Windows.Forms;

namespace ChromeIconConverter.UI
{
    /// <summary>
    /// 现代简约风格主题：集中管理配色、字体与 Flat 样式辅助方法。
    /// </summary>
    internal static class ModernTheme
    {
        // 配色（浅色主题）
        public static readonly Color Background     = ColorTranslator.FromHtml("#F5F6F8");
        public static readonly Color Surface        = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color Primary        = ColorTranslator.FromHtml("#2D7FF9");
        public static readonly Color PrimaryHover   = ColorTranslator.FromHtml("#1A66E0");
        public static readonly Color TextPrimary    = ColorTranslator.FromHtml("#1F2329");
        public static readonly Color TextSecondary  = ColorTranslator.FromHtml("#8A8F99");
        public static readonly Color Border         = ColorTranslator.FromHtml("#E5E6EB");
        public static readonly Color Success        = ColorTranslator.FromHtml("#00B42A");
        public static readonly Color Danger         = ColorTranslator.FromHtml("#F53F3F");
        public static readonly Color DangerHover    = ColorTranslator.FromHtml("#CB2634");
        public static readonly Color ChipBg         = ColorTranslator.FromHtml("#F2F3F5");
        public static readonly Color ChipHover      = ColorTranslator.FromHtml("#E5E6EB");
        public static readonly Color CheckerLight   = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color CheckerDark    = ColorTranslator.FromHtml("#E8E9EC");

        // 字体
        public const string FontFamily = "Segoe UI";
        public static readonly Font FontTitle       = new Font(FontFamily, 14F, FontStyle.Bold);
        public static readonly Font FontSubtitle    = new Font(FontFamily, 10F, FontStyle.Bold);
        public static readonly Font FontBody        = new Font(FontFamily, 9F);
        public static readonly Font FontBodyBold    = new Font(FontFamily, 9F, FontStyle.Bold);
        public static readonly Font FontSmall       = new Font(FontFamily, 8.5F);
        public static readonly Font FontChip        = new Font(FontFamily, 9F, FontStyle.Bold);

        /// <summary>应用主按钮样式（蓝底白字，Flat）。</summary>
        public static void ApplyPrimaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = Primary;
            btn.ForeColor = Color.White;
            btn.Font = FontBodyBold;
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = PrimaryHover;
            btn.FlatAppearance.MouseDownBackColor = PrimaryHover;
            btn.Padding = new Padding(0);
            btn.Height = 40;
        }

        /// <summary>应用次要按钮样式（白底灰边）。</summary>
        public static void ApplySecondaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = Surface;
            btn.ForeColor = TextPrimary;
            btn.Font = FontBody;
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Border;
            btn.FlatAppearance.MouseOverBackColor = Background;
            btn.FlatAppearance.MouseDownBackColor = Border;
            btn.Height = 40;
        }

        /// <summary>应用危险按钮样式（红底白字）。</summary>
        public static void ApplyDangerButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = Danger;
            btn.ForeColor = Color.White;
            btn.Font = FontBodyBold;
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = DangerHover;
            btn.FlatAppearance.MouseDownBackColor = DangerHover;
            btn.Height = 40;
        }

        /// <summary>绘制棋盘格透明指示背景。</summary>
        public static void DrawCheckerboard(Graphics g, Rectangle rect, int cell = 8)
        {
            using (var bLight = new SolidBrush(CheckerLight))
            using (var bDark = new SolidBrush(CheckerDark))
            {
                bool flip = false;
                for (int y = 0; y < rect.Height; y += cell)
                {
                    bool rowFlip = flip;
                    for (int x = 0; x < rect.Width; x += cell)
                    {
                        var cellRect = new Rectangle(rect.X + x, rect.Y + y, cell, cell);
                        g.FillRectangle(rowFlip ? bDark : bLight, cellRect);
                        rowFlip = !rowFlip;
                    }
                    flip = !flip;
                }
            }
        }
    }
}
