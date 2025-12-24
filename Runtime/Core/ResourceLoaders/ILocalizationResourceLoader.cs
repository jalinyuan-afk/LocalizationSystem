using UnityEngine;

namespace LocalizationSystem
{
    /// <summary>
    /// 本地化资源加载器接口
    /// 用于抽象资源加载方式，支持多种加载策略（Resources、Addressables等）
    /// </summary>
    public interface ILocalizationResourceLoader
    {
        /// <summary>
        /// 加载本地化JSON文本资源
        /// </summary>
        /// <param name="path">资源路径（不含扩展名）</param>
        /// <returns>JSON文本内容</returns>
        string LoadLocalizationJson(string path);

        /// <summary>
        /// 异步加载本地化JSON文本资源（可选实现）
        /// </summary>
        /// <param name="path">资源路径（不含扩展名）</param>
        /// <param name="onComplete">加载完成回调</param>
        void LoadLocalizationJsonAsync(string path, System.Action<string> onComplete);

        /// <summary>
        /// 加载器名称（用于调试和日志）
        /// </summary>
        string LoaderName { get; }
    }
}
