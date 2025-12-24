# 资源加载器快速切换指南

## 🚀 30秒快速切换

### 切换到 Resources（默认）
1. 打开 `Resources/LocalizationConfig`
2. **Loader Type** 选择 `Resources`
3. ✅ 完成！

### 切换到 Addressables
1. **安装 Addressables 包**（Package Manager）
2. 将 `TextLocalization.json` 标记为 Addressable
3. 打开 `Resources/LocalizationConfig`
4. **Loader Type** 选择 `Addressables`
5. ✅ 完成！

---

## ⚡ 两种方式对比

| 场景 | 推荐方式 |
|------|---------|
| 小项目（< 100MB） | Resources |
| 大项目（> 100MB） | Addressables |
| 需要热更新 | Addressables |
| 快速原型 | Resources |
| 本地化文本 | **两种都可以** |

---

## 📖 详细文档

完整说明请查看：[RESOURCE_LOADING_GUIDE.md](RESOURCE_LOADING_GUIDE.md)

---

## ✅ Resources.Load 能否用于生产环境？

### 答案：**可以，但有条件**

#### ✅ 适合生产环境：
- **本地化文本**（通常 < 5MB）✅
- 小型配置文件（< 1MB）✅
- 小型独立游戏（< 50MB）✅

#### ❌ 不适合生产环境：
- 大量图片资源 ❌
- 音频文件 ❌
- 需要热更新的内容 ❌

### 结论
**本地化系统使用 Resources 是安全的**，因为本地化 JSON 文件通常很小（1-5MB），对包体和性能影响有限。

对于**商业化大型项目**，推荐使用 **Addressables** 以获得更好的扩展性和热更新能力。
