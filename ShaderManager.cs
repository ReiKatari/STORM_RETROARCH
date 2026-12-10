using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Media;

namespace StormRetroArch;

public class ShaderItem : ShaderPresetItem { }

public class ShaderPresetItem : INotifyPropertyChanged
{
    private bool _isActive;
    private ImageSource? _previewImage;

    public string Name { get; set; } = "";
    public string Category { get; set; } = "CRT и ЭЛТ мониторы";
    public string CategoryKey { get; set; } = "CRT";
    public string Description { get; set; } = "";
    public string RelativePath { get; set; } = "";
    public int PassesCount { get; set; } = 1;
    public string IconPathData { get; set; } = "M21 3H3c-1.1 0-2 .9-2 2v12c0 1.1.9 2 2 2h5v2h8v-2h5c1.1 0 1.99-.9 1.99-2L23 5c0-1.1-.9-2-2-2zm0 14H3V5h18v12z";
    public string IconColor { get; set; } = "#38BDF8";

    public ImageSource? PreviewImage
    {
        get
        {
            if (_previewImage == null)
            {
                _previewImage = ShaderManager.RenderPreviewBitmapForPreset(this, false);
            }
            return _previewImage;
        }
        set
        {
            _previewImage = value;
            OnPropertyChanged();
        }
    }

