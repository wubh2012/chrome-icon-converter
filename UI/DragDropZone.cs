using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ChromeIconConverter.UI
{
    /// <summary>
    /// 自绘拖拽上传区域：虚线边框，拖入时高亮反馈。
    /// </summary>
    public class DragDropZone : UserControl
    {
        private bool _isDragging;
        private bool _hover;

        public event EventHandler<SelectFilesEventArgs> FilesDropped;
        public event EventHandler ClickSelect;

        private readonly Label _hintLabel;
        private readonly Button _selectButton;

        public DragDropZone()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint
                   | ControlStyles.UserPaint
                   | ControlStyles.DoubleBuffer
                   | ControlStyles.ResizeRedraw, true);

            BackColor = ModernTheme.Surface;
            AllowDrop = true;

            _hintLabel = new Label
            {
                Text = "拖拽图片到此处，或",
                Font = ModernTheme.FontBody,
                ForeColor = ModernTheme.TextSecondary,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.BottomCenter,
                AutoSize = false,
            };
            Controls.Add(_hintLabel);

            _selectButton = new Button
            {
                Text = "选择图片",
                FlatStyle = FlatStyle.Flat,
                Width = 120,
            };
            ModernTheme.ApplyPrimaryButton(_selectButton);
            _selectButton.Click += (s, e) => ClickSelect?.Invoke(this, e);
            Controls.Add(_selectButton);

            // 设置 Height 在创建子控件之后，避免 OnResize 时子控件为 null
            Height = 110;

            DragEnter += OnDragEnter;
            DragLeave += OnDragLeave;
            DragDrop  += OnDragDrop;
            MouseEnter += (s, e) => { _hover = true; Invalidate(); };
            MouseLeave += (s, e) => { _hover = false; Invalidate(); };
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            // 构造期间可能触发 Resize，子控件尚未创建
            if (_hintLabel == null || _selectButton == null) return;
            _hintLabel.Location = new Point(0, 18);
            _hintLabel.Size = new Size(Width, 28);
            _selectButton.Location = new Point((Width - _selectButton.Width) / 2, 54);
        }

        private void OnDragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                var files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (HasSupportedImage(files))
                {
                    e.Effect = DragDropEffects.Copy;
                    _isDragging = true;
                    Invalidate();
                }
            }
        }

        private void OnDragLeave(object sender, EventArgs e)
        {
            _isDragging = false;
            Invalidate();
        }

        private void OnDragDrop(object sender, DragEventArgs e)
        {
            _isDragging = false;
            Invalidate();
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                var files = (string[])e.Data.GetData(DataFormats.FileDrop);
                FilesDropped?.Invoke(this, new SelectFilesEventArgs(files));
            }
        }

        public static bool IsSupportedImage(string path)
        {
            var ext = System.IO.Path.GetExtension(path).ToLowerInvariant();
            return ext == ".png" || ext == ".jpg" || ext == ".jpeg"
                || ext == ".bmp" || ext == ".gif" || ext == ".tif" || ext == ".tiff";
        }

        private static bool HasSupportedImage(string[] files)
        {
            if (files == null) return false;
            foreach (var f in files)
                if (IsSupportedImage(f)) return true;
            return false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var borderColor = _isDragging ? ModernTheme.Primary
                            : _hover ? ModernTheme.PrimaryHover
                            : ModernTheme.Border;
            using (var pen = new Pen(borderColor, 1.5f))
            {
                pen.DashStyle = DashStyle.Dash;
                var rect = new Rectangle(0, 0, Width - 1, Height - 1);
                g.DrawRectangle(pen, rect);
            }

            if (_isDragging)
            {
                using (var b = new SolidBrush(Color.FromArgb(20, ModernTheme.Primary)))
                    g.FillRectangle(b, ClientRectangle);
            }
        }
    }

    public class SelectFilesEventArgs : EventArgs
    {
        public string[] Files { get; }
        public SelectFilesEventArgs(string[] files) { Files = files; }
    }
}
