# LocalizationSystem - Unity本地化系统

完整的Unity游戏本地化解决方案，支持静态和动态文本的多语言管理。

## 🎯 核心特性

### 1. 双模式文本管理
- **静态文本 (RuntimeUse)**: 直接绑定UI控件，自动提取到Excel，自动生成ID
- **动态文本 (Preview)**: 程序代码动态生成，手动管理key

### 2. 自动化工作流
- Prefab保存时自动同步文本到Excel表格
- 自动生成GUID作为本地化key
- 一键Excel转JSON
- 运行时预览多语言效果

### 3. 强大的编辑器工具
- 自定义Inspector面板
- 实时预览翻译状态
- 游戏视图语言切换器
- 调试模式（显示Key、无文字模式）

## 📦 安装要求

- Unity 2020.3或更高版本
- TextMeshPro
- EPPlus (Excel读写库)

## 🚀 快速开始

### 1. 创建配置文件

1. 在Resources文件夹创建配置：`Assets/LocalizationSystem/Resources/LocalizationConfig.asset`
2. 右键菜单：`Create > LocalizationSystem > Config`
3. 配置可用语言列表

### 2. 使用静态文本

```csharp
// 1. 在UI上添加 UXTextMeshPro 或 UXText组件
// 2. 选择"静态文本 (Runtime-Use)"
// 3. 勾选"启用本地化"
// 4. 输入原文，系统自动生成ID
// 5. 保存Prefab，自动同步到RuntimeTable.xlsx
```

### 3. 使用动态文本

```csharp
// 1. 在UI上添加 UXTextMeshPro组件
// 2. 选择"动态文本 (Preview)"
// 3. 勾选"启用本地化"
// 4. 手动填写Key（如："player_name"）
// 5. 在PreviewTable.xlsx中填写翻译

// 代码中使用：
var text = GetComponent<UXTextMeshPro>();
text.previewID = "player_name";
```

### 4. 切换语言

```csharp
using LocalizationSystem;

// 切换到英文
LocalizationHelper.SetLanguage(LocalizationHelper.LanguageType.English);

// 切换到简体中文
LocalizationHelper.SetLanguage(LocalizationHelper.LanguageType.Chinese_Simplified);

// 通过索引切换
LocalizationHelper.SetLanguage(2); // 2 = English
```

## 📋 工作流程

### 设计阶段
```
1. 设计师创建Prefab
   ↓
2. 添加UXTextMeshPro组件，输入原文
   ↓
3. 勾选"启用本地化"
   ↓
4. 系统自动生成ID (如: 29cc399a)
   ↓
5. 保存Prefab → 自动同步到RuntimeTable.xlsx
```

### 翻译阶段
```
1. 菜单：LocalizationSystem > 打开静态文本表格
   ↓
2. 翻译人员在Excel中填写各语言翻译
   ↓
3. 菜单：LocalizationSystem > 将表格转为JSON
   ↓
4. 完成！运行时自动加载
```

### 运行时流程
```
1. 游戏启动
   ↓
2. UXTextMeshPro.Start() 加载JSON数据
   ↓
3. 根据localizationID查找翻译
   ↓
4. 切换语言时自动刷新所有UI
```

## 🔧 菜单功能

- `LocalizationSystem/打开静态文本表格`: 打开RuntimeTable.xlsx
- `LocalizationSystem/打开动态文本表格`: 打开PreviewTable.xlsx
- `LocalizationSystem/将表格转为JSON`: Excel转JSON

## 🎨 支持语言

1. 简体中文 (Chinese_Simplified)
2. 繁体中文 (Chinese_Traditional)
3. 英文 (English)
4. 日语 (Japanese)
5. 韩语 (Korean)
6. 法语 (French)
7. 德语 (German)
8. 西班牙语 (Spanish)
9. 俄语 (Russian)
10. 土耳其语 (Turkish)
11. 葡萄牙语 (Portuguese)
12. 越南语 (Vietnamese)
13. 泰语 (Thai)
14. 阿拉伯语 (Arabic)
15. 意大利语 (Italian)
16. 印尼语 (Indonesian)

## 🐛 调试模式

```csharp
// 显示Key模式 - 查看每个文本的ID
LocalizationHelper.SetPreviewLanguage(LocalizationHelper.LanguageType.ShowKey);

// 无文字模式 - 检查UI布局
LocalizationHelper.SetPreviewLanguage(LocalizationHelper.LanguageType.NoWord);

// 返回游戏语言
LocalizationHelper.SetPreviewLanguage(LocalizationHelper.LanguageType.None);
```

