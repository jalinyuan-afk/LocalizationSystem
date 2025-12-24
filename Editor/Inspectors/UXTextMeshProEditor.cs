using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

namespace LocalizationSystem.Editor
{
    /// <summary>
    /// UXTextMeshPro编辑器
    /// </summary>
    [CustomEditor(typeof(UXTextMeshPro), true)]
    [CanEditMultipleObjects]
    public class UXTextMeshProEditor : UnityEditor.Editor
    {
        private SerializedProperty textProperty;
        private SerializedProperty colorProperty;
        private SerializedProperty fontProperty;
        private SerializedProperty fontSizeProperty;
        private SerializedProperty alignmentProperty;
        private SerializedProperty raycastTargetProperty;

        private SerializedProperty localizationTypeProperty;
        private SerializedProperty ignoreLocalizationProperty;
        private SerializedProperty localizationIDProperty;
        private SerializedProperty previewIDProperty;

        private List<string> translationList = new List<string>();
        private bool foldout = false;

        private void OnEnable()
        {
            textProperty = serializedObject.FindProperty("m_text");
            colorProperty = serializedObject.FindProperty("m_fontColor");
            fontProperty = serializedObject.FindProperty("m_fontAsset");
            fontSizeProperty = serializedObject.FindProperty("m_fontSize");
            alignmentProperty = serializedObject.FindProperty("m_textAlignment");
            raycastTargetProperty = serializedObject.FindProperty("m_RaycastTarget");

            localizationTypeProperty = serializedObject.FindProperty("m_localizationType");
            ignoreLocalizationProperty = serializedObject.FindProperty("m_ignoreLocalization");
            localizationIDProperty = serializedObject.FindProperty("m_localizationID");
            previewIDProperty = serializedObject.FindProperty("m_previewID");

            UpdateTranslationList();
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            // 本地化类型
            EditorGUI.BeginChangeCheck();
            LocalizationHelper.TextLocalizationType newType =
                (LocalizationHelper.TextLocalizationType)EditorGUILayout.EnumPopup(
                    "本地化类型",
                    (LocalizationHelper.TextLocalizationType)localizationTypeProperty.intValue);
            if (EditorGUI.EndChangeCheck())
            {
                localizationTypeProperty.intValue = (int)newType;
                UpdateTranslationList();
            }

            var locType = (LocalizationHelper.TextLocalizationType)localizationTypeProperty.intValue;

            // 静态文本模式
            if (locType == LocalizationHelper.TextLocalizationType.RuntimeUse)
            {
                EditorGUI.BeginChangeCheck();
                bool enableLocalization = !EditorGUILayout.Toggle("启用本地化", !ignoreLocalizationProperty.boolValue);
                if (EditorGUI.EndChangeCheck())
                {
                    ignoreLocalizationProperty.boolValue = enableLocalization;
                    if (!enableLocalization)
                    {
                        // 自动生成ID
                        if (string.IsNullOrEmpty(localizationIDProperty.stringValue))
                        {
                            localizationIDProperty.stringValue = System.Guid.NewGuid().ToString().Substring(0, 8);
                        }
                        UpdateTranslationList();
                    }
                }

                // 文本输入
                EditorGUI.BeginChangeCheck();
                EditorGUILayout.PropertyField(textProperty, new GUIContent("原文"));
                if (EditorGUI.EndChangeCheck() && !ignoreLocalizationProperty.boolValue)
                {
                    // 原文改变，重新生成ID
                    localizationIDProperty.stringValue = System.Guid.NewGuid().ToString().Substring(0, 8);
                    translationList.Clear();
                }

                if (!ignoreLocalizationProperty.boolValue)
                {
                    // 打开表格按钮
                    if (GUILayout.Button("打开静态文本表格 (RuntimeTable)"))
                    {
                        LocalizationTableManager.OpenRuntimeTable();
                    }

                    // ID显示
                    EditorGUILayout.BeginHorizontal();
                    GUI.enabled = false;
                    EditorGUILayout.PropertyField(localizationIDProperty, new GUIContent("Key"));
                    GUI.enabled = true;
                    if (GUILayout.Button("复制", GUILayout.MaxWidth(50)))
                    {
                        GUIUtility.systemCopyBuffer = localizationIDProperty.stringValue;
                    }
                    EditorGUILayout.EndHorizontal();

                    // 翻译列表
                    DrawTranslationList();
                }
            }
            // 动态文本模式
            else if (locType == LocalizationHelper.TextLocalizationType.Preview)
            {
                EditorGUI.BeginChangeCheck();
                bool enableLocalization = !EditorGUILayout.Toggle("启用本地化", !ignoreLocalizationProperty.boolValue);
                if (EditorGUI.EndChangeCheck())
                {
                    ignoreLocalizationProperty.boolValue = enableLocalization;
                    if (!enableLocalization && !string.IsNullOrEmpty(localizationIDProperty.stringValue))
                    {
                        UpdateTranslationList();
                    }
                }

                if (!ignoreLocalizationProperty.boolValue)
                {
                    // 打开表格按钮
                    if (GUILayout.Button("打开动态文本表格 (PreviewTable)"))
                    {
                        LocalizationTableManager.OpenPreviewTable();
                    }

                    // Key输入
                    EditorGUILayout.BeginHorizontal();
                    EditorGUI.BeginChangeCheck();
                    EditorGUILayout.PropertyField(previewIDProperty, new GUIContent("Key"));
                    if (EditorGUI.EndChangeCheck())
                    {
                        UpdateTranslationList();
                    }
                    if (GUILayout.Button("复制", GUILayout.MaxWidth(50)))
                    {
                        GUIUtility.systemCopyBuffer = previewIDProperty.stringValue;
                    }
                    EditorGUILayout.EndHorizontal();

                    // 翻译列表
                    DrawTranslationList();
                }

                // 文本输入
                EditorGUILayout.PropertyField(textProperty, new GUIContent("文本"));
            }

            // 基础属性
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("样式设置", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(fontProperty);
            EditorGUILayout.PropertyField(fontSizeProperty);
            EditorGUILayout.PropertyField(alignmentProperty);
            EditorGUILayout.PropertyField(colorProperty);
            EditorGUILayout.PropertyField(raycastTargetProperty);

            serializedObject.ApplyModifiedProperties();
        }

        private void UpdateTranslationList()
        {
            translationList.Clear();

            string id = localizationTypeProperty.intValue == 0
                ? localizationIDProperty.stringValue
                : previewIDProperty.stringValue;

            if (ignoreLocalizationProperty.boolValue || string.IsNullOrEmpty(id))
                return;

            string[] translates = LocalizationTableManager.ReadRow(id);
            if (translates != null)
            {
                foreach (int i in LocalizationConfig.AvailableLanguages)
                {
                    translationList.Add(translates[i] == "" ? "UNFILLED TEXT" : translates[i]);
                }
            }
        }

        private void DrawTranslationList()
        {
            if (translationList.Count == 0)
                return;

            foldout = EditorGUILayout.BeginFoldoutHeaderGroup(foldout, "翻译列表");
            if (foldout)
            {
                int validCount = 0;
                foreach (var item in translationList)
                {
                    if (item != "UNFILLED TEXT")
                        validCount++;
                }

                EditorGUILayout.LabelField($"已翻译: {validCount} / {LocalizationConfig.AvailableLanguages.Count}");

                for (int i = 0; i < translationList.Count; i++)
                {
                    int langIndex = LocalizationConfig.AvailableLanguages[i];
                    string langName = LocalizationHelper.GetLanguageName((LocalizationHelper.LanguageType)langIndex);

                    GUI.enabled = false;
                    EditorGUILayout.TextField(langName, translationList[i]);
                    GUI.enabled = true;
                }
            }
            EditorGUILayout.EndFoldoutHeaderGroup();
        }
    }
}
