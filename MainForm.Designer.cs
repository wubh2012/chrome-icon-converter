using System.Drawing;
using System.Windows.Forms;
using ChromeIconConverter.Core;
using ChromeIconConverter.UI;

namespace ChromeIconConverter
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        // 顶部标题
        private Label _titleLabel;

        // 上传区
        private DragDropZone _dropZone;
        private Label _fileStatusLabel;

        // 尺寸管理区
        private Label _sizesTitleLabel;
        private FlowLayoutPanel _sizesPanel;
        private Label _customLabel;
        private NumericUpDown _customSizeInput;
        private Button _addSizeButton;
        private Label _customHintLabel;

        // 格式选择区
        private Label _formatTitleLabel;
        private Panel _formatPanel;
        private RadioButton _rbPng;
        private RadioButton _rbJpg;
        private RadioButton _rbBmp;
        private RadioButton _rbIco;
        private Label _formatHintLabel;

        // 预览区
        private Label _previewTitleLabel;
        private ComboBox _previewFileCombo;
        private FlowLayoutPanel _previewPanel;

        // 输出目录区
        private Label _outputDirLabel;
        private TextBox _outputDirBox;
        private Button _browseButton;

        // 按钮区
        private Button _convertButton;
        private Button _clearButton;

        // 进度区
        private ProgressBar _progressBar;
        private Label _progressLabel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            SuspendLayout();

            // ===== 窗体 =====
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(820, 720);
            BackColor = ModernTheme.Background;
            Text = "Chrome 图标转换器";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Font = ModernTheme.FontBody;
            ForeColor = ModernTheme.TextPrimary;

            // ===== 顶部标题 =====
            _titleLabel = new Label
            {
                Text = "Chrome 图标转换器",
                Font = ModernTheme.FontTitle,
                ForeColor = ModernTheme.TextPrimary,
                BackColor = ModernTheme.Background,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(24, 16),
                Size = new Size(760, 32),
            };
            Controls.Add(_titleLabel);

            // ===== 上传区 =====
            _dropZone = new DragDropZone
            {
                Location = new Point(24, 56),
                Size = new Size(772, 90),
            };
            Controls.Add(_dropZone);

            _fileStatusLabel = new Label
            {
                Text = "未选择文件",
                Font = ModernTheme.FontSmall,
                ForeColor = ModernTheme.TextSecondary,
                BackColor = ModernTheme.Background,
                Location = new Point(24, 150),
                Size = new Size(760, 18),
            };
            Controls.Add(_fileStatusLabel);

            // ===== 尺寸管理区 =====
            _sizesTitleLabel = new Label
            {
                Text = "输出尺寸（勾选要生成的尺寸，可自定义）",
                Font = ModernTheme.FontSubtitle,
                ForeColor = ModernTheme.TextPrimary,
                BackColor = ModernTheme.Background,
                Location = new Point(24, 174),
                Size = new Size(760, 22),
            };
            Controls.Add(_sizesTitleLabel);

            _sizesPanel = new FlowLayoutPanel
            {
                Location = new Point(24, 200),
                Size = new Size(772, 44),
                BackColor = ModernTheme.Surface,
                BorderStyle = BorderStyle.None,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = false,
                Padding = new Padding(6, 6, 6, 6),
            };
            Controls.Add(_sizesPanel);

            _customLabel = new Label
            {
                Text = "自定义尺寸：",
                Font = ModernTheme.FontBody,
                ForeColor = ModernTheme.TextPrimary,
                BackColor = ModernTheme.Background,
                Location = new Point(24, 250),
                Size = new Size(80, 28),
                TextAlign = ContentAlignment.MiddleLeft,
            };
            Controls.Add(_customLabel);

            _customSizeInput = new NumericUpDown
            {
                Location = new Point(108, 250),
                Size = new Size(80, 28),
                Minimum = IconSizes.MinCustom,
                Maximum = IconSizes.MaxCustom,
                Value = 64,
                Font = ModernTheme.FontBody,
            };
            Controls.Add(_customSizeInput);

            _addSizeButton = new Button
            {
                Text = "添加",
                Location = new Point(196, 249),
                Size = new Size(72, 30),
            };
            ModernTheme.ApplySecondaryButton(_addSizeButton);
            _addSizeButton.Height = 30;
            Controls.Add(_addSizeButton);

            _customHintLabel = new Label
            {
                Text = $"范围 {IconSizes.MinCustom}–{IconSizes.MaxCustom}",
                Font = ModernTheme.FontSmall,
                ForeColor = ModernTheme.TextSecondary,
                BackColor = ModernTheme.Background,
                Location = new Point(278, 250),
                Size = new Size(120, 28),
                TextAlign = ContentAlignment.MiddleLeft,
            };
            Controls.Add(_customHintLabel);

            // ===== 格式选择区 =====
            _formatTitleLabel = new Label
            {
                Text = "输出格式",
                Font = ModernTheme.FontSubtitle,
                ForeColor = ModernTheme.TextPrimary,
                BackColor = ModernTheme.Background,
                Location = new Point(24, 288),
                Size = new Size(760, 22),
            };
            Controls.Add(_formatTitleLabel);

            _formatPanel = new Panel
            {
                Location = new Point(24, 314),
                Size = new Size(772, 32),
                BackColor = ModernTheme.Background,
            };
            Controls.Add(_formatPanel);

            _rbPng = new RadioButton { Text = "PNG", Location = new Point(0, 4), Size = new Size(70, 24), Checked = true, Font = ModernTheme.FontBody };
            _rbJpg = new RadioButton { Text = "JPG", Location = new Point(80, 4), Size = new Size(70, 24), Font = ModernTheme.FontBody };
            _rbBmp = new RadioButton { Text = "BMP", Location = new Point(160, 4), Size = new Size(70, 24), Font = ModernTheme.FontBody };
            _rbIco = new RadioButton { Text = "ICO", Location = new Point(240, 4), Size = new Size(70, 24), Font = ModernTheme.FontBody };
            _formatPanel.Controls.Add(_rbPng);
            _formatPanel.Controls.Add(_rbJpg);
            _formatPanel.Controls.Add(_rbBmp);
            _formatPanel.Controls.Add(_rbIco);

            _formatHintLabel = new Label
            {
                Text = "PNG/ICO 支持透明，JPG/BMP 会填白底",
                Font = ModernTheme.FontSmall,
                ForeColor = ModernTheme.TextSecondary,
                BackColor = ModernTheme.Background,
                Location = new Point(330, 4),
                Size = new Size(440, 24),
                TextAlign = ContentAlignment.MiddleLeft,
            };
            _formatPanel.Controls.Add(_formatHintLabel);

            // ===== 预览区 =====
            _previewTitleLabel = new Label
            {
                Text = "预览",
                Font = ModernTheme.FontSubtitle,
                ForeColor = ModernTheme.TextPrimary,
                BackColor = ModernTheme.Background,
                Location = new Point(24, 354),
                Size = new Size(60, 22),
            };
            Controls.Add(_previewTitleLabel);

            _previewFileCombo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = ModernTheme.FontBody,
                Location = new Point(88, 354),
                Size = new Size(708, 22),
                FlatStyle = FlatStyle.Flat,
            };
            Controls.Add(_previewFileCombo);

            _previewPanel = new FlowLayoutPanel
            {
                Location = new Point(24, 380),
                Size = new Size(772, 170),
                BackColor = ModernTheme.Surface,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = true,
                Padding = new Padding(10, 10, 10, 10),
            };
            Controls.Add(_previewPanel);

            // ===== 输出目录区 =====
            _outputDirLabel = new Label
            {
                Text = "输出目录：",
                Font = ModernTheme.FontBody,
                ForeColor = ModernTheme.TextPrimary,
                BackColor = ModernTheme.Background,
                Location = new Point(24, 562),
                Size = new Size(80, 32),
                TextAlign = ContentAlignment.MiddleLeft,
            };
            Controls.Add(_outputDirLabel);

            _outputDirBox = new TextBox
            {
                Location = new Point(108, 566),
                Size = new Size(610, 28),
                Font = ModernTheme.FontBody,
                ReadOnly = false,
            };
            Controls.Add(_outputDirBox);

            _browseButton = new Button
            {
                Text = "浏览",
                Location = new Point(724, 565),
                Size = new Size(72, 30),
            };
            ModernTheme.ApplySecondaryButton(_browseButton);
            _browseButton.Height = 30;
            Controls.Add(_browseButton);

            // ===== 按钮区 =====
            _convertButton = new Button
            {
                Text = "开始转换",
                Location = new Point(24, 608),
                Size = new Size(600, 40),
            };
            ModernTheme.ApplyPrimaryButton(_convertButton);
            Controls.Add(_convertButton);

            _clearButton = new Button
            {
                Text = "清空",
                Location = new Point(632, 608),
                Size = new Size(164, 40),
            };
            ModernTheme.ApplySecondaryButton(_clearButton);
            Controls.Add(_clearButton);

            // ===== 进度区 =====
            _progressBar = new ProgressBar
            {
                Location = new Point(24, 660),
                Size = new Size(600, 18),
                Minimum = 0,
                Maximum = 100,
                Value = 0,
            };
            Controls.Add(_progressBar);

            _progressLabel = new Label
            {
                Text = "",
                Font = ModernTheme.FontSmall,
                ForeColor = ModernTheme.TextSecondary,
                BackColor = ModernTheme.Background,
                Location = new Point(632, 660),
                Size = new Size(164, 18),
                TextAlign = ContentAlignment.MiddleLeft,
            };
            Controls.Add(_progressLabel);

            ResumeLayout(false);
        }
    }
}
