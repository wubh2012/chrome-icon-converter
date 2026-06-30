using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace ChromeIconConverter.Core
{
    /// <summary>批量处理结果。</summary>
    public class BatchResult
    {
        public int TotalFiles { get; }
        public int Processed { get; }
        public IReadOnlyList<(string file, string error)> Errors { get; }

        public BatchResult(int totalFiles, int processed, IReadOnlyList<(string, string)> errors)
        {
            TotalFiles = totalFiles;
            Processed = processed;
            Errors = errors;
        }

        public bool HasErrors => Errors.Count > 0;
    }

    /// <summary>
    /// 批量处理编排：多文件 × 多尺寸异步转换，支持进度回传与取消。
    /// </summary>
    public class BatchProcessor
    {
        /// <summary>
        /// 异步处理多个文件，输出到指定目录。
        /// </summary>
        public async Task<BatchResult> ProcessAsync(
            IReadOnlyList<string> files,
            string outputDir,
            IReadOnlyList<int> selectedSizes,
            OutputFormat format,
            IProgress<(int done, int total, string current)> progress,
            CancellationToken ct)
        {
            if (!Directory.Exists(outputDir))
                Directory.CreateDirectory(outputDir);

            int done = 0;
            var errors = new List<(string, string)>();

            await Task.Run(() =>
            {
                foreach (var file in files)
                {
                    ct.ThrowIfCancellationRequested();
                    try
                    {
                        ProcessOneFile(file, outputDir, selectedSizes, format);
                    }
                    catch (OperationCanceledException) { throw; }
                    catch (Exception ex)
                    {
                        errors.Add((file, ex.Message));
                    }
                    done++;
                    progress?.Report((done, files.Count, file));
                }
            }, ct);

            return new BatchResult(files.Count, done - errors.Count, errors);
        }

        /// <summary>处理单个文件：加载 → 缩放各尺寸 → 保存。</summary>
        private void ProcessOneFile(string filePath, string outputDir, IReadOnlyList<int> sizes, OutputFormat format)
        {
            // 用字节流加载避免 Image.FromFile 锁文件
            Image src;
            using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                src = Image.FromStream(fs);
            }

            try
            {
                foreach (var size in sizes)
                {
                    using (var result = ImageProcessor.Resize(src, size, format))
                    {
                        var outPath = OutputNaming.BuildPath(outputDir, filePath, size, format);
                        result.Save(format, outPath);
                    }
                }
            }
            finally
            {
                src.Dispose();
            }
        }
    }
}
