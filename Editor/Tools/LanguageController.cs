using UnityEngine;
using UnityEditor;
using UnityEngine.UIElements;
using System.Collections.Generic;

namespace LocalizationSystem.Editor
{
    /// <summary>
    /// 游戏视图语言控制器
    /// </summary>
    [InitializeOnLoad]
    public class LanguageController
    {
        private static PopupField<string> languageDropdown;

        static LanguageController()
        {
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode)
            {
                ShowLanguageSelector();
            }
            else if (state == PlayModeStateChange.ExitingPlayMode)
            {
                HideLanguageSelector();
            }
        }

        private static void ShowLanguageSelector()
        {
            if (languageDropdown == null)
            {
                List<string> choices = new List<string>();
                choices.Add("显示Key");
                choices.Add("无文字模式");
                choices.Add("游戏内语言");

                foreach (int i in LocalizationConfig.AvailableLanguages)
                {
                    choices.Add(LocalizationHelper.GetLanguageName((LocalizationHelper.LanguageType)i));
                }

                languageDropdown = new PopupField<string>(choices, 2);
                languageDropdown.style.position = Position.Absolute;
                languageDropdown.style.top = 20;
                languageDropdown.style.right = 0;
                languageDropdown.style.width = 150;
                languageDropdown.style.marginRight = 5;
                languageDropdown.index = 2;

                languageDropdown.RegisterValueChangedCallback(OnLanguageChanged);
            }

            // 添加到所有Game视图
            var gameViews = GetGameViews();
            foreach (EditorWindow gameView in gameViews)
            {
                if (!gameView.rootVisualElement.Contains(languageDropdown))
                {
                    gameView.rootVisualElement.Add(languageDropdown);
                }
            }
        }

        private static void HideLanguageSelector()
        {
            if (languageDropdown == null) return;

            var gameViews = GetGameViews();
            foreach (EditorWindow gameView in gameViews)
            {
                if (gameView.rootVisualElement.Contains(languageDropdown))
                {
                    gameView.rootVisualElement.Remove(languageDropdown);
                }
            }
        }

        private static void OnLanguageChanged(ChangeEvent<string> evt)
        {
            List<string> choices = new List<string> { "显示Key", "无文字模式", "游戏内语言" };
            foreach (int i in LocalizationConfig.AvailableLanguages)
            {
                choices.Add(LocalizationHelper.GetLanguageName((LocalizationHelper.LanguageType)i));
            }

            if (evt.newValue == choices[0])
            {
                LocalizationHelper.SetPreviewLanguage(LocalizationHelper.LanguageType.ShowKey);
                return;
            }

            if (evt.newValue == choices[1])
            {
                LocalizationHelper.SetPreviewLanguage(LocalizationHelper.LanguageType.NoWord);
                return;
            }

            if (evt.newValue == choices[2])
            {
                LocalizationHelper.SetPreviewLanguage(LocalizationHelper.LanguageType.None);
                return;
            }

            foreach (int i in LocalizationConfig.AvailableLanguages)
            {
                if (evt.newValue == LocalizationHelper.GetLanguageName((LocalizationHelper.LanguageType)i))
                {
                    LocalizationHelper.SetPreviewLanguage((LocalizationHelper.LanguageType)i);
                    break;
                }
            }
        }

        private static List<EditorWindow> GetGameViews()
        {
            List<EditorWindow> gameViews = new List<EditorWindow>();
            var allWindows = Resources.FindObjectsOfTypeAll<EditorWindow>();

            foreach (var window in allWindows)
            {
                if (window.GetType().Name == "GameView")
                {
                    gameViews.Add(window);
                }
            }

            return gameViews;
        }
    }
}
