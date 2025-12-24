using UnityEngine;
using LocalizationSystem;

namespace LocalizationSystem.Examples
{
    /// <summary>
    /// 语言切换器示例
    /// 将此脚本挂载到场景中，通过按钮或键盘切换语言
    /// </summary>
    public class LanguageSwitcherExample : MonoBehaviour
    {
        [Header("键盘快捷键")]
        [Tooltip("按1切换到简体中文")]
        public KeyCode chineseKey = KeyCode.Alpha1;
        [Tooltip("按2切换到英文")]
        public KeyCode englishKey = KeyCode.Alpha2;
        [Tooltip("按3切换到日语")]
        public KeyCode japaneseKey = KeyCode.Alpha3;

        [Header("调试模式")]
        [Tooltip("按K显示所有Key")]
        public KeyCode showKeyModeKey = KeyCode.K;
        [Tooltip("按N切换无文字模式")]
        public KeyCode noWordModeKey = KeyCode.N;

        private void Update()
        {
            // 语言切换
            if (Input.GetKeyDown(chineseKey))
            {
                SwitchLanguage(LocalizationHelper.LanguageType.Chinese_Simplified);
            }
            else if (Input.GetKeyDown(englishKey))
            {
                SwitchLanguage(LocalizationHelper.LanguageType.English);
            }
            else if (Input.GetKeyDown(japaneseKey))
            {
                SwitchLanguage(LocalizationHelper.LanguageType.Japanese);
            }

            // 调试模式
            if (Input.GetKeyDown(showKeyModeKey))
            {
                LocalizationHelper.SetLanguage(LocalizationHelper.LanguageType.ShowKey);
                Debug.Log("LocalizationSystem: 显示Key模式");
            }
            else if (Input.GetKeyDown(noWordModeKey))
            {
                LocalizationHelper.SetLanguage(LocalizationHelper.LanguageType.NoWord);
                Debug.Log("LocalizationSystem: 无文字模式");
            }
        }

        /// <summary>
        /// 切换语言（可以绑定到UI按钮）
        /// </summary>
        public void SwitchLanguage(LocalizationHelper.LanguageType language)
        {
            LocalizationHelper.SetLanguage(language);
            string langName = LocalizationHelper.GetLanguageName(language);
            Debug.Log($"LocalizationSystem: 切换到 {langName}");
        }

        /// <summary>
        /// 切换到简体中文
        /// </summary>
        public void SwitchToChinese()
        {
            SwitchLanguage(LocalizationHelper.LanguageType.Chinese_Simplified);
        }

        /// <summary>
        /// 切换到英文
        /// </summary>
        public void SwitchToEnglish()
        {
            SwitchLanguage(LocalizationHelper.LanguageType.English);
        }

        /// <summary>
        /// 切换到日语
        /// </summary>
        public void SwitchToJapanese()
        {
            SwitchLanguage(LocalizationHelper.LanguageType.Japanese);
        }

        /// <summary>
        /// 通过索引切换语言
        /// </summary>
        public void SwitchLanguageByIndex(int index)
        {
            LocalizationHelper.SetLanguage(index);
            string langName = LocalizationHelper.GetLanguageName((LocalizationHelper.LanguageType)index);
            Debug.Log($"LocalizationSystem: 切换到 {langName} (索引: {index})");
        }

        /// <summary>
        /// 获取当前语言
        /// </summary>
        public LocalizationHelper.LanguageType GetCurrentLanguage()
        {
            return LocalizationHelper.GetLanguage();
        }

        private void OnGUI()
        {
            // 显示当前语言
            GUI.Label(new Rect(10, 10, 300, 30),
                $"当前语言: {LocalizationHelper.GetLanguageName(GetCurrentLanguage())}");

            // 显示快捷键提示
            GUI.Label(new Rect(10, 40, 400, 30),
                $"快捷键: [{chineseKey}]简中 [{englishKey}]英文 [{japaneseKey}]日语");
            GUI.Label(new Rect(10, 70, 400, 30),
                $"调试: [{showKeyModeKey}]显示Key [{noWordModeKey}]无文字");
        }
    }
}
