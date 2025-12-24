using UnityEngine;
using System;
using System.Linq;
using System.Collections.Generic;

namespace LocalizationSystem
{
    /// <summary>
    /// 本地化基础接口
    /// </summary>
    public interface ILocalization
    {
        bool ignoreLocalization { get; }
        Transform transform { get; }
        void ChangeLanguage(LocalizationHelper.LanguageType language);
    }

    /// <summary>
    /// 本地化文本接口
    /// </summary>
    public interface ILocalizationText : ILocalization
    {
        string localizationID { get; }
        string text { get; }
        LocalizationHelper.TextLocalizationType localizationType { get; }
    }

    /// <summary>
    /// 本地化数据行结构
    /// </summary>
    [Serializable]
    public class LocalizationTextRow
    {
        public string key;
        public string[] translates;
    }

    /// <summary>
    /// 本地化管理核心类
    /// </summary>
    public class LocalizationHelper
    {
        /// <summary>
        /// 游戏内设置的全局语言
        /// </summary>
        private static LanguageType globalLanguage = LanguageType.None;

        /// <summary>
        /// 编辑器预览语言
        /// </summary>
        private static LanguageType previewLanguage = LanguageType.None;

        /// <summary>
        /// 语言类型枚举
        /// </summary>
        public enum LanguageType
        {
            ShowKey = -3,              // 调试：显示Key
            NoWord = -2,               // 调试：无文字模式
            None = -1,                 // 无
            Chinese_Simplified = 0,    // 简体中文
            Chinese_Traditional = 1,   // 繁体中文
            English = 2,               // 英文
            Japanese = 3,              // 日语
            Korean = 4,                // 韩语
            French = 5,                // 法语
            German = 6,                // 德语
            Spanish = 7,               // 西班牙语
            Russian = 8,               // 俄语
            Turkish = 9,               // 土耳其语
            Portuguese = 10,           // 葡萄牙语
            Vietnamese = 11,           // 越南语
            Thai = 12,                 // 泰语
            Arabic = 13,               // 阿拉伯语
            Italian = 14,              // 意大利语
            Indonesian = 15,           // 印尼语
        }

        /// <summary>
        /// 文本本地化类型
        /// </summary>
        public enum TextLocalizationType
        {
            [InspectorName("静态文本 (Runtime-Use)")]
            RuntimeUse = 0,    // 静态文本：直接绑定UI控件，自动提取到表格
            [InspectorName("动态文本 (Preview)")]
            Preview = 1,       // 动态文本：程序代码动态生成，手动管理key
        }

        /// <summary>
        /// 更新所有本地化组件
        /// </summary>
        private static void ChangeILocalization()
        {
#if UNITY_2020_3_OR_NEWER
            ILocalization[] allObjects = UnityEngine.Object.FindObjectsOfType<MonoBehaviour>(true)
                .OfType<ILocalization>().ToArray();
            foreach (var obj in allObjects)
            {
                obj.ChangeLanguage(GetLanguage());
            }
#else
            ILocalization[] allObjects = Resources.FindObjectsOfTypeAll<MonoBehaviour>()
                .OfType<ILocalization>().ToArray();
            foreach (var obj in allObjects)
            {
                if (obj.transform.gameObject.scene.name == UnityEngine.SceneManagement.SceneManager.GetActiveScene().name)
                {
                    obj.ChangeLanguage(GetLanguage());
                }
            }
#endif
        }

        /// <summary>
        /// 从JSON读取本地化数据
        /// </summary>
        public static LocalizationTextRow[] ReadFromJSON()
        {
            // 使用配置的资源加载器
            var loader = LocalizationConfig.ResourceLoader;
            string jsonText = loader.LoadLocalizationJson(LocalizationConfig.TextLocalizationJsonPath);

            if (string.IsNullOrEmpty(jsonText))
            {
                Debug.LogWarning($"LocalizationSystem: 无法加载本地化数据 ({loader.LoaderName}): {LocalizationConfig.TextLocalizationJsonPath}");
                return null;
            }

            return JsonUtilityEx.FromJson<LocalizationTextRow>(jsonText).ToArray();
        }

        /// <summary>
        /// 获取当前语言
        /// </summary>
        public static LanguageType GetLanguage()
        {
            return previewLanguage == LanguageType.None ? globalLanguage : previewLanguage;
        }

        /// <summary>
        /// 设置预览语言（编辑器用）
        /// </summary>
        public static void SetPreviewLanguage(LanguageType type)
        {
            previewLanguage = type;
            ChangeILocalization();
        }

        /// <summary>
        /// 设置游戏语言（运行时用）
        /// </summary>
        public static void SetLanguage(LanguageType type)
        {
            globalLanguage = type;
            ChangeILocalization();
        }

        /// <summary>
        /// 设置游戏语言（运行时用）
        /// </summary>
        public static void SetLanguage(int type)
        {
            SetLanguage((LanguageType)type);
        }

        /// <summary>
        /// 获取语言名称
        /// </summary>
        public static string GetLanguageName(LanguageType type)
        {
            switch (type)
            {
                case LanguageType.Chinese_Simplified: return "简体中文";
                case LanguageType.Chinese_Traditional: return "繁体中文";
                case LanguageType.English: return "English";
                case LanguageType.Japanese: return "日本語";
                case LanguageType.Korean: return "한국어";
                case LanguageType.French: return "Français";
                case LanguageType.German: return "Deutsch";
                case LanguageType.Spanish: return "Español";
                case LanguageType.Russian: return "Русский";
                case LanguageType.Turkish: return "Türkçe";
                case LanguageType.Portuguese: return "Português";
                case LanguageType.Vietnamese: return "Tiếng Việt";
                case LanguageType.Thai: return "ไทย";
                case LanguageType.Arabic: return "العربية";
                case LanguageType.Italian: return "Italiano";
                case LanguageType.Indonesian: return "Indonesia";
                case LanguageType.ShowKey: return "显示Key";
                case LanguageType.NoWord: return "无文字模式";
                case LanguageType.None: return "游戏内语言";
                default: return type.ToString();
            }
        }
    }
}
