using System.IO;

namespace ChromeIconConverter.Core
{
    /// <summary>
    /// 输出文件命名规则：{原文件名}_{宽}x{高}{.按格式的扩展名}
    /// </summary>
    public static class OutputNaming
    {
        /// <summary>构建输出文件名。</summary>
        public static string Build(string sourceFilePath, int size, OutputFormat format)
        {
            var name = Path.GetFileNameWithoutExtension(sourceFilePath);
            // 清理非法文件名字符
            foreach (var c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            return $"{name}_{size}x{size}{format.Extension()}";
        }

        /// <summary>构建输出文件的完整路径。</summary>
        public static string BuildPath(string outputDir, string sourceFilePath, int size, OutputFormat format)
            => Path.Combine(outputDir, Build(sourceFilePath, size, format));
    }
}
