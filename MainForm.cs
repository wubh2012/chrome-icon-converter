using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ChromeIconConverter.Core;
using ChromeIconConverter.UI;

namespace ChromeIconConverter
{
    public partial class MainForm : Form
    {
        private readonly SizesConfig _sizesConfig;
        private readonly BatchProcessor _batchProcessor;
        private readonly List<string> _selectedFiles = new List<string>();
        private CancellationTokenSource _cts;
        private bool _isConverting;

        public MainForm()
        {
            InitializeComponent();

            _sizesConfig = SizesConfig.Load(SizesConfig.GetDefaultPath());
            _batchProcessor = new BatchProcessor();

            // 默认输出目录：桌面下的 ChromeIcons
            _outputDirBox.Text = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "ChromeIcons");

            WireEvents();
            RebuildSizeChips();
            RefreshConvertButtonState();
        }

        private void WireEvents()
        {
            _dropZone.FilesDropped += OnFilesDropped;
            _dropZone.ClickSelect += OnClickSelect;

            _addSizeButton.Click += OnAddCustomSize;
            _customSizeInput.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) OnAddCustomSize(s, e);
            };

            _rbPng.CheckedChanged += (s, e) => OnFormatChanged();
            _rbJpg.CheckedChanged += (s, e) => OnFormatChanged();
            _rbBmp.CheckedChanged += (s, e) => OnFormatChanged();
            _rbIco.CheckedChanged += (s, e) => OnFormatChanged();

            _previewFileCombo.SelectedIndexChanged += (s, e) => RebuildPreview();

            _browseButton.Click += OnBrowseOutputDir;
            _convertButton.Click += OnConvert;
            _clearButton.Click += OnClear;
        }

        // ===== 文件选择 =====
        private void OnFilesDropped(object sender, SelectFilesEventArgs e)
        {
            AddFiles(e.Files);
        }

        private void OnClickSelect(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "图片文件|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.tif;*.tiff|所有文件|*.*",
                Title = "选择图片"
            })
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                    AddFiles(dlg.FileNames);
            }
        }

        private void AddFiles(IEnumerable<string> files)
        {
            int addedStartIndex = _selectedFiles.Count;
            foreach (var f in files)
            {
                if (DragDropZone.IsSupportedImage(f) && !_selectedFiles.Contains(f))
                    _selectedFiles.Add(f);
            }
            UpdateFileStatus();
            // 若本次有新文件加入，预览切到最新一张
            if (_selectedFiles.Count > addedStartIndex)
            {
                RefreshPreviewFileCombo(_selectedFiles.Count - 1);
            }
            else
            {
                RebuildPreview();
            }
        }

        private void UpdateFileStatus()
        {
            _fileStatusLabel.Text = _selectedFiles.Count == 0
                ? "未选择文件"
                : $"已选择 {_selectedFiles.Count} 个文件";
            RefreshConvertButtonState();
        }

        // ===== 尺寸管理 =====
        private void RebuildSizeChips()
        {
            _sizesPanel.SuspendLayout();
            _sizesPanel.Controls.Clear();
            foreach (var item in _sizesConfig.Items)
            {
                var chip = new SizeChip(item.Size, item.IsStandard, item.Selected);
                chip.SelectionChanged += OnChipSelectionChanged;
                chip.RemoveRequested += OnChipRemoveRequested;
                _sizesPanel.Controls.Add(chip);
            }
            _sizesPanel.ResumeLayout(true);
            RefreshConvertButtonState();
        }

        private void OnAddCustomSize(object sender, EventArgs e)
        {
            int size = (int)_customSizeInput.Value;
            var (ok, error) = _sizesConfig.AddCustom(size);
            if (!ok)
            {
                MessageBox.Show(this, error, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            _sizesConfig.Save(SizesConfig.GetDefaultPath());
            RebuildSizeChips();
            RebuildPreview();
            _customSizeInput.Value = Math.Max(IconSizes.MinCustom, Math.Min(size + 1, IconSizes.MaxCustom));
        }

        private void OnChipSelectionChanged(int size, bool selected)
        {
            _sizesConfig.ToggleSelected(size, selected);
            _sizesConfig.Save(SizesConfig.GetDefaultPath());
            RefreshConvertButtonState();
            RebuildPreview();
        }

        private void OnChipRemoveRequested(int size)
        {
            var (ok, error) = _sizesConfig.Remove(size);
            if (!ok)
            {
                MessageBox.Show(this, error, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            _sizesConfig.Save(SizesConfig.GetDefaultPath());
            RebuildSizeChips();
            RebuildPreview();
        }

        // ===== 格式选择 =====
        private OutputFormat GetSelectedFormat()
        {
            if (_rbJpg.Checked) return OutputFormat.Jpg;
            if (_rbBmp.Checked) return OutputFormat.Bmp;
            if (_rbIco.Checked) return OutputFormat.Ico;
            return OutputFormat.Png;
        }

        private void OnFormatChanged()
        {
            var fmt = GetSelectedFormat();
            _formatHintLabel.Text = fmt.SupportsTransparency()
                ? $"{fmt.DisplayName()} 支持透明背景"
                : $"{fmt.DisplayName()} 不支持透明，将填充白色背景";
            RebuildPreview();
        }

        // ===== 预览 =====
        /// <summary>刷新预览文件下拉框，并把选中项设为指定索引（默认最后一张）。</summary>
        private void RefreshPreviewFileCombo(int selectIndex = -1)
        {
            _previewFileCombo.SelectedIndexChanged -= (s, e) => RebuildPreview();
            try
            {
                _previewFileCombo.Items.Clear();
                foreach (var f in _selectedFiles)
                    _previewFileCombo.Items.Add(Path.GetFileName(f));
                if (_previewFileCombo.Items.Count > 0)
                {
                    int idx = selectIndex < 0
                        ? _previewFileCombo.Items.Count - 1
                        : Math.Min(selectIndex, _previewFileCombo.Items.Count - 1);
                    idx = Math.Max(0, idx);
                    _previewFileCombo.SelectedIndex = idx;
                }
            }
            finally
            {
                _previewFileCombo.SelectedIndexChanged += (s, e) => RebuildPreview();
            }
            RebuildPreview();
        }

        /// <summary>获取当前预览的源文件路径。</summary>
        private string GetCurrentPreviewFile()
        {
            if (_selectedFiles.Count == 0) return null;
            int idx = _previewFileCombo.SelectedIndex;
            if (idx < 0 || idx >= _selectedFiles.Count) idx = 0;
            return _selectedFiles[idx];
        }

        private void RebuildPreview()
        {
            _previewPanel.SuspendLayout();
            // 释放旧 PictureBox 的 Bitmap
            foreach (Control c in _previewPanel.Controls)
            {
                if (c is PreviewBox pb) pb.DisposeImage();
            }
            _previewPanel.Controls.Clear();

            if (_selectedFiles.Count == 0)
            {
                var hint = new Label
                {
                    Text = "选择图片后此处显示各尺寸预览",
                    Font = ModernTheme.FontSmall,
                    ForeColor = ModernTheme.TextSecondary,
                    BackColor = ModernTheme.Surface,
                    AutoSize = false,
                    Size = new Size(752, 150),
                    TextAlign = ContentAlignment.MiddleCenter,
                };
                _previewPanel.Controls.Add(hint);
                _previewPanel.ResumeLayout(true);
                return;
            }

            var sizes = _sizesConfig.GetSelected();
            if (sizes.Count == 0)
            {
                var hint = new Label
                {
                    Text = "请至少勾选一个尺寸",
                    Font = ModernTheme.FontSmall,
                    ForeColor = ModernTheme.TextSecondary,
                    BackColor = ModernTheme.Surface,
                    AutoSize = false,
                    Size = new Size(752, 150),
                    TextAlign = ContentAlignment.MiddleCenter,
                };
                _previewPanel.Controls.Add(hint);
                _previewPanel.ResumeLayout(true);
                return;
            }

            var format = GetSelectedFormat();
            var previewFile = GetCurrentPreviewFile();
            if (string.IsNullOrEmpty(previewFile))
            {
                _previewPanel.ResumeLayout(true);
                return;
            }
            try
            {
                Image src;
                using (var fs = new FileStream(previewFile, FileMode.Open, FileAccess.Read, FileShare.Read))
                    src = Image.FromStream(fs);

                foreach (var size in sizes)
                {
                    Bitmap previewBmp;
                    try { previewBmp = ImageProcessor.CreatePreview(src, size, format); }
                    catch { continue; }

                    var pb = new PreviewBox(size, format)
                    {
                        Margin = new Padding(8, 8, 8, 8),
                    };
                    pb.SetImage(previewBmp);
                    _previewPanel.Controls.Add(pb);
                }
                src.Dispose();
            }
            catch (Exception ex)
            {
                var hint = new Label
                {
                    Text = "预览失败：" + ex.Message,
                    Font = ModernTheme.FontSmall,
                    ForeColor = ModernTheme.Danger,
                    BackColor = ModernTheme.Surface,
                    AutoSize = false,
                    Size = new Size(752, 150),
                    TextAlign = ContentAlignment.MiddleCenter,
                };
                _previewPanel.Controls.Add(hint);
            }
            _previewPanel.ResumeLayout(true);
        }

        // ===== 输出目录 =====
        private void OnBrowseOutputDir(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog
            {
                Description = "选择输出目录",
                ShowNewFolderButton = true,
            })
            {
                if (Directory.Exists(_outputDirBox.Text))
                    dlg.SelectedPath = _outputDirBox.Text;
                if (dlg.ShowDialog() == DialogResult.OK)
                    _outputDirBox.Text = dlg.SelectedPath;
            }
        }

        // ===== 转换 =====
        private void RefreshConvertButtonState()
        {
            if (_isConverting) return;
            bool canConvert = _selectedFiles.Count > 0 && _sizesConfig.HasAnySelected();
            _convertButton.Enabled = canConvert;
            _convertButton.BackColor = canConvert ? ModernTheme.Primary : ModernTheme.TextSecondary;
        }

        private async void OnConvert(object sender, EventArgs e)
        {
            if (_isConverting)
            {
                // 当前为"取消"状态
                _cts?.Cancel();
                return;
            }

            var sizes = _sizesConfig.GetSelected();
            if (sizes.Count == 0)
            {
                MessageBox.Show(this, "请至少勾选一个尺寸", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (_selectedFiles.Count == 0)
            {
                MessageBox.Show(this, "请先选择图片", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var outputDir = _outputDirBox.Text.Trim();
            if (string.IsNullOrEmpty(outputDir))
            {
                MessageBox.Show(this, "请选择输出目录", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var format = GetSelectedFormat();
            _cts = new CancellationTokenSource();
            _isConverting = true;
            SetConvertingUI(true);

            var progress = new Progress<(int done, int total, string current)>(p =>
            {
                _progressBar.Value = p.total == 0 ? 0 : (int)(p.done * 100.0 / p.total);
                _progressLabel.Text = $"{p.done}/{p.total}";
            });

            try
            {
                var result = await _batchProcessor.ProcessAsync(
                    _selectedFiles, outputDir, sizes, format, progress, _cts.Token);

                if (result.HasErrors)
                {
                    var msg = $"完成 {result.Processed}/{result.TotalFiles} 个文件，{result.Errors.Count} 个失败：\n\n"
                            + string.Join("\n", result.Errors.Select(e => $"• {Path.GetFileName(e.file)}: {e.error}"));
                    MessageBox.Show(this, msg, "完成（含错误）", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(this,
                        $"成功转换 {result.Processed} 个文件，共 {result.Processed * sizes.Count} 张图标已保存到：\n{outputDir}",
                        "转换完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (OperationCanceledException)
            {
                _progressLabel.Text = "已取消";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "转换失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isConverting = false;
                SetConvertingUI(false);
                _cts?.Dispose();
                _cts = null;
            }
        }

        private void SetConvertingUI(bool converting)
        {
            _convertButton.Text = converting ? "取消" : "开始转换";
            if (converting)
            {
                ModernTheme.ApplyDangerButton(_convertButton);
                _convertButton.Enabled = true;
            }
            else
            {
                ModernTheme.ApplyPrimaryButton(_convertButton);
                _progressBar.Value = 0;
                _progressLabel.Text = "";
                RefreshConvertButtonState();
            }
            _dropZone.Enabled = !converting;
            _addSizeButton.Enabled = !converting;
            _customSizeInput.Enabled = !converting;
            _browseButton.Enabled = !converting;
            _clearButton.Enabled = !converting;
            _previewFileCombo.Enabled = !converting;
            foreach (Control c in _sizesPanel.Controls)
                c.Enabled = !converting;
            foreach (Control c in _formatPanel.Controls)
                c.Enabled = !converting;
        }

        private void OnClear(object sender, EventArgs e)
        {
            _selectedFiles.Clear();
            _previewFileCombo.Items.Clear();
            _previewFileCombo.SelectedIndex = -1;
            UpdateFileStatus();
            RebuildPreview();
        }
    }
}
