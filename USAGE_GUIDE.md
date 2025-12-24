# LocalizationSystem 使用指南

## 快速上手示例

### 示例1：创建本地化按钮

1. 创建Canvas和Button
2. 在Button的Text上添加`UXTextMeshPro`组件
3. 选择"静态文本 (Runtime-Use)"
4. 勾选"启用本地化"
5. 输入原文："开始游戏"
6. 保存Prefab

系统会自动：
- 生成ID（如：29cc399a）
- 创建RuntimeTable.xlsx
- 添加一行数据

### 示例2：翻译文本

1. 菜单：`LocalizationSystem > 打开静态文本表格`
2. 在Excel中填写翻译：
   - 简体中文: "开始游戏"
   - English: "Start Game"
   - 日本語: "スタート"
3. 保存Excel
4. 菜单：`LocalizationSystem > 将表格转为JSON`

### 示例3：切换语言

```csharp
using LocalizationSystem;
using UnityEngine;
using UnityEngine.UI;

public class LanguageSwitcher : MonoBehaviour
{
    public void SwitchToChinese()
    {
        LocalizationHelper.SetLanguage(LocalizationHelper.LanguageType.Chinese_Simplified);
    }

    public void SwitchToEnglish()
    {
        LocalizationHelper.SetLanguage(LocalizationHelper.LanguageType.English);
    }

    public void SwitchToJapanese()
    {
        LocalizationHelper.SetLanguage(LocalizationHelper.LanguageType.Japanese);
    }
}
```

### 示例4：动态文本

```csharp
using LocalizationSystem;
using UnityEngine;
using TMPro;

public class PlayerUI : MonoBehaviour
{
    public UXTextMeshPro playerNameText;

    void Start()
    {
        // 设置动态文本的key
        playerNameText.previewID = "ui_player_name";
    }

    public void UpdatePlayerName(string name)
    {
        // 在PreviewTable.xlsx中配置 "ui_player_name" 的翻译
        // 然后运行时会自动显示对应语言的"玩家名称"标签
    }
}
```

## 常见问题

### Q1: 为什么Inspector中看不到翻译列表？
A: 需要先保存Prefab并转换Excel为JSON。

### Q2: 如何添加新语言？
A: 在LocalizationConfig中的"可用语言列表"添加语言索引。

### Q3: Excel表格被锁定怎么办？
A: 关闭Excel后再操作，或检查文件权限。

### Q4: 如何批量导入翻译？
A: 直接在Excel中粘贴，然后转换为JSON。

## 测试清单

- [ ] 创建静态文本并保存Prefab
- [ ] 打开RuntimeTable.xlsx查看数据
- [ ] 填写翻译并转换为JSON
- [ ] 运行游戏并切换语言
- [ ] 测试动态文本功能
- [ ] 测试调试模式（显示Key、无文字）
