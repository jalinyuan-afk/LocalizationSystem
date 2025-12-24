using UnityEngine;
#if ADDRESSABLES_ENABLED
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
#endif

namespace LocalizationSystem
{
    /// <summary>
    /// 基于 Addressables 的本地化资源加载器
    /// 
    /// 优点：
    /// - 按需加载，减少内存占用和启动时间
    /// - 支持远程资源加载和热更新
    /// - 精细的资源管理和依赖追踪
    /// - 支持资源分组和版本控制
    /// - 适合大型项目和持续运营的游戏
    /// 
    /// 缺点：
    /// - 需要额外配置 Addressables 系统
    /// - 学习曲线较陡
    /// - 首次加载需要下载资源（远程模式）
    /// - 需要处理异步加载逻辑
    /// 
    /// 生产环境使用建议：
    /// ✅✅✅ 强烈推荐用于中大型项目
    /// ✅✅✅ 推荐用于需要热更新的项目
    /// ✅ 推荐用于多语言资源较大的项目
    /// ✅ 支持 CDN 分发，降低玩家下载负担
    /// 
    /// 使用前提：
    /// 1. 安装 Addressables 包 (Package Manager > Addressables)
    /// 2. 标记本地化 JSON 为 Addressable 资源
    /// 3. 在 LocalizationConfig 中设置 LoaderType = Addressables
    /// </summary>
    public class AddressablesLocalizationLoader : ILocalizationResourceLoader
    {
        public string LoaderName => "Addressables";

        /// <summary>
        /// 同步加载本地化JSON（不推荐，Addressables 主要用于异步）
        /// </summary>
        public string LoadLocalizationJson(string path)
        {
#if ADDRESSABLES_ENABLED
            Debug.LogWarning($"[{LoaderName}] 不推荐使用同步加载，请考虑使用 LoadLocalizationJsonAsync");
            
            // 使用 WaitForCompletion 强制同步等待（可能会卡主线程）
            var handle = Addressables.LoadAssetAsync<TextAsset>(path);
            var textAsset = handle.WaitForCompletion();
            
            if (textAsset == null)
            {
                Debug.LogWarning($"[{LoaderName}] 未找到本地化文件: {path}");
                return null;
            }

            Debug.Log($"[{LoaderName}] 同步加载成功: {path} (大小: {textAsset.text.Length / 1024f:F2} KB)");
            return textAsset.text;
#else
            Debug.LogError($"[{LoaderName}] Addressables 未启用！请安装 Addressables 包并添加 ADDRESSABLES_ENABLED 宏定义");
            return null;
#endif
        }

        /// <summary>
        /// 异步加载本地化JSON（推荐方式）
        /// </summary>
        public void LoadLocalizationJsonAsync(string path, System.Action<string> onComplete)
        {
#if ADDRESSABLES_ENABLED
            var handle = Addressables.LoadAssetAsync<TextAsset>(path);
            handle.Completed += (op) =>
            {
                if (op.Status == AsyncOperationStatus.Succeeded)
                {
                    var textAsset = op.Result;
                    Debug.Log($"[{LoaderName}] 异步加载成功: {path} (大小: {textAsset.text.Length / 1024f:F2} KB)");
                    onComplete?.Invoke(textAsset.text);
                }
                else
                {
                    Debug.LogError($"[{LoaderName}] 异步加载失败: {path}\n错误: {op.OperationException}");
                    onComplete?.Invoke(null);
                }
            };
#else
            Debug.LogError($"[{LoaderName}] Addressables 未启用！请安装 Addressables 包并添加 ADDRESSABLES_ENABLED 宏定义");
            onComplete?.Invoke(null);
#endif
        }

        /// <summary>
        /// 预加载本地化资源（可选，提前下载远程资源）
        /// </summary>
        public void PreloadLocalizationJson(string path, System.Action<bool> onComplete = null)
        {
#if ADDRESSABLES_ENABLED
            var handle = Addressables.DownloadDependenciesAsync(path);
            handle.Completed += (op) =>
            {
                bool success = op.Status == AsyncOperationStatus.Succeeded;
                if (success)
                {
                    Debug.Log($"[{LoaderName}] 预加载成功: {path}");
                }
                else
                {
                    Debug.LogWarning($"[{LoaderName}] 预加载失败: {path}");
                }
                onComplete?.Invoke(success);
                Addressables.Release(handle);
            };
#else
            Debug.LogError($"[{LoaderName}] Addressables 未启用！");
            onComplete?.Invoke(false);
#endif
        }
    }
}