    public bool IsActive
    {
        get => _isActive;
        set
        {
            if (_isActive != value)
            {
                _isActive = value;
                OnPropertyChanged();
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

public static class ShaderManager
{
    public static readonly string ShadersDir = Directory.Exists(Path.Combine(CoreManager.InstallDir, "shaders")) ? Path.Combine(CoreManager.InstallDir, "shaders") : Path.Combine(CoreManager.AppDir, "shaders");
    public static readonly string SlangDir = Path.Combine(ShadersDir, "shaders_slang");
    public static readonly string FiltersDir = Path.Combine(CoreManager.AppDir, "filters");

    private static readonly List<ShaderPresetItem> _cachedShaders = new();
    private static DateTime _lastShadersDirWriteTimeUtc = DateTime.MinValue;
    private static int _lastShadersCount = 0;
    private static readonly object _shadersLock = new();

    static ShaderManager()
    {
        try
        {
            if (!Directory.Exists(ShadersDir)) Directory.CreateDirectory(ShadersDir);
            if (!Directory.Exists(SlangDir)) Directory.CreateDirectory(SlangDir);
            if (!Directory.Exists(FiltersDir)) Directory.CreateDirectory(FiltersDir);
        }
        catch { }
    }

    public static List<ShaderPresetItem> GetAllShaders(bool forceRefresh = false)
    {
        lock (_shadersLock)
        {
            if (!forceRefresh && Directory.Exists(ShadersDir))
            {
                try
                {
                    DateTime currentWrite = Directory.GetLastWriteTimeUtc(ShadersDir);
                    if (currentWrite == _lastShadersDirWriteTimeUtc && _cachedShaders.Count > 0)
                    {
                        RefreshActiveState();
                        return new List<ShaderPresetItem>(_cachedShaders);
                    }
                }
                catch { }
            }

            _cachedShaders.Clear();

            // 1. Первый обязательный элемент: Без фильтра (Оригинал)
            var nonePreset = new ShaderPresetItem
            {
                Name = "Без фильтра",
                Category = "0. Оригинал (Без фильтра)",
                CategoryKey = "NONE",
                Description = "Оригинальное изображение пиксель-в-пиксель без шейдеров и размытия.",
                RelativePath = "none",
                PassesCount = 0,
                IconPathData = "M12 2A10 10 0 1 0 22 12A10 10 0 0 0 12 2Zm0 18a8 8 0 1 1 8-8a8 8 0 0 1-8 8Z",
                IconColor = "#94A3B8"
            };
            _cachedShaders.Add(nonePreset);

            // 2. Встроенные эталонные пресеты STORM Studio
            var studioPresets = new List<ShaderPresetItem>
            {
                new ShaderPresetItem
                {
                    Name = "CRT Royale (3D Phosphor)",
                    Category = "1. Студийные ЭЛТ-пресеты",
                    CategoryKey = "CRT",
                    Description = "Эмуляция люминофорных триад, апертурной решётки и сканлиний.",
                    RelativePath = "shaders/crt-royale.slangp",
                    PassesCount = 12,
                    IconPathData = "M21 3H3c-1.1 0-2 .9-2 2v12c0 1.1.9 2 2 2h5v2h8v-2h5c1.1 0 1.99-.9 1.99-2L23 5c0-1.1-.9-2-2-2zm0 14H3V5h18v12z",
                    IconColor = "#38BDF8"
                },
                new ShaderPresetItem
                {
                    Name = "CRT Geom (Curved Trinitron)",
                    Category = "1. Студийные ЭЛТ-пресеты",
                    CategoryKey = "CRT",
                    Description = "Изогнутый кинескоп Trinitron с бочкообразной геометрией и тёплой гаммой.",
                    RelativePath = "shaders/crt-geom.slangp",
                    PassesCount = 8,
                    IconPathData = "M21 3H3c-1.1 0-2 .9-2 2v12c0 1.1.9 2 2 2h5v2h8v-2h5c1.1 0 1.99-.9 1.99-2L23 5c0-1.1-.9-2-2-2zm0 14H3V5h18v12z",
                    IconColor = "#818CF8"
                },
                new ShaderPresetItem
                {
                    Name = "CRT Lottes (Arcade Bloom)",
                    Category = "1. Студийные ЭЛТ-пресеты",
                    CategoryKey = "CRT",
                    Description = "Классический аркадный монитор с точечной маской и мягким свечением.",
                    RelativePath = "shaders/crt-lottes.slangp",
                    PassesCount = 6,
                    IconPathData = "M12 2a10 10 0 1 0 10 10A10 10 0 0 0 12 2zm1 14.93V17a1 1 0 0 1-2 0v-.07A8 8 0 0 1 4.07 11H4a1 1 0 0 1 0-2h.07A8 8 0 0 1 11 4.07V4a1 1 0 0 1 2 0v.07A8 8 0 0 1 19.93 11H20a1 1 0 0 1 0 2h-.07A8 8 0 0 1 13 16.93z",
                    IconColor = "#EC4899"
                },
                new ShaderPresetItem
                {
                    Name = "Scanlines (Subtle 240p)",
                    Category = "1. Студийные ЭЛТ-пресеты",
                    CategoryKey = "RETRO",
                    Description = "Мягкие затемнённые строки 240p для высокой чёткости без артефактов.",
                    RelativePath = "shaders/scanlines-subtle.slangp",
                    PassesCount = 2,
                    IconPathData = "M3 17.25V21h3.75L17.81 9.94l-3.75-3.75L3 17.25zM20.71 7.04c.39-.39.39-1.02 0-1.41l-2.34-2.34a.9959.9959 0 0 0-1.41 0l-1.83 1.83 3.75 3.75 1.83-1.83z",
                    IconColor = "#A78BFA"
                },
                new ShaderPresetItem
                {
                    Name = "LCD Grid (Game Boy / GBA)",
                    Category = "2. Портативные ЖК-матрицы",
                    CategoryKey = "LCD",
                    Description = "Аутентичная субпиксельная сетка портативных консолей с подсветкой.",
                    RelativePath = "shaders/lcd-grid.slangp",
                    PassesCount = 3,
                    IconPathData = "M17 1.01L7 1c-1.1 0-2 .9-2 2v18c0 1.1.9 2 2 2h10c1.1 0 2-.9 2-2V3c0-1.1-.9-1.99-2-1.99zM17 19H7V5h10v14z",
                    IconColor = "#10B981"
                },
                new ShaderPresetItem
                {
                    Name = "AMD FSR 3.1 (Native AA 100%)",
                    Category = "3. Сглаживание и апскейл",
                    CategoryKey = "UPSCALE",
                    Description = "Нативное сглаживание AMD FSR 3.1 (100% разрешение) с Reactive Mask и нейтральным RCAS.",
                    RelativePath = "shaders/fsr31-native-aa.slangp",
                    PassesCount = 2,
                    IconPathData = "M12 2l3.09 6.26L22 9.27l-5 4.87 1.18 6.88L12 17.77l-6.18 3.25L7 14.14 2 9.27l6.91-1.01L12 2z",
                    IconColor = "#22D3EE"
                },
                new ShaderPresetItem
                {
                    Name = "AMD FSR 3.1 (Super Quality 80%)",
                    Category = "3. Сглаживание и апскейл",
                    CategoryKey = "UPSCALE",
                    Description = "Временное масштабирование AMD FSR 3.1 с Reactive Mask (80%, по умолчанию) и нейтральным RCAS.",
                    RelativePath = "shaders/fsr31-super-quality.slangp",
                    PassesCount = 2,
                    IconPathData = "M12 2l3.09 6.26L22 9.27l-5 4.87 1.18 6.88L12 17.77l-6.18 3.25L7 14.14 2 9.27l6.91-1.01L12 2z",
                    IconColor = "#22D3EE"
                },
                new ShaderPresetItem
                {
                    Name = "AMD FSR 3.1 (Quality 67%)",
                    Category = "3. Сглаживание и апскейл",
                    CategoryKey = "UPSCALE",
                    Description = "Качественный апскейл AMD FSR 3.1 (67% входного масштаба) с четкой реконструкцией граней.",
                    RelativePath = "shaders/fsr31-quality.slangp",
                    PassesCount = 2,
                    IconPathData = "M12 2l3.09 6.26L22 9.27l-5 4.87 1.18 6.88L12 17.77l-6.18 3.25L7 14.14 2 9.27l6.91-1.01L12 2z",
                    IconColor = "#22D3EE"
                },
                new ShaderPresetItem
                {
                    Name = "AMD FSR 3.1 (Balanced 59%)",
                    Category = "3. Сглаживание и апскейл",
                    CategoryKey = "UPSCALE",
                    Description = "Сбалансированный апскейл AMD FSR 3.1 (59% масштаба) для оптимального FPS и четкости.",
                    RelativePath = "shaders/fsr31-balanced.slangp",
                    PassesCount = 2,
                    IconPathData = "M12 2l3.09 6.26L22 9.27l-5 4.87 1.18 6.88L12 17.77l-6.18 3.25L7 14.14 2 9.27l6.91-1.01L12 2z",
                    IconColor = "#22D3EE"
                },
                new ShaderPresetItem
                {
                    Name = "AMD FSR 3.1 (Performance 50%)",
                    Category = "3. Сглаживание и апскейл",
                    CategoryKey = "UPSCALE",
                    Description = "Производительный апскейл AMD FSR 3.1 (50% масштаба) для тяжелых 3D-систем.",
                    RelativePath = "shaders/fsr31-performance.slangp",
                    PassesCount = 2,
                    IconPathData = "M12 2l3.09 6.26L22 9.27l-5 4.87 1.18 6.88L12 17.77l-6.18 3.25L7 14.14 2 9.27l6.91-1.01L12 2z",
                    IconColor = "#22D3EE"
                },
                new ShaderPresetItem
                {
                    Name = "AMD FSR 3.1 (Ultra Performance 33%)",
                    Category = "3. Сглаживание и апскейл",
                    CategoryKey = "UPSCALE",
                    Description = "Максимальная производительность AMD FSR 3.1 (33% масштаба) с временной стабилизацией.",
                    RelativePath = "shaders/fsr31-ultra-performance.slangp",
                    PassesCount = 2,
                    IconPathData = "M12 2l3.09 6.26L22 9.27l-5 4.87 1.18 6.88L12 17.77l-6.18 3.25L7 14.14 2 9.27l6.91-1.01L12 2z",
                    IconColor = "#22D3EE"
                },
                new ShaderPresetItem
                {
                    Name = "xBRZ 4x (HQ Upscale)",
                    Category = "3. Сглаживание и апскейл",
                    CategoryKey = "UPSCALE",
                    Description = "Векторное сглаживание ступенчатых пикселей высокого разрешения.",
                    RelativePath = "shaders/xbrz-4x.slangp",
                    PassesCount = 4,
                    IconPathData = "M12 2l3.09 6.26L22 9.27l-5 4.87 1.18 6.88L12 17.77l-6.18 3.25L7 14.14 2 9.27l6.91-1.01L12 2z",
                    IconColor = "#FBBF24"
                },
                new ShaderPresetItem
                {
                    Name = "VHS / NTSC (Tape Glitch)",
                    Category = "4. Аналоговые эффекты",
                    CategoryKey = "RETRO",
                    Description = "Хроматическая аберрация, композитное размытие и помехи видеокассеты.",
                    RelativePath = "shaders/vhs-ntsc.slangp",
                    PassesCount = 5,
                    IconPathData = "M21 3H3c-1.1 0-2 .9-2 2v12c0 1.1.9 2 2 2h5v2h8v-2h5c1.1 0 1.99-.9 1.99-2L23 5c0-1.1-.9-2-2-2zm0 14H3V5h18v12z",
                    IconColor = "#F43F5E"
                }
            };
            _cachedShaders.AddRange(studioPresets);

            // 3. Файлы шейдеров с диска (если установлены в shaders/)
            if (Directory.Exists(ShadersDir))
            {
                try
                {
                    var files = Directory.GetFiles(ShadersDir, "*.*", SearchOption.AllDirectories)
                        .Where(f => f.EndsWith(".slangp", StringComparison.OrdinalIgnoreCase) ||
                                    f.EndsWith(".glslp", StringComparison.OrdinalIgnoreCase) ||
                                    f.EndsWith(".cgp", StringComparison.OrdinalIgnoreCase));

                    foreach (var fullPath in files)
                    {
                        string rel = Path.GetRelativePath(CoreManager.AppDir, fullPath).Replace('\\', '/');
                        string baseName = Path.GetFileNameWithoutExtension(fullPath);
                        string cleanTitle = baseName.Replace('-', ' ').Replace('_', ' ').Trim();
                        cleanTitle = char.ToUpperInvariant(cleanTitle[0]) + cleanTitle.Substring(1);

                        // Пропускаем дубли встроенных
                        if (_cachedShaders.Any(s => s.Name.Equals(cleanTitle, StringComparison.OrdinalIgnoreCase)))
                            continue;

                        int passes = 1;
                        try
                        {
                            using var sr = new StreamReader(fullPath);
                            string? line;
                            while ((line = sr.ReadLine()) != null)
                            {
                                var m = Regex.Match(line, @"^shaders\s*=\s*(\d+)");
                                if (m.Success)
                                {
                                    passes = int.Parse(m.Groups[1].Value);
                                    break;
                                }
                            }
                        }
                        catch { }

                        string relLower = rel.ToLowerInvariant();
                        string category = "Комбинированные пресеты";
                        string iconData = "M12 2A10 10 0 0 0 2 12a10 10 0 0 0 10 10 10 10 0 0 0 10-10A10 10 0 0 0 12 2z";
                        string iconColor = "#A78BFA";
                        string desc = $"Шейдерный пресет Libretro Slang/GLSL ({FormatPassCountRu(passes)}).";

                        if (relLower.Contains("/crt") || relLower.Contains("crt-"))
                        {
                            category = "CRT и ЭЛТ мониторы";
                            iconData = "M21 3H3c-1.1 0-2 .9-2 2v12c0 1.1.9 2 2 2h5v2h8v-2h5c1.1 0 1.99-.9 1.99-2L23 5c0-1.1-.9-2-2-2zm0 14H3V5h18v12z";
                            iconColor = "#38BDF8";
                            desc = $"Эмуляция ЭЛТ-кинескопа, люминофорных триад, апертурной решётки и сканлиний ({FormatPassCountRu(passes)}).";
                        }
                        else if (relLower.Contains("/anti-aliasing") || relLower.Contains("smaa") || relLower.Contains("fxaa"))
                        {
                            category = "Сглаживание (AA / FXAA / SMAA)";
                            iconData = "M7 2v11h3v9l7-12h-4l4-8z";
                            iconColor = "#10B981";
                            desc = $"Морфологическое и субпиксельное сглаживание зубчатых краёв полигонов ({FormatPassCountRu(passes)}).";
                        }
                        else if (relLower.Contains("/interpolation") || relLower.Contains("/scale") || relLower.Contains("xbr") || relLower.Contains("hq") || relLower.Contains("fsr"))
                        {
                            category = "Апскейл и интерполяция";
                            iconData = "M12 2l3.09 6.26L22 9.27l-5 4.87 1.18 6.88L12 17.77l-6.18 3.25L7 14.14 2 9.27l6.91-1.01L12 2z";
                            iconColor = "#FBBF24";
                            desc = $"Апскейлер сверхвысокого разрешения: xBRZ, ScaleFX, Bicubic и FSR ({FormatPassCountRu(passes)}).";
                        }
                        else if (relLower.Contains("/blurs") || relLower.Contains("blur") || relLower.Contains("bloom"))
                        {
                            category = "Размытие и свечение (Bloom / Blur)";
                            iconData = "M12 2a10 10 0 1 0 10 10A10 10 0 0 0 12 2zm1 14.93V17a1 1 0 0 1-2 0v-.07A8 8 0 0 1 4.07 11H4a1 1 0 0 1 0-2h.07A8 8 0 0 1 11 4.07V4a1 1 0 0 1 2 0v.07A8 8 0 0 1 19.93 11H20a1 1 0 0 1 0 2h-.07A8 8 0 0 1 13 16.93z";
                            iconColor = "#EC4899";
                            desc = $"Кинематографичное свечение Kawase Bloom, мягкое размытие и светорассеяние ({FormatPassCountRu(passes)}).";
                        }
                        else if (relLower.Contains("/sharpen") || relLower.Contains("cas") || relLower.Contains("adaptive-sharpen"))
                        {
                            category = "Резкость и чёткость (Sharpen / CAS)";
                            iconData = "M3 17.25V21h3.75L17.81 9.94l-3.75-3.75L3 17.25zM20.71 7.04c.39-.39.39-1.02 0-1.41l-2.34-2.34a.9959.9959 0 0 0-1.41 0l-1.83 1.83 3.75 3.75 1.83-1.83z";
                            iconColor = "#34D399";
                            desc = $"Контрастно-адаптивное повышение резкости AMD CAS и Adaptive Sharpen ({FormatPassCountRu(passes)}).";
                        }
                        else if (relLower.Contains("/handheld") || relLower.Contains("/ntsc") || relLower.Contains("/vhs") || relLower.Contains("/border"))
                        {
                            category = "Портативные и ретро (LCD / NTSC / VHS)";
                            iconData = "M17 1.01L7 1c-1.1 0-2 .9-2 2v18c0 1.1.9 2 2 2h10c1.1 0 2-.9 2-2V3c0-1.1-.9-1.99-2-1.99zM17 19H7V5h10v14z";
                            iconColor = "#8B5CF6";
                            desc = $"Аутентичные ЖК-матрицы Game Boy, GBA, NDS, PSP и аналоговые помехи NTSC/VHS ({FormatPassCountRu(passes)}).";
                        }

                        _cachedShaders.Add(new ShaderPresetItem
                        {
                            Name = cleanTitle,
                            Category = category,
                            CategoryKey = DetermineCanonicalCategoryKey(rel, category),
                            Description = desc,
                            RelativePath = rel,
                            PassesCount = passes,
                            IconPathData = iconData,
                            IconColor = iconColor
                        });
                    }
                }
                catch { }
            }

            try
            {
                if (Directory.Exists(ShadersDir))
                {
                    _lastShadersDirWriteTimeUtc = Directory.GetLastWriteTimeUtc(ShadersDir);
                    _lastShadersCount = _cachedShaders.Count;
                }
            }
            catch { }

            RefreshActiveState();

            // Первый элемент строго "Без фильтра", далее по категориям
            return _cachedShaders.OrderBy(s => s.RelativePath == "none" ? 0 : 1)
                                 .ThenBy(s => s.Category)
                                 .ThenBy(s => s.Name)
                                 .ToList();
        }
    }

    public static string DetermineCanonicalCategoryKey(string relativePath, string category)
    {
        if (string.Equals(relativePath, "none", StringComparison.OrdinalIgnoreCase)) return "NONE";
        string s = (relativePath + " " + category).ToLowerInvariant();
        if (s.Contains("crt") || s.Contains("trinitron") || s.Contains("lottes") || s.Contains("phosphor") ||
            s.Contains("scanline") || s.Contains("royale") || s.Contains("geom") || s.Contains("easymode") || s.Contains("aperture"))
            return "CRT";
        if (s.Contains("lcd") || s.Contains("gameboy") || s.Contains("gba") || s.Contains("handheld") ||
            s.Contains("nds") || s.Contains("grid") || s.Contains("pixel") || s.Contains("dmg"))
            return "LCD";
        if (s.Contains("upscale") || s.Contains("xbr") || s.Contains("scalefx") || s.Contains("fsr") ||
            s.Contains("super-xbr") || s.Contains("bicubic") || s.Contains("hq") || s.Contains("scale"))
            return "UPSCALE";
        if (s.Contains("aa") || s.Contains("anti-aliasing") || s.Contains("smaa") || s.Contains("fxaa") || s.Contains("edge"))
            return "AA";
        if (s.Contains("bloom") || s.Contains("blur") || s.Contains("glow") || s.Contains("diffuse") || s.Contains("kawase"))
            return "BLOOM";
        if (s.Contains("color") || s.Contains("palette") || s.Contains("gamma") || s.Contains("tonemap") ||
            s.Contains("vibrant") || s.Contains("mono") || s.Contains("grade") || s.Contains("temperature"))
            return "COLOR";
        if (s.Contains("retro") || s.Contains("vhs") || s.Contains("ntsc") || s.Contains("composite") ||
            s.Contains("analog") || s.Contains("tape") || s.Contains("glitch") || s.Contains("rf") || s.Contains("s-video"))
            return "RETRO";
        return "CRT";
    }

    public static ImageSource RenderPreviewBitmapForPreset(ShaderPresetItem item, bool bypass = false)
    {
        if (bypass || item == null || string.Equals(item.RelativePath, "none", StringComparison.OrdinalIgnoreCase))
        {
            return LiveVisualEffectsEngine.RenderShaderPreviewBitmap("none", 360, 210);
        }

        string presetId = Path.GetFileNameWithoutExtension(item.RelativePath);
        return LiveVisualEffectsEngine.RenderShaderPreviewBitmap(presetId, 360, 210);
    }

    public static ImageSource RenderPreviewBitmapForPreset(ShaderItem item, bool bypass = false) =>
        RenderPreviewBitmapForPreset((ShaderPresetItem)item, bypass);

    public static void DisableAllShaders()
    {
        DisableShaders();
    }

    public static void InvalidateCache()
    {
        lock (_shadersLock)
        {
            _cachedShaders.Clear();
            _lastShadersDirWriteTimeUtc = DateTime.MinValue;
        }
    }


    public static int ResolveFsr31Tier(string? nameOrPath)
    {
        if (string.IsNullOrWhiteSpace(nameOrPath)) return 1;
        string s = nameOrPath.ToLowerInvariant();
        if (s.Contains("native")) return 0;
        if (s.Contains("ultra")) return 5;
        if (s.Contains("super")) return 1;
        if (s.Contains("quality")) return 2;
        if (s.Contains("balanced")) return 3;
        if (s.Contains("perf")) return 4;
        return 1;
    }

    public static bool IsMegaBezelShaderPath(string? pathOrName)
    {
        if (string.IsNullOrWhiteSpace(pathOrName)) return false;
        string s = pathOrName.ToLowerInvariant();
        return s.Contains("mega_bezel") || s.Contains("megabezel") || s.Contains("duimon");
    }

    public static void ApplyShader(ShaderItem item) => ApplyShader((ShaderPresetItem)item);

    private static void RefreshActiveState()
    {
        string activeShader = RetroArchConfigManager.GetString("video_shader_dir", "");
        bool isEnabled = RetroArchConfigManager.GetBool("video_shader_enable", true);

        bool anyActive = false;
        foreach (var item in _cachedShaders)
        {
            if (item.RelativePath == "none") continue;

            item.IsActive = isEnabled && !string.IsNullOrEmpty(activeShader) &&
                            (activeShader.Contains(Path.GetFileName(item.RelativePath), StringComparison.OrdinalIgnoreCase) ||
                             activeShader.Contains(LiveVisualEffectsEngine.NormalizeShaderId(item.RelativePath), StringComparison.OrdinalIgnoreCase));

            if (item.IsActive) anyActive = true;
        }

        var noneItem = _cachedShaders.FirstOrDefault(s => s.RelativePath == "none");
        if (noneItem != null)
        {
            noneItem.IsActive = !isEnabled || string.IsNullOrEmpty(activeShader) || !anyActive || activeShader.Equals("none", StringComparison.OrdinalIgnoreCase);
        }
    }

    public static void ApplyShader(ShaderPresetItem item)
    {
        if (item.RelativePath == "none" || string.IsNullOrWhiteSpace(item.RelativePath))
        {
            DisableShaders();
            return;
        }

        RetroArchConfigManager.SetBool("video_shader_enable", true);
        string fullPath = item.RelativePath.StartsWith("shaders/", StringComparison.OrdinalIgnoreCase)
            ? Path.Combine(CoreManager.AppDir, item.RelativePath)
            : Path.Combine(CoreManager.AppDir, item.RelativePath);
        RetroArchConfigManager.SetString("video_shader_dir", fullPath);
        if (IsMegaBezelShaderPath(item.RelativePath) || IsMegaBezelShaderPath(item.Name))
        {
            BezelManager.DisableOverlayOnly();
            SettingsManager.Current.ActiveMegaBezelSlangp = fullPath;
            SettingsManager.Current.Custom3dSkinEnabled = false;
            SettingsManager.Current.ActiveConsoleSkin = "none";
            SettingsManager.Save();
        }
        else if (item.RelativePath.Contains("fsr31", StringComparison.OrdinalIgnoreCase) || item.Name.Contains("FSR", StringComparison.OrdinalIgnoreCase))
        {
            SettingsManager.Current.Fsr31QualityTier = ResolveFsr31Tier(item.RelativePath + " " + item.Name);
            SettingsManager.Save();
        }
        RetroArchConfigManager.Save();

        foreach (var s in _cachedShaders)
        {
            s.IsActive = (s == item);
        }
    }

    public static void DisableShaders()
    {
        RetroArchConfigManager.SetBool("video_shader_enable", false);
        RetroArchConfigManager.SetString("video_shader_dir", "none");
        RetroArchConfigManager.Save();

        foreach (var s in _cachedShaders)
        {
            s.IsActive = (s.RelativePath == "none");
        }
    }

    public static async Task<bool> DownloadAllShadersPackageAsync(IProgress<(double percent, string status)>? progress = null)
    {
        string url = "https://buildbot.libretro.com/assets/frontend/shaders_slang.zip";
        string zipPath = Path.Combine(CoreManager.DownloadsDir, "shaders_slang.zip");

        try
        {
            using var http = new HttpClient();
            http.Timeout = TimeSpan.FromMinutes(5);

            progress?.Report((5, "Подключение к Libretro CDN..."));

            using var response = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
            if (!response.IsSuccessStatusCode)
            {
                progress?.Report((0, $"Ошибка HTTP {response.StatusCode}"));
                return false;
            }

            long totalBytes = response.Content.Headers.ContentLength ?? -1;
            using var contentStream = await response.Content.ReadAsStreamAsync();
            using var fileStream = new FileStream(zipPath, FileMode.Create, FileAccess.Write, FileShare.None);

            byte[] buffer = new byte[81920];
            long totalRead = 0;
            int bytesRead;

            while ((bytesRead = await contentStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
            {
                await fileStream.WriteAsync(buffer, 0, bytesRead);
                totalRead += bytesRead;

                if (totalBytes > 0)
                {
                    double pct = (double)totalRead / totalBytes * 75.0;
                    progress?.Report((pct, $"Загрузка {totalRead / 1024 / 1024} МБ из {totalBytes / 1024 / 1024} МБ..."));
                }
            }

            fileStream.Close();
            progress?.Report((80, "Распаковка шейдеров Slang..."));

            await Task.Run(() =>
            {
                using var archive = ZipFile.OpenRead(zipPath);
                archive.ExtractToDirectory(ShadersDir, overwriteFiles: true);
            });

            try { File.Delete(zipPath); } catch { }

            progress?.Report((100, "Все 450+ шейдеров успешно установлены!"));
            return true;
        }
        catch (Exception ex)
        {
            progress?.Report((0, $"Сбой: {ex.Message}"));
            return false;
        }
    }

    private static string FormatPassCountRu(int n)
    {
        int mod100 = Math.Abs(n) % 100;
        int mod10 = mod100 % 10;
        if (mod100 >= 11 && mod100 <= 19) return $"{n} проходов";
        if (mod10 == 1) return $"{n} проход";
        if (mod10 >= 2 && mod10 <= 4) return $"{n} прохода";
        return $"{n} проходов";
    }
}
