namespace ChromeIconConverter.Core
{
    /// <summary>
    /// Chrome 插件标准图标尺寸常量。
    /// </summary>
    internal static class IconSizes
    {
        public const int Small  = 16;
        public const int Medium = 48;
        public const int Large  = 128;
        public const int XLarge = 256;

        /// <summary>4 个标准尺寸（升序）。</summary>
        public static int[] Standards
        {
            get
            {
                int a = 16;
                int b = 48;
                int c = 128;
                int d = 256;
                return new int[] { a, b, c, d };
            }
        }

        /// <summary>自定义尺寸允许的范围。</summary>
        public const int MinCustom = 8;
        public const int MaxCustom = 512;

        public static bool IsStandard(int size) =>
            size == Small || size == Medium || size == Large || size == XLarge;
    }
}
