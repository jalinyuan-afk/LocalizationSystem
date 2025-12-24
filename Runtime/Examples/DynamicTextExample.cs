using UnityEngine;
using LocalizationSystem;

namespace LocalizationSystem.Examples
{
    /// <summary>
    /// 动态文本示例
    /// 演示如何在代码中使用动态文本
    /// </summary>
    public class DynamicTextExample : MonoBehaviour
    {
        [Header("动态文本组件")]
        public UXTextMeshPro playerNameLabel;
        public UXTextMeshPro scoreLabel;
        public UXTextMeshPro levelLabel;

        private int currentScore = 0;
        private int currentLevel = 1;

        private void Start()
        {
            // 设置动态文本的Key
            // 这些Key需要在PreviewTable.xlsx中配置翻译
            if (playerNameLabel != null)
            {
                playerNameLabel.previewID = "ui_player_name";
            }

            if (scoreLabel != null)
            {
                scoreLabel.previewID = "ui_score";
            }

            if (levelLabel != null)
            {
                levelLabel.previewID = "ui_level";
            }

            // 初始化显示
            UpdateUI();
        }

        /// <summary>
        /// 更新UI显示
        /// </summary>
        private void UpdateUI()
        {
            // 动态文本会自动显示对应语言的翻译
            // 例如：
            // - 简体中文: "玩家名称"、"分数"、"等级"
            // - English: "Player Name"、"Score"、"Level"
            // - 日本語: "プレイヤー名"、"スコア"、"レベル"
        }

        /// <summary>
        /// 增加分数
        /// </summary>
        public void AddScore(int points)
        {
            currentScore += points;
            Debug.Log($"Score: {currentScore}");
        }

        /// <summary>
        /// 升级
        /// </summary>
        public void LevelUp()
        {
            currentLevel++;
            Debug.Log($"Level: {currentLevel}");
        }

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(10, 120, 300, 200));

            GUILayout.Label("动态文本示例:");

            if (GUILayout.Button("增加分数 (+100)"))
            {
                AddScore(100);
            }

            if (GUILayout.Button("升级"))
            {
                LevelUp();
            }

            GUILayout.Label($"当前分数: {currentScore}");
            GUILayout.Label($"当前等级: {currentLevel}");

            GUILayout.EndArea();
        }
    }
}
