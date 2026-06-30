using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace ChromeIconConverter.Core
{
    /// <summary>单个尺寸项。</summary>
    public class SizeItem
    {
        public int Size { get; set; }
        public bool Selected { get; set; }
        public bool IsStandard { get; set; }
    }

    /// <summary>
    /// 尺寸集合管理：标准 4 个 + 用户自定义，支持增删/勾选/去重/排序/JSON 持久化。
    /// </summary>
    public class SizesConfig
    {
        private readonly List<SizeItem> _items = new List<SizeItem>();

        public IReadOnlyList<SizeItem> Items => _items;

        public SizesConfig()
        {
            foreach (var s in IconSizes.Standards)
                _items.Add(new SizeItem { Size = s, Selected = true, IsStandard = true });
        }

        /// <summary>添加自定义尺寸（去重 + 范围校验）。</summary>
        public (bool ok, string error) AddCustom(int size)
        {
            if (size < IconSizes.MinCustom || size > IconSizes.MaxCustom)
                return (false, $"尺寸范围 {IconSizes.MinCustom}–{IconSizes.MaxCustom}");
            if (_items.Any(i => i.Size == size))
                return (false, "该尺寸已存在");
            _items.Add(new SizeItem { Size = size, Selected = true, IsStandard = false });
            return (true, null);
        }

        /// <summary>删除自定义尺寸（标准尺寸不可删）。</summary>
        public (bool ok, string error) Remove(int size)
        {
            var item = _items.FirstOrDefault(i => i.Size == size);
            if (item == null) return (false, "尺寸不存在");
            if (item.IsStandard) return (false, "标准尺寸不可删除");
            _items.Remove(item);
            return (true, null);
        }

        /// <summary>切换勾选状态。</summary>
        public void ToggleSelected(int size, bool selected)
        {
            var item = _items.FirstOrDefault(i => i.Size == size);
            if (item != null) item.Selected = selected;
        }

        /// <summary>获取当前勾选的尺寸集合（升序）。</summary>
        public IReadOnlyList<int> GetSelected() =>
            _items.Where(i => i.Selected).Select(i => i.Size).OrderBy(s => s).ToList();

        /// <summary>是否存在任意勾选项。</summary>
        public bool HasAnySelected() => _items.Any(i => i.Selected);

        /// <summary>持久化到 JSON 文件。</summary>
        public void Save(string path)
        {
            try
            {
                var dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);
                var json = JsonSerializer.Serialize(_items, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(path, json);
            }
            catch
            {
                // 持久化失败不阻断主流程
            }
        }

        /// <summary>从 JSON 文件加载（失败回退默认）。</summary>
        public static SizesConfig Load(string path)
        {
            var cfg = new SizesConfig();
            if (!File.Exists(path)) return cfg;
            try
            {
                var items = JsonSerializer.Deserialize<List<SizeItem>>(File.ReadAllText(path));
                if (items == null) return cfg;

                cfg._items.Clear();
                // 标准尺寸始终存在（保留用户勾选状态，缺失则默认选中）
                foreach (var s in IconSizes.Standards)
                {
                    var exist = items.FirstOrDefault(i => i.Size == s);
                    cfg._items.Add(new SizeItem
                    {
                        Size = s,
                        Selected = exist?.Selected ?? true,
                        IsStandard = true
                    });
                }
                // 追加自定义尺寸
                foreach (var i in items.Where(i => !IconSizes.IsStandard(i.Size)))
                    cfg._items.Add(i);
                return cfg;
            }
            catch
            {
                return new SizesConfig();
            }
        }

        /// <summary>获取默认持久化路径。</summary>
        public static string GetDefaultPath()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return Path.Combine(appData, "ChromeIconConverter", "sizes.json");
        }
    }
}
