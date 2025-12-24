using System;
using UnityEngine;
using UnityEngine.UI;

namespace LocalizationSystem
{
    /// <summary>
    /// 支持本地化的Text组件
    /// </summary>
    [AddComponentMenu("UI/Localization/UXText")]
    public class UXText : Text, ILocalizationText
    {
        [SerializeField]
        private LocalizationHelper.TextLocalizationType m_localizationType = LocalizationHelper.TextLocalizationType.RuntimeUse;
        public LocalizationHelper.TextLocalizationType localizationType
        {
            get { return m_localizationType; }
            set { m_localizationType = value; }
        }

        [SerializeField]
        private bool m_ignoreLocalization = true;
        public bool ignoreLocalization
        {
            get { return m_ignoreLocalization; }
            set { m_ignoreLocalization = value; }
        }

        /// <summary>
        /// 本地化ID（静态文本用，自动生成）
        /// </summary>
        [SerializeField]
        private string m_localizationID = "";
        public string localizationID
        {
            get { return m_localizationID; }
        }

        /// <summary>
        /// 预览ID（动态文本用，手动填写）
        /// </summary>
        [SerializeField]
        private string m_previewID = "";
        public string previewID
        {
            get { return m_previewID; }
            set
            {
                if (m_previewID != value)
                {
                    m_previewID = value;
                    ChangeLanguage(LocalizationHelper.GetLanguage());
                }
            }
        }

        private static readonly string NEED_REPLACE = "UNFILLED TEXT";
        private static LocalizationTextRow[] lines;
        private static bool loaded = false;
        private int originLength;
        private bool textBeModified = false;

        public override string text
        {
            get { return base.text; }
            set
            {
                textBeModified = true;
                base.text = value;
            }
        }

        protected override void Awake()
        {
            // 清除预览文本
#if !UNITY_EDITOR
            if (localizationType == LocalizationHelper.TextLocalizationType.Preview && !textBeModified)
            {
                base.text = "";
            }
#endif
            base.Awake();
        }

        protected override void Start()
        {
            base.Start();
            if (!Application.isPlaying) return;

            originLength = text.Length;

            // 只加载一次数据
            if (!loaded)
            {
                loaded = true;
                lines = LocalizationHelper.ReadFromJSON();
            }

            ChangeLanguage(LocalizationHelper.GetLanguage());
        }

        /// <summary>
        /// 切换语言
        /// </summary>
        public void ChangeLanguage(LocalizationHelper.LanguageType language)
        {
            // 无文字模式
            if (language == LocalizationHelper.LanguageType.NoWord && !ignoreLocalization)
            {
                text = "";
                for (int i = 0; i < originLength; i++)
                {
                    text += '□';
                }
                return;
            }

            // 选择使用哪个ID
            string id = localizationType == LocalizationHelper.TextLocalizationType.RuntimeUse
                ? localizationID
                : m_previewID;

            // 显示Key模式
            if (language == LocalizationHelper.LanguageType.ShowKey && !ignoreLocalization)
            {
                text = id;
                return;
            }

            // 正常本地化模式
            if (language >= 0 && id != "" && !ignoreLocalization)
            {
                text = "";
                if (lines != null)
                {
                    foreach (LocalizationTextRow line in lines)
                    {
                        if (line.key == id)
                        {
                            text = line.translates[(int)language];
                            break;
                        }
                    }
                }

                if (text == "")
                {
                    text = NEED_REPLACE;
                }
            }
        }

#if UNITY_EDITOR
        /// <summary>
        /// 编辑器：设置本地化ID
        /// </summary>
        public void SetLocalizationID(string id)
        {
            m_localizationID = id;
        }

        /// <summary>
        /// 编辑器：获取或生成本地化ID
        /// </summary>
        public string GetOrCreateLocalizationID()
        {
            if (string.IsNullOrEmpty(m_localizationID))
            {
                m_localizationID = System.Guid.NewGuid().ToString().Substring(0, 8);
            }
            return m_localizationID;
        }
#endif
    }
}
