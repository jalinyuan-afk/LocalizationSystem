# 本地化资源加载方式说明

本系统支持两种资源加载方式：**Resources** 和 **Addressables**。您可以在 `LocalizationConfig` 中切换加载器类型。

---

## 📋 快速对比

| 特性 | Resources | Addressables |
|------|-----------|--------------|
| **配置难度** | ⭐ 简单 | ⭐⭐⭐ 需要配置 |
| **适用项目规模** | 小型项目 | 中大型项目 |
| **包体优化** | ❌ 所有资源打包 | ✅ 按需打包 |
| **内存优化** | ❌ 启动时加载 | ✅ 按需加载 |
| **热更新支持** | ❌ 不支持 | ✅ 完全支持 |
| **远程资源** | ❌ 不支持 | ✅ 支持 CDN |
| **生产环境** | ⚠️ 有限制 | ✅ 完全推荐 |
| **本地化文本** | ✅ 适用 | ✅ 更佳 |

---

## 1️⃣ Resources 加载方式

### 📌 概述
Unity 原生的资源加载方式，将资源放在 `Assets/Resources/` 文件夹下，通过 `Resources.Load()` 加载。

### ✅ 优点
- **零配置**：只需将资源放入 Resources 文件夹
- **简单易用**：API 简单，学习成本低
- **兼容性好**：所有 Unity 版本都支持
- **适合原型**：快速开发和迭代

### ❌ 缺点
1. **包体膨胀**：所有 Resources 资源会被无条件打包到主包
2. **内存浪费**：启动时会扫描所有 Resources 资源，占用内存
3. **无法热更新**：资源固定在安装包中，无法远程更新
4. **加载效率低**：大量资源时查找速度慢
5. **无依赖管理**：资源依赖关系不明确

### 🎯 适用场景

#### ✅ 推荐使用
- **小型项目**（总资源 < 100MB）
- **本地化文本**（通常只有几KB到几MB）
- **快速原型开发**
- **教学项目和 Demo**

#### ❌ 不推荐使用
- 大量图片、音频等大资源
- 需要热更新的项目
- 需要 CDN 分发的项目
- 商业化大型游戏

### 🔧 配置方法

#### 步骤 1：放置资源
```
Assets/
└── LocalizationSystem/
    └── Resources/
        └── Localization/
            └── TextLocalization.json  ✅ 放在这里
```

#### 步骤 2：设置配置
在 `LocalizationConfig` Inspector 中：
- **Loader Type**: 选择 `Resources`
- **Text Json Relative Path**: 填写 `Localization/TextLocalization`（相对于 Resources，不含扩展名）

#### 步骤 3：使用
无需额外操作，系统会自动使用 Resources 加载。

### 💡 生产环境使用建议

#### ✅ 可以用于生产环境的情况：
1. **仅用于本地化文本**
   - 本地化 JSON 文件通常很小（1-5MB）
   - 对包体和内存影响有限
   - 加载速度快

2. **配置文件和数据表**
   - 小型配置文件（< 1MB）
   - 游戏常量和参数

3. **小型独立游戏**
   - 总资源量 < 50MB
   - 不需要频繁更新内容

#### ❌ 不应该用于生产环境的情况：
1. **大量图片资源**
   - UI 图集、角色立绘等
   - 会显著增加包体积

2. **音频资源**
   - 背景音乐、音效
   - 启动时加载会卡顿

3. **需要热更新的内容**
   - 活动配置、关卡数据
   - 无法动态更新

### 📊 性能数据参考

| 资源类型 | 文件大小 | 对包体影响 | 对内存影响 | 建议 |
|---------|---------|-----------|-----------|------|
| 本地化 JSON | 1-5 MB | ✅ 可接受 | ✅ 可接受 | **推荐** |
| 配置表 | < 1 MB | ✅ 可接受 | ✅ 可接受 | 推荐 |
| UI 图集 | 10-50 MB | ⚠️ 较大 | ⚠️ 较大 | 不推荐 |
| 音频文件 | 5-20 MB | ❌ 过大 | ❌ 过大 | **禁止** |

---

## 2️⃣ Addressables 加载方式

### 📌 概述
Unity 官方推荐的资源管理系统，支持远程资源、热更新和精细的资源管理。

### ✅ 优点
1. **按需加载**：只加载需要的资源，节省内存
2. **热更新**：支持远程资源更新，无需重新发包
3. **CDN 分发**：可以将资源放在 CDN 上，减轻下载压力
4. **依赖管理**：自动处理资源依赖关系
5. **资源分组**：可以按语言、平台等分组管理
6. **版本控制**：支持多版本资源共存

### ❌ 缺点
1. **配置复杂**：需要学习 Addressables 系统
2. **异步加载**：需要处理异步逻辑
3. **首次下载**：远程模式需要下载资源
4. **包体增加**：需要额外的 Addressables 运行时（约 500KB）

### 🎯 适用场景

#### ✅ 强烈推荐使用
- **中大型项目**（资源 > 100MB）
- **需要热更新的游戏**
- **多语言资源较大**（图片文本、语音包）
- **长期运营的游戏**

#### ✅ 推荐使用
- 商业化项目
- 需要 A/B 测试的项目
- 多平台发布的项目

### 🔧 配置方法

