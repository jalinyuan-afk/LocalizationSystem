# LocalizationSystem 安装和配置指南

## 📦 第一步：安装依赖

### 1. TextMeshPro
- Unity菜单：`Window > TextMeshPro > Import TMP Essential Resources`
- 如果已安装，跳过此步骤

### 2. EPPlus库（Excel处理）

**方法1：使用NuGet（推荐）**
1. 下载EPPlus: https://www.nuget.org/packages/EPPlus/
2. 解压.nupkg文件
3. 复制`lib/netstandard2.1/EPPlus.dll`到`Assets/Plugins/EPPlus/`
4. 在Unity中刷新资源

**方法2：使用Unity Package Manager**
```
未来可能支持通过UPM安装
```

**注意**: EPPlus从5.0版本开始需要设置LicenseContext，代码中已包含：
```csharp
ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
```

## ⚙️ 第二步：配置LocalizationSystem

### 1. 创建配置文件

由于LocalizationConfig.asset可能需要重新生成GUID，请按以下步骤操作：

1. 删除现有的配置文件（如果有）:
   ```
   Assets/LocalizationSystem/Resources/LocalizationConfig.asset
   ```

2. 在Unity编辑器中创建新配置:
   - 在Project窗口中定位到 `Assets/LocalizationSystem/Resources/`
   - 右键菜单：`Create > LocalizationSystem > Config`
   - 命名为 `LocalizationConfig`

3. 配置参数:
   - **可用语言列表**: 添加需要的语言索引（0=简中, 1=繁中, 2=英文...）
   - **本地化文件夹**: 默认 `Localization/`
   - **Runtime表格路径**: 留空，首次使用时自动创建
   - **Preview表格路径**: 留空，首次使用时自动创建

### 2. 创建表格文件

1. 菜单：`LocalizationSystem > 打开静态文本表格 (RuntimeTable)`
2. 选择保存位置（建议保存在项目根目录，便于翻译人员访问）
3. 菜单：`LocalizationSystem > 打开动态文本表格 (PreviewTable)`
4. 选择保存位置

**推荐目录结构**:
```
YourProject/
├── Assets/
│   └── LocalizationSystem/
├── Localization/              # 在项目根目录创建此文件夹
│   ├── RuntimeTable.xlsx     # 静态文本表格
│   └── PreviewTable.xlsx     # 动态文本表格
└── ProjectSettings/
```

## 🧪 第三步：测试安装

### 1. 创建测试场景

1. 创建新场景
2. 创建Canvas (UI > Canvas)
3. 在Canvas下创建Button
4. 选择Button下的Text对象
5. 添加组件：`UXTextMeshPro`
6. 配置组件:
   - 本地化类型：`静态文本 (Runtime-Use)`
   - 勾选：`启用本地化`
   - 输入原文：`测试文本`

7. 保存Prefab或场景

### 2. 检查表格同步

1. 打开RuntimeTable.xlsx
2. 应该能看到一行新数据:
   ```
   | key      | 路径        | 原文    | 简体中文 | 繁体中文 | English |
   |----------|------------|---------|----------|----------|---------|
   | xxxxxxxx | Scene/... | 测试文本 |          |          |         |
   ```

### 3. 填写翻译

在Excel中填写翻译:
```
| key      | 路径        | 原文    | 简体中文 | 繁体中文 | English     |
|----------|------------|---------|----------|----------|-------------|
| xxxxxxxx | Scene/... | 测试文本 | 测试文本 | 測試文本 | Test Text   |
```

### 4. 转换为JSON

1. 保存Excel
2. Unity菜单：`LocalizationSystem > 将表格转为JSON`
3. 检查文件：`Assets/LocalizationSystem/Resources/Localization/TextLocalization.json`

### 5. 测试语言切换

1. 在场景中创建空GameObject
2. 添加组件：`LanguageSwitcherExample`
3. 运行游戏
4. 按键盘：
   - `1` - 切换到简体中文
   - `2` - 切换到英文
   - `3` - 切换到日语
   - `K` - 显示Key模式
   - `N` - 无文字模式

## 🔧 第四步：集成到项目

### 1. 修改现有Text组件

将现有的Text或TextMeshPro组件替换为UXText/UXTextMeshPro:

