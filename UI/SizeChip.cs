using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ChromeIconConverter.Core;

namespace ChromeIconConverter.UI
{
    /// <summary>
    /// 尺寸标签控件：勾选框 + 尺寸数字 + 删除按钮（仅自定义尺寸显示）。
    /// </summary>
    public class SizeChip : UserControl
    {
        private readonly CheckBox _check;
        private readonly Label _label;
        private readonly Button _deleteBtn;
        private bool _hover;

        public int SizeValue { get; }
        public bool IsStandard { get; }

        public bool Selected
        {
            get => _check.Checked;
            set => _check.Checked = value;
        }

        /// <summary>勾选状态变化时触发。</summary>
        public event Action<int, bool> SelectionChanged;
        /// <summary>请求删除时触发（仅自定义尺寸）。</summary>
        public event Action<int> RemoveRequested;

        public SizeChip(int size, bool isStandard, bool selected)
        {
            SizeValue = size;
            IsStandard = isStandard;

            SetStyle(ControlStyles.AllPaintingInWmPaint
                   | ControlStyles.UserPaint
                   | ControlStyles.DoubleBuffer
                   | ControlStyles.ResizeRedraw, true);

            Height = 32;
            Width = isStandard ? 60 : 92;
            BackColor = ModernTheme.ChipBg;
            Cursor = Cursors.Default;

            _check = new CheckBox
            {
                Checked = selected,
                Location = new Point(4, 7),
                Size = new Size(18, 18),
                BackColor = Color.Transparent,
            };
            _check.CheckedChanged += (s, e) =>
            {
                SelectionChanged?.Invoke(SizeValue, _check.Checked);
                Invalidate();
            };
            Controls.Add(_check);

            // 尺寸文字：截取前 4 个字符（防止数字过长），左对齐
            var labelText = size.ToString();
            if (labelText.Length > 4) labelText = labelText.Substring(0, 4);
            _label = new Label
            {
                Text = labelText,
                Font = ModernTheme.FontChip,
                ForeColor = ModernTheme.TextPrimary,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = false,
                Location = new Point(22, 4),
                Size = new Size(44, 24),
            };
            Controls.Add(_label);

            if (!isStandard)
            {
                _deleteBtn = new Button
                {
                    Text = "\u00D7",  // × 符号
                    FlatStyle = FlatStyle.Flat,
                    Size = new Size(22, 22),
                    Location = new Point(68, 5),
                    Font = new Font(ModernTheme.FontFamily, 11F, FontStyle.Bold),
                    ForeColor = ModernTheme.TextSecondary,
                    BackColor = ModernTheme.ChipBg,
                    Cursor = Cursors.Hand,
                    Padding = new Padding(0, 0, 0, 0),
                    Margin = new Padding(0),
                };
                _deleteBtn.FlatAppearance.BorderSize = 0;
                _deleteBtn.FlatAppearance.MouseOverBackColor = ModernTheme.Danger;
                _deleteBtn.MouseEnter += (s, e) => _deleteBtn.ForeColor = Color.White;
                _deleteBtn.MouseLeave += (s, e) => _deleteBtn.ForeColor = ModernTheme.TextSecondary;
                _deleteBtn.Click += (s, e) => RemoveRequested?.Invoke(SizeValue);
                Controls.Add(_deleteBtn);
            }

            MouseEnter += (s, e) => { _hover = true; Invalidate(); };
            MouseLeave += (s, e) => { _hover = false; Invalidate(); };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var bg = _hover ? ModernTheme.ChipHover
                  : (_check.Checked ? Color.FromArgb(230, ModernTheme.Primary) : ModernTheme.ChipBg);
            using (var b = new SolidBrush(bg))
                g.FillRectangle(b, ClientRectangle);

            using (var pen = new Pen(_check.Checked ? ModernTheme.Primary : ModernTheme.Border, 1))
            {
                var rect = new Rectangle(0, 0, Width - 1, Height - 1);
                g.DrawRectangle(pen, rect);
            }
        }
    }
}