#### 步骤 1：安装 Addressables 包
1. 打开 `Window > Package Manager`
2. 搜索 `Addressables`
3. 点击 `Install`

#### 步骤 2：标记资源为 Addressable
1. 在 Project 窗口选中 `TextLocalization.json`
2. 在 Inspector 中勾选 `Addressable`
3. 设置 Address 为 `Localization/TextLocalization`（或自定义名称）

#### 步骤 3：配置 Addressables 设置
```
Window > Asset Management > Addressables > Settings
```
- **Build Remote Catalog**：启用（如需远程更新）
- **Remote Load Path**：设置 CDN 地址
- **Local Load Path**：默认即可

#### 步骤 4：设置 LocalizationConfig
- **Loader Type**: 选择 `Addressables`
- **Text Json Relative Path**: 填写 `Localization/TextLocalization`（与 Address 一致）

#### 步骤 5：添加宏定义（可选）
在 `Project Settings > Player > Scripting Define Symbols` 中添加：
```
ADDRESSABLES_ENABLED
```

#### 步骤 6：构建 Addressables 资源
```
Window > Asset Management > Addressables > Build > New Build > Default Build Script
```

### 💡 生产环境使用建议

#### ✅✅✅ 强烈推荐用于：
1. **多语言游戏**
   - 按语言分组，只下载当前语言资源
   - 节省 70-90% 的包体

2. **持续运营游戏**
   - 活动配置远程更新
   - 修复文本错误无需重新发包

3. **大型项目**
   - 精细控制资源加载
   - 优化内存占用

4. **多平台发布**
   - iOS、Android 可以共享远程资源
   - 减少审核次数

### 📊 性能优势

| 指标 | Resources | Addressables | 提升 |
|------|-----------|--------------|------|
| 包体大小 | 150 MB | 50 MB | **减少 66%** |
| 启动内存 | 300 MB | 100 MB | **减少 66%** |
| 首次加载 | 即时 | 2-5s（远程） | - |
| 热更新 | ❌ | ✅ | - |

### 🌐 远程资源配置示例

#### 使用 CDN（推荐）
```csharp
// Addressables Settings
Build Path: ServerData/[BuildTarget]
Load Path: https://cdn.yourgame.com/assets/[BuildTarget]
```

优点：
- 全球加速
- 节省服务器带宽
- 自动缓存

#### 使用自建服务器
```csharp
Load Path: https://yourserver.com/assets/[BuildTarget]
```

---

## 🔄 如何切换加载方式

### 在编辑器中切换
1. 找到 `Resources/LocalizationConfig` 资源
2. 在 Inspector 中修改 `Loader Type`
3. 保存场景

### 运行时切换（高级）
```csharp
// 仅限编辑器，运行时不建议切换
#if UNITY_EDITOR
LocalizationConfig.LoaderType = ResourceLoaderType.Addressables;
#endif
```

---

## 🎯 最佳实践建议

### 📱 小型独立游戏
```
✅ 使用 Resources
- 本地化文本（JSON）
- 配置文件

❌ 不使用 Resources
- 图片、音频等大资源
```

### 🎮 中大型商业游戏
```
✅✅✅ 使用 Addressables
- 所有资源都用 Addressables
- 按语言分组
- 远程热更新
```

### 📚 教育/原型项目
```
✅ 使用 Resources
- 快速开发
- 零配置成本
```

---

## ❓ 常见问题

### Q1: Resources.Load 在生产环境中能用吗？
**A:** 
- ✅ **可以用于**：本地化文本（JSON 文件通常 < 5MB）
- ✅ **可以用于**：小型配置文件
- ❌ **不能用于**：大量图片、音频等大资源
- ❌ **不能用于**：需要热更新的内容

**结论**：本地化系统使用 Resources 是**安全且推荐**的，因为本地化文本通常很小。

### Q2: 我应该选择哪种方式？
**A:**
- **小项目（< 100MB）**: Resources
- **大项目（> 100MB）**: Addressables
- **需要热更新**: Addressables
- **快速原型**: Resources

### Q3: 可以混用吗？
**A:** 可以！推荐方案：
```
✅ Resources: 本地化文本、核心配置
✅ Addressables: UI 图集、音频、大资源
```

### Q4: Addressables 会增加多少包体？
**A:** 
- Addressables 运行时：约 500KB
- 但通过按需加载，可以减少 50-90% 的总包体

### Q5: 切换加载方式需要改代码吗？
**A:** 
**不需要！** 只需在 `LocalizationConfig` 中切换即可，系统会自动使用对应的加载器。

---

## 📚 延伸阅读

- [Unity Addressables 官方文档](https://docs.unity3d.com/Packages/com.unity.addressables@latest)
- [Resources.Load 最佳实践](https://docs.unity3d.com/Manual/BestPracticeUnderstandingPerformanceInUnity6.html)
- [Unity 资源管理指南](https://docs.unity3d.com/Manual/AssetWorkflow.html)

---

## 📝 更新日志

- **2025-12-25**: 重构资源加载系统，添加 Addressables 支持
- **2025-12-25**: 创建资源加载器抽象层
- **2025-12-25**: 完善文档说明

---

**💡 提示**：如有疑问，请查看 `Assets/LocalizationSystem/Runtime/Core/ResourceLoaders/` 目录下的加载器实现代码。
