using UnityEngine;

namespace LocalizationSystem
{
    /// <summary>
    /// 基于 Resources 文件夹的本地化资源加载器
    /// 
    /// 优点：
    /// - 简单易用，无需额外配置
    /// - 适合小型项目和快速原型开发
    /// - Unity 原生支持，兼容性好
    /// 
    /// 缺点：
    /// - 所有 Resources 资源会被打包到主包，增加包体积
    /// - 无法按需加载，启动时全部加载到内存
    /// - 不支持热更新
    /// - 在大型项目中会导致内存占用过高
    /// 
    /// 生产环境使用建议：
    /// ✅ 可用于小型项目（资源量 < 100MB）
    /// ✅ 可用于本地化文本（通常只有几KB到几MB）
    /// ⚠️ 不建议用于大量图片、音频等大资源
    /// ❌ 不建议用于需要热更新的项目
    /// </summary>
    public class ResourcesLocalizationLoader : ILocalizationResourceLoader
    {
        public string LoaderName => "Resources";

        /// <summary>
        /// 同步加载本地化JSON
        /// </summary>
        public string LoadLocalizationJson(string path)
        {
            // Resources.Load 只接受相对于 Resources 文件夹的路径，且不需要扩展名
            var textAsset = Resources.Load<TextAsset>(path);

            if (textAsset == null)
            {
                Debug.LogWarning($"[{LoaderName}] 未找到本地化文件: Resources/{path}.json");
                return null;
            }

            Debug.Log($"[{LoaderName}] 成功加载本地化文件: Resources/{path}.json (大小: {textAsset.text.Length / 1024f:F2} KB)");
            return textAsset.text;
        }

        /// <summary>
        /// 异步加载本地化JSON（Resources.LoadAsync）
        /// </summary>
        public void LoadLocalizationJsonAsync(string path, System.Action<string> onComplete)
        {
            var request = Resources.LoadAsync<TextAsset>(path);
            request.completed += (op) =>
            {
                var textAsset = request.asset as TextAsset;
                if (textAsset == null)
                {
                    Debug.LogWarning($"[{LoaderName}] 异步加载失败: Resources/{path}.json");
                    onComplete?.Invoke(null);
                }
                else
                {
                    Debug.Log($"[{LoaderName}] 异步加载成功: Resources/{path}.json");
                    onComplete?.Invoke(textAsset.text);
                }
            };
        }
    }
}