```csharp
// 旧代码
using TMPro;
public TextMeshProUGUI myText;

// 新代码
using LocalizationSystem;
public UXTextMeshPro myText;
```

### 2. 添加语言切换功能

```csharp
using LocalizationSystem;

public class GameManager : MonoBehaviour
{
    void Start()
    {
        // 从PlayerPrefs加载语言设置
        int savedLang = PlayerPrefs.GetInt("Language", 0);
        LocalizationHelper.SetLanguage(savedLang);
    }

    public void OnLanguageChanged(int langIndex)
    {
        LocalizationHelper.SetLanguage(langIndex);
        PlayerPrefs.SetInt("Language", langIndex);
    }
}
```

### 3. 创建语言选择UI

在设置界面添加Dropdown:

```csharp
using UnityEngine.UI;
using LocalizationSystem;

public class SettingsUI : MonoBehaviour
{
    public Dropdown languageDropdown;

    void Start()
    {
        // 初始化下拉框选项
        languageDropdown.ClearOptions();
        List<string> options = new List<string>();
        
        foreach (int i in LocalizationConfig.AvailableLanguages)
        {
            options.Add(LocalizationHelper.GetLanguageName(
                (LocalizationHelper.LanguageType)i));
        }
        
        languageDropdown.AddOptions(options);
        languageDropdown.onValueChanged.AddListener(OnLanguageSelected);
    }

    void OnLanguageSelected(int index)
    {
        int langIndex = LocalizationConfig.AvailableLanguages[index];
        LocalizationHelper.SetLanguage(langIndex);
    }
}
```

## 📋 第五步：工作流程建立

### 设计师工作流

1. 在Prefab中使用UXTextMeshPro/UXText
2. 选择"静态文本"模式
3. 启用本地化，输入原文
4. 保存Prefab → 自动同步到Excel

### 翻译人员工作流

1. 打开RuntimeTable.xlsx
2. 填写各语言翻译
3. 通知程序员转换JSON

### 程序员工作流

1. 接收翻译完成的Excel
2. 菜单：将表格转为JSON
3. 提交JSON到版本控制
4. 通知团队更新

## ⚠️ 常见问题

### Q1: 提示"EPPlus.dll not found"
**解决**: 检查EPPlus.dll是否在Plugins文件夹，并重新导入

### Q2: Excel操作提示"文件被占用"
**解决**: 关闭Excel后再操作

### Q3: Inspector中看不到本地化选项
**解决**: 检查Assembly Definition是否正确导入

### Q4: 语言切换无效
**解决**: 
- 检查JSON文件是否最新
- 检查key是否匹配
- 查看Console是否有错误

### Q5: Prefab保存不自动同步
**解决**: 
- 确认RuntimeTable.xlsx已创建
- 检查文件路径配置
- 查看Console错误信息

## 📝 版本控制建议

### 应纳入版本控制:
- ✅ `Assets/LocalizationSystem/` (所有代码)
- ✅ `RuntimeTable.xlsx`
- ✅ `PreviewTable.xlsx`
- ✅ `TextLocalization.json`
- ✅ `LocalizationConfig.asset`

### 可选纳入:
- ⚠️ `.meta` 文件（根据团队规范）

## 🎓 进阶配置

### 添加新语言

1. 在LocalizationConfig中添加语言索引
2. 在Excel中添加对应列
3. 重新转换JSON

### 自定义语言枚举

编辑 `LocalizationHelper.cs`:
```csharp
public enum LanguageType
{
    // ... 现有语言
    CustomLanguage = 16,
}
```

### 性能优化

- JSON文件自动缓存，无需手动优化
- 使用Assembly Definition加快编译
- 定期清理未使用的翻译

## ✅ 安装检查清单

- [ ] TextMeshPro已安装
- [ ] EPPlus.dll已添加
- [ ] LocalizationConfig.asset已创建
- [ ] RuntimeTable.xlsx已创建
- [ ] PreviewTable.xlsx已创建
- [ ] 测试场景运行正常
- [ ] 语言切换功能正常
- [ ] Excel同步功能正常
- [ ] JSON转换功能正常

完成以上步骤后，LocalizationSystem即可正常使用！

---

**如有问题，请查看**:
- README.md - 完整功能说明
- USAGE_GUIDE.md - 使用示例
- PROJECT_SUMMARY.md - 技术细节
