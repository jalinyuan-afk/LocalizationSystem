using UnityEngine;
using System.Collections.Generic;

namespace LocalizationSystem
{
    /// <summary>
    /// 资源加载器类型
    /// </summary>
    public enum ResourceLoaderType
    {
        [InspectorName("Resources (简单易用，适合小项目)")]
        Resources = 0,
        [InspectorName("Addressables (推荐，支持热更新)")]
        Addressables = 1,
    }

    /// <summary>
    /// 本地化配置管理
    /// </summary>
    [CreateAssetMenu(fileName = "LocalizationConfig", menuName = "LocalizationSystem/Config")]
    public class LocalizationConfig : ScriptableObject
    {
        private static LocalizationConfig instance;
        private static ILocalizationResourceLoader resourceLoader;

        [SerializeField]
        [Tooltip("可用语言列表（语言索引）")]
        private List<int> m_AvailableLanguages = new List<int> { 0, 1, 2 }; // 默认：简中、繁中、英文

        [SerializeField]
        [Tooltip("本地化文件夹路径（相对于Resources）")]
        private string m_LocalizationFolder = "Localization/";

        [SerializeField]
        [Tooltip("静态文本表格路径（Runtime-Use）")]
        private string m_RuntimeTablePath = "";

        [SerializeField]
        [Tooltip("动态文本表格路径（Preview）")]
        private string m_PreviewTablePath = "";

        [SerializeField]
        [Tooltip("JSON文件相对Resources的路径（不含扩展名）；留空则使用 LocalizationFolder + \"TextLocalization\"")]
        private string m_TextJsonRelativePath = "";

        [Header("资源加载配置")]
        [SerializeField]
        [Tooltip("资源加载器类型\n- Resources: 简单易用，适合小项目和本地化文本\n- Addressables: 支持热更新，适合大型项目")]
        private ResourceLoaderType m_LoaderType = ResourceLoaderType.Resources;

        /// <summary>
        /// 获取配置实例
        /// </summary>
        private static LocalizationConfig Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = Resources.Load<LocalizationConfig>("LocalizationConfig");
                    if (instance == null)
                    {
                        Debug.LogWarning("LocalizationSystem: Config not found! Creating default config.");
                        instance = CreateInstance<LocalizationConfig>();
                    }
                }
                return instance;
            }
        }

        /// <summary>
        /// 可用语言列表
        /// </summary>
        public static List<int> AvailableLanguages
        {
            get { return Instance.m_AvailableLanguages; }
        }

        /// <summary>
        /// 本地化文件夹路径
        /// </summary>
        public static string LocalizationFolder
        {
            get { return Instance.m_LocalizationFolder; }
#if UNITY_EDITOR
            set
            {
                Instance.m_LocalizationFolder = value;
                UnityEditor.EditorUtility.SetDirty(Instance);
                UnityEditor.AssetDatabase.SaveAssets();
            }
#endif
        }

        /// <summary>
        /// 静态文本表格路径
        /// </summary>
        public static string RuntimeTablePath
        {
            get { return Instance.m_RuntimeTablePath; }
#if UNITY_EDITOR
            set
            {
                Instance.m_RuntimeTablePath = value;
                UnityEditor.EditorUtility.SetDirty(Instance);
                UnityEditor.AssetDatabase.SaveAssets();
            }
#endif
        }

        /// <summary>
        /// 动态文本表格路径
        /// </summary>
        public static string PreviewTablePath
        {
            get { return Instance.m_PreviewTablePath; }
#if UNITY_EDITOR
            set
            {
                Instance.m_PreviewTablePath = value;
                UnityEditor.EditorUtility.SetDirty(Instance);
                UnityEditor.AssetDatabase.SaveAssets();
            }
#endif
        }

        /// <summary>
        /// JSON文件路径（相对于Resources，不含扩展名）
        /// </summary>
        public static string TextLocalizationJsonPath
        {
            get
            {
                if (!string.IsNullOrEmpty(Instance.m_TextJsonRelativePath))
                    return Instance.m_TextJsonRelativePath;
                return LocalizationFolder + "TextLocalization";
            }
#if UNITY_EDITOR
            set
            {
                Instance.m_TextJsonRelativePath = value;
                UnityEditor.EditorUtility.SetDirty(Instance);
                UnityEditor.AssetDatabase.SaveAssets();
            }
#endif
        }

        /// <summary>
        /// 语言数量
        /// </summary>
        public static int LanguageCount
        {
            get { return 16; } // 总共16种语言
        }

        /// <summary>
        /// 资源加载器类型
        /// </summary>
        public static ResourceLoaderType LoaderType
        {
            get { return Instance.m_LoaderType; }
#if UNITY_EDITOR
            set
            {
                Instance.m_LoaderType = value;
                resourceLoader = null; // 重置加载器实例
                UnityEditor.EditorUtility.SetDirty(Instance);
                UnityEditor.AssetDatabase.SaveAssets();
            }
#endif
        }

        /// <summary>
        /// 获取资源加载器实例（单例）
        /// </summary>
        public static ILocalizationResourceLoader ResourceLoader
        {
            get
            {
                if (resourceLoader == null)
                {
                    switch (Instance.m_LoaderType)
                    {
                        case ResourceLoaderType.Resources:
                            resourceLoader = new ResourcesLocalizationLoader();
                            break;
                        case ResourceLoaderType.Addressables:
                            resourceLoader = new AddressablesLocalizationLoader();
                            break;
                        default:
                            Debug.LogWarning($"未知的加载器类型: {Instance.m_LoaderType}，使用默认 Resources 加载器");
                            resourceLoader = new ResourcesLocalizationLoader();
                            break;
                    }
                    Debug.Log($"<color=cyan>本地化系统使用加载器: {resourceLoader.LoaderName}</color>");
                }
                return resourceLoader;
            }
        }
    }
}