## 📊 Excel表格格式

### RuntimeTable.xlsx (静态文本)
| key      | 路径                    | 原文     | 简体中文 | 繁体中文 | English | ... |
|----------|------------------------|----------|----------|----------|---------|-----|
| 29cc399a | Assets/UI/Panel.prefab | 开始游戏 | 开始游戏 | 開始遊戲 | Start   | ... |

### PreviewTable.xlsx (动态文本)
| key         | 简体中文 | 繁体中文 | English     | ... |
|-------------|----------|----------|-------------|-----|
| player_name | 玩家名称 | 玩家名稱 | Player Name | ... |

## 🔌 API参考

### LocalizationHelper

```csharp
// 设置游戏语言
LocalizationHelper.SetLanguage(LanguageType type);
LocalizationHelper.SetLanguage(int type);

// 设置预览语言（编辑器）
LocalizationHelper.SetPreviewLanguage(LanguageType type);

// 获取当前语言
LanguageType lang = LocalizationHelper.GetLanguage();

// 获取语言名称
string name = LocalizationHelper.GetLanguageName(LanguageType.English); // "English"

// 读取JSON数据
LocalizationTextRow[] data = LocalizationHelper.ReadFromJSON();
```

### UXTextMeshPro / UXText

```csharp
// 获取组件
var text = GetComponent<UXTextMeshPro>();

// 属性
text.localizationType // 本地化类型
text.ignoreLocalization // 是否忽略本地化
text.localizationID // 静态文本ID（只读）
text.previewID // 动态文本ID（可写）

// 手动切换语言
text.ChangeLanguage(LocalizationHelper.LanguageType.English);
```

## 🏗️ 文件结构

```
LocalizationSystem/
├── Runtime/
│   ├── Core/
│   │   ├── LocalizationHelper.cs      # 核心管理器
│   │   └── LocalizationConfig.cs      # 配置管理
│   ├── Components/
│   │   ├── UXTextMeshPro.cs          # TMP组件
│   │   └── UXText.cs                 # Text组件
│   └── Utilities/
│       └── JsonUtilityEx.cs          # JSON工具
├── Editor/
│   ├── Inspectors/
│   │   ├── UXTextMeshProEditor.cs    # TMP编辑器
│   │   └── UXTextEditor.cs           # Text编辑器
│   └── Tools/
│       ├── LocalizationTableManager.cs # 表格管理
│       ├── ExcelToJsonConverter.cs    # Excel转换
│       └── LanguageController.cs      # 语言控制器
└── Resources/
    ├── LocalizationConfig.asset       # 配置文件
    └── Localization/
        └── TextLocalization.json      # JSON数据
```

## ⚙️ 配置说明

### LocalizationConfig

- **可用语言列表**: 选择项目需要的语言
- **本地化文件夹**: JSON文件存放位置（相对Resources）
- **Runtime表格路径**: 静态文本Excel路径
- **Preview表格路径**: 动态文本Excel路径

## 💡 最佳实践

1. **静态文本用于**: UI固定文本、按钮标签、提示信息
2. **动态文本用于**: 玩家名称、数值显示、动态生成的内容
3. **原文修改**: 修改原文会自动重新生成ID，避免key冲突
4. **定期转换**: 翻译完成后及时转换为JSON
5. **版本控制**: 将Excel和JSON都纳入版本控制

## 🔥 高级功能

### 自定义语言扩展

```csharp
// 可以在LocalizationHelper.cs中添加更多语言
public enum LanguageType
{
    // ... 现有语言
    MyCustomLanguage = 16,
}
```

### 批量操作

所有带有本地化组件的GameObject在语言切换时会自动更新，无需额外代码。

### 性能优化

- JSON数据只加载一次，静态缓存
- 使用GUID前8位作为key，快速查找
- 支持Unity 2020.3+的FindObjectsOfType(includeInactive)

## 📝 注意事项

1. **EPPlus依赖**: 需要添加EPPlus.dll到项目
2. **Resources加载**: JSON必须放在Resources文件夹
3. **Excel格式**: 不要随意修改表格列结构
4. **保存触发**: Prefab保存时触发同步，记得保存

## 🤝 贡献

欢迎提交Issue和Pull Request！

## 📄 许可证

MIT License

---

**开发完成日期**: 2025-12-24  
**基于**: 雷火UXTools本地化系统架构  
**适用**: Unity 2020.3+
