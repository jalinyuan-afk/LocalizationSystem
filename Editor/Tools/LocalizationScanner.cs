using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using OfficeOpenXml;
using LocalizationSystem;

namespace LocalizationSystem.Editor
{
    /// <summary>
    /// 本地化扫描工具
    /// 扫描场景和Prefab中的本地化组件，收集本地化Key并更新Excel表格
    /// </summary>
    public class LocalizationScanner : EditorWindow
    {
        private List<LocalizationKeyInfo> allKeys = new List<LocalizationKeyInfo>();
        private Vector2 scrollPos;
        private string[] scanFolders = new string[] { "Assets" };
        private bool includeScenes = true;
        private bool includePrefabs = true;

        [MenuItem("本地化/本地化扫描工具 &S")]
        public static void ShowWindow()
        {
            var window = GetWindow<LocalizationScanner>("本地化扫描工具");
            window.minSize = new Vector2(800, 500);
            window.Show();
        }

        private void OnGUI()
        {
            EditorGUILayout.Space(10);

            // 标题
            GUIStyle titleStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 16,
                alignment = TextAnchor.MiddleCenter
            };
            EditorGUILayout.LabelField("🔍 本地化扫描工具", titleStyle);

            EditorGUILayout.Space(10);

            // 扫描选项
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("⚙️ 扫描选项", EditorStyles.boldLabel);
            includeScenes = EditorGUILayout.ToggleLeft("扫描场景中的组件", includeScenes);
            includePrefabs = EditorGUILayout.ToggleLeft("扫描预制体中的组件", includePrefabs);
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(5);

            // 操作按钮
            EditorGUILayout.BeginHorizontal();

            GUI.backgroundColor = new Color(0.4f, 1f, 0.4f);
            if (GUILayout.Button("🔍 扫描所有本地化Key", GUILayout.Height(35)))
            {
                ScanAllKeys();
            }

            GUI.backgroundColor = new Color(0.4f, 0.8f, 1f);
            if (GUILayout.Button("📝 生成/更新静态文本Excel", GUILayout.Height(35)))
            {
                GenerateOrUpdateRuntimeTable();
            }

            GUI.backgroundColor = new Color(1f, 0.8f, 0.4f);
            if (GUILayout.Button("📊 打开静态文本Excel", GUILayout.Height(35)))
            {
                OpenRuntimeTable();
            }

            GUI.backgroundColor = new Color(0.8f, 0.4f, 1f);
            if (GUILayout.Button("📈 打开动态文本Excel", GUILayout.Height(35)))
            {
                OpenPreviewTable();
            }

            GUI.backgroundColor = Color.white;
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(10);

            // 统计信息
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("📊 统计信息", EditorStyles.boldLabel);
            EditorGUILayout.LabelField($"总Key数量: {allKeys.Count}");
            EditorGUILayout.LabelField($"唯一Key数量: {allKeys.Select(k => k.key).Distinct().Count()}");
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(5);

            // Key 列表
            if (allKeys.Count > 0)
            {
                EditorGUILayout.LabelField("🔑 已发现的本地化Key:", EditorStyles.boldLabel);

                scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

                foreach (var keyInfo in allKeys)
                {
                    EditorGUILayout.BeginHorizontal("box");

                    EditorGUILayout.LabelField(keyInfo.key, GUILayout.Width(150));
                    EditorGUILayout.LabelField(keyInfo.gameObjectPath, GUILayout.MinWidth(200));
                    EditorGUILayout.LabelField(keyInfo.defaultText ?? "", GUILayout.MinWidth(150));

                    if (GUILayout.Button("📋", GUILayout.Width(30)))
                    {
                        GUIUtility.systemCopyBuffer = keyInfo.key;
                        Debug.Log($"已复制: {keyInfo.key}");
                    }

                    if (GUILayout.Button("🔍", GUILayout.Width(30)))
                    {
                        Debug.Log($"场景/预制体: {keyInfo.scenePath}\n路径: {keyInfo.gameObjectPath}\n原文: {keyInfo.defaultText}");
                    }

                    EditorGUILayout.EndHorizontal();
                }

                EditorGUILayout.EndScrollView();
            }
            else
            {
                EditorGUILayout.HelpBox("暂无数据，请点击\"扫描所有本地化Key\"", MessageType.Info);
            }
        }

        /// <summary>
        /// 扫描所有本地化Key
        /// </summary>
        private void ScanAllKeys()
        {
            allKeys.Clear();

            // 扫描场景中的组件
            if (includeScenes)
            {
                ScanScenesForKeys();
            }

            // 扫描预制体中的组件
            if (includePrefabs)
            {
                ScanPrefabsForKeys();
            }

            Debug.Log($"<color=green>✓ 扫描完成！找到 {allKeys.Count} 个本地化Key</color>");
            Repaint();
        }

        /// <summary>
        /// 扫描场景中的本地化组件
        /// </summary>
        private void ScanScenesForKeys()
        {
            // 扫描当前打开的场景
            var currentScene = EditorSceneManager.GetActiveScene();
            if (!string.IsNullOrEmpty(currentScene.path))
            {
                ScanSceneComponents(currentScene.path);
            }

            // 扫描项目中所有场景（可选）
            string[] sceneGuids = AssetDatabase.FindAssets("t:Scene", scanFolders);
            foreach (var guid in sceneGuids)
            {
                string scenePath = AssetDatabase.GUIDToAssetPath(guid);
                if (scenePath != currentScene.path) // 跳过当前已扫描的场景
                {
                    ScanSceneComponents(scenePath);
                }
            }
        }

        /// <summary>
        /// 扫描指定场景中的组件
        /// </summary>
        private void ScanSceneComponents(string scenePath)
        {
            // 临时加载场景
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);

            // 反射扫描组件（包含未激活）
            foreach (var root in scene.GetRootGameObjects())
            {
                var comps = root.GetComponentsInChildren<Component>(true);
                foreach (var c in comps)
                {
                    TryAddLocalizationEntry(c, scenePath);
                }
            }

            // 已包含在反射扫描中

            // 关闭临时加载的场景
            EditorSceneManager.CloseScene(scene, true);
        }

        /// <summary>
        /// 扫描预制体中的本地化组件
        /// </summary>
        private void ScanPrefabsForKeys()
        {
            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", scanFolders);

            foreach (var guid in prefabGuids)
            {
                string prefabPath = AssetDatabase.GUIDToAssetPath(guid);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);

                if (prefab == null) continue;

                // 反射扫描所有组件
                var comps = prefab.GetComponentsInChildren<Component>(true);
                foreach (var c in comps)
                {
                    TryAddLocalizationEntry(c, prefabPath);
                }
            }
        }

        /// <summary>
        /// 生成或更新静态文本Excel
        /// </summary>
        private void GenerateOrUpdateRuntimeTable()
        {
            if (allKeys.Count == 0)
            {
                EditorUtility.DisplayDialog("提示", "请先扫描本地化Key", "确定");
                return;
            }

            // 解析Excel绝对路径（容错：目录或文件路径、相对/绝对）
            string excelPath = ResolveExcelAbsolutePath(LocalizationConfig.RuntimeTablePath, "RuntimeTable.xlsx");

            // 按 Key 分组，每个 Key 取第一个出现的路径和原文
            var keyToInfo = new Dictionary<string, (string path, string defaultText)>();
            foreach (var keyInfo in allKeys)
            {
                if (!keyToInfo.ContainsKey(keyInfo.key))
                {
                    keyToInfo[keyInfo.key] = (keyInfo.gameObjectPath, keyInfo.defaultText ?? "");
                }
            }

            // 排序
            var sortedKeys = keyToInfo.Keys.OrderBy(k => k).ToList();
            var paths = sortedKeys.Select(k => keyToInfo[k].path).ToList();
            var defaultTexts = sortedKeys.Select(k => keyToInfo[k].defaultText).ToList();

            // 检查文件是否存在
            if (File.Exists(excelPath))
            {
                // 更新现有文件
                UpdateExcelFile(excelPath, sortedKeys, paths, defaultTexts);
            }
            else
            {
                // 创建新文件
                CreateExcelFile(excelPath, sortedKeys, paths, defaultTexts);
            }

            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog("成功",
                $"Excel文件已更新:\n{excelPath}\n\n" +
                $"包含 {sortedKeys.Count} 个唯一Key", "确定");
        }

        /// <summary>
        /// 创建新的Excel文件
        /// </summary>
        private void CreateExcelFile(string filePath, List<string> keys, List<string> paths, List<string> defaultTexts)
        {
            try
            {
                var directory = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Runtime");

                    // 写入表头
                    string[] headers = GetTableHeaders();
                    for (int i = 0; i < headers.Length; i++)
                    {
                        worksheet.Cells[1, i + 1].Value = headers[i];
                        worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                        worksheet.Cells[1, i + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        worksheet.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
                    }

                    // 设置列宽
                    worksheet.Column(1).Width = 20; // key
                    worksheet.Column(2).Width = 30; // 路径
                    worksheet.Column(3).Width = 30; // 原文
                    for (int i = 4; i <= headers.Length; i++)
                    {
                        worksheet.Column(i).Width = 20; // 语言列
                    }

                    // 写入数据
                    for (int i = 0; i < keys.Count; i++)
                    {
                        int row = i + 2;
                        worksheet.Cells[row, 1].Value = keys[i];
                        worksheet.Cells[row, 2].Value = paths[i];
                        worksheet.Cells[row, 3].Value = defaultTexts[i];

                        // Key列加粗
                        worksheet.Cells[row, 1].Style.Font.Bold = true;
                    }

                    // 添加筛选器
                    worksheet.Cells[1, 1, 1, headers.Length].AutoFilter = true;

                    // 保存文件
                    package.SaveAs(new FileInfo(filePath));
                }

                Debug.Log($"<color=green>✓ 已创建 Excel 文件: {filePath}</color>");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"创建 Excel 文件失败: {ex.Message}\n{ex.StackTrace}");
            }
        }

        /// <summary>
        /// 更新现有Excel文件
        /// </summary>
        private void UpdateExcelFile(string filePath, List<string> newKeys, List<string> newPaths, List<string> newDefaultTexts)
        {
            try
            {
                using (var package = new ExcelPackage(new FileInfo(filePath)))
                {
                    var worksheet = package.Workbook.Worksheets[1]; // EPPlus索引从1开始

                    if (worksheet == null)
                    {
                        Debug.LogError("Excel文件中没有找到工作表！");
                        return;
                    }

                    // 读取现有的Key
                    var existingKeys = new Dictionary<string, int>(); // key -> row
                    int lastRow = worksheet.Dimension?.Rows ?? 1;

                    for (int row = 2; row <= lastRow; row++)
                    {
                        var key = worksheet.Cells[row, 1].Value?.ToString();
                        if (!string.IsNullOrEmpty(key))
                        {
                            existingKeys[key] = row;
                        }
                    }

                    // 更新或添加新的Key
                    int nextRow = lastRow + 1;

                    for (int i = 0; i < newKeys.Count; i++)
                    {
                        string key = newKeys[i];
                        string path = newPaths[i];
                        string defaultText = newDefaultTexts[i];

                        if (existingKeys.ContainsKey(key))
                        {
                            // 更新现有Key的路径和原文
                            int row = existingKeys[key];
                            worksheet.Cells[row, 2].Value = path;
                            worksheet.Cells[row, 3].Value = defaultText;
                        }
                        else
                        {
                            // 添加新Key
                            worksheet.Cells[nextRow, 1].Value = key;
                            worksheet.Cells[nextRow, 2].Value = path;
                            worksheet.Cells[nextRow, 3].Value = defaultText;
                            worksheet.Cells[nextRow, 1].Style.Font.Bold = true;
                            nextRow++;
                        }
                    }

                    // 保存文件
                    package.Save();
                }

                Debug.Log($"<color=green>✓ 已更新 Excel 文件: {filePath}</color>");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"更新 Excel 文件失败: {ex.Message}\n{ex.StackTrace}");
            }
        }

        /// <summary>
        /// 打开静态文本Excel
        /// </summary>
        private void OpenRuntimeTable()
        {
            string excelPath = ResolveExcelAbsolutePath(LocalizationConfig.RuntimeTablePath, "RuntimeTable.xlsx");

            if (File.Exists(excelPath))
            {
                System.Diagnostics.Process.Start(excelPath);
                Debug.Log($"<color=green>✓ 已打开 Excel 文件: {excelPath}</color>");
            }
            else
            {
                bool create = EditorUtility.DisplayDialog("文件不存在",
                    $"Excel文件不存在:\n{excelPath}\n\n是否创建新文件？",
                    "创建", "取消");

                if (create)
                {
                    CreateExcelFile(excelPath, new List<string>(), new List<string>(), new List<string>());
                    System.Diagnostics.Process.Start(excelPath);
                }
            }
        }

        /// <summary>
        /// 打开动态文本Excel
        /// </summary>
        private void OpenPreviewTable()
        {
            string excelPath = ResolveExcelAbsolutePath(LocalizationConfig.PreviewTablePath, "PreviewTable.xlsx");

            if (File.Exists(excelPath))
            {
                System.Diagnostics.Process.Start(excelPath);
                Debug.Log($"<color=green>✓ 已打开 Excel 文件: {excelPath}</color>");
            }
            else
            {
                bool create = EditorUtility.DisplayDialog("文件不存在",
                    $"Excel文件不存在:\n{excelPath}\n\n是否创建新文件？",
                    "创建", "取消");

                if (create)
                {
                    CreateExcelFile(excelPath, new List<string>(), new List<string>(), new List<string>());
                    System.Diagnostics.Process.Start(excelPath);
                }
            }
        }

        /// <summary>
        /// 加载本地化配置
        /// </summary>
        private LocalizationConfig LoadLocalizationConfig()
        {
            var guids = AssetDatabase.FindAssets("t:LocalizationConfig");
            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                return AssetDatabase.LoadAssetAtPath<LocalizationConfig>(path);
            }
            return null;
        }

        /// <summary>
        /// 获取GameObject在层级中的路径
        /// </summary>
        private string GetGameObjectPath(Transform transform)
        {
            string path = transform.name;
            while (transform.parent != null)
            {
                transform = transform.parent;
                path = transform.name + "/" + path;
            }
            return path;
        }

        /// <summary>
        /// 获取表格表头
        /// </summary>
        private string[] GetTableHeaders()
        {
            return new string[]
            {
                "key", "路径", "原文",
                "Chinese_Simplified", "Chinese_Traditional", "English",
                "Japanese", "Korean", "French", "German",
                "Spanish", "Russian", "Turkish",
                "Portuguese", "Vietnamese", "Thai",
                "Arabic", "Indonesian"
            };
        }

        /// <summary>
        /// 解析Excel绝对路径：
        /// - 支持传入目录或文件；目录会自动拼接默认文件名
        /// - 支持相对路径（相对于Assets）或以"Assets"开头的项目相对路径，或绝对路径
        /// </summary>
        private string ResolveExcelAbsolutePath(string configuredPath, string defaultFileName)
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;

            string path = configuredPath;
            if (string.IsNullOrWhiteSpace(path))
            {
                // 默认放在 Assets/LocalizationSystem 下
                path = Path.Combine(Application.dataPath, "LocalizationSystem", defaultFileName);
                EnsureDirectory(Path.GetDirectoryName(path));
                return path;
            }

            // 如果是以 Assets 开头，则认为是项目根相对路径
            if (path.Replace('\\', '/').StartsWith("Assets/"))
            {
                string abs = Path.Combine(projectRoot, path);
                // 如果是目录，拼接默认文件名
                if (Directory.Exists(abs) || string.IsNullOrEmpty(Path.GetExtension(abs)))
                {
                    abs = Path.Combine(abs, defaultFileName);
                }
                EnsureDirectory(Path.GetDirectoryName(abs));
                return abs;
            }

            // 绝对路径
            if (Path.IsPathRooted(path))
            {
                string abs = path;
                if (Directory.Exists(abs) || string.IsNullOrEmpty(Path.GetExtension(abs)))
                {
                    abs = Path.Combine(abs, defaultFileName);
                }
                EnsureDirectory(Path.GetDirectoryName(abs));
                return abs;
            }

            // 其他情况，认为是相对于 Assets 的路径
            {
                string abs = Path.Combine(Application.dataPath, path);
                if (Directory.Exists(abs) || string.IsNullOrEmpty(Path.GetExtension(abs)))
                {
                    abs = Path.Combine(abs, defaultFileName);
                }
                EnsureDirectory(Path.GetDirectoryName(abs));
                return abs;
            }
        }

        private void EnsureDirectory(string dir)
        {
            if (string.IsNullOrEmpty(dir)) return;
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
        }

        /// <summary>
        /// 尝试通过反射从组件中提取本地化信息
        /// </summary>
        private void TryAddLocalizationEntry(Component comp, string containerPath)
        {
            if (comp == null) return;
            var type = comp.GetType();
            var fullName = type.FullName;

            // 只处理我们关心的两种类型
            if (fullName != "LocalizationSystem.UXTextMeshPro" && fullName != "LocalizationSystem.UXText")
                return;

            // 读取 localizationID 属性
            string id = null;
            var idProp = type.GetProperty("localizationID", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
            if (idProp != null)
            {
                id = idProp.GetValue(comp) as string;
            }
            else
            {
                // 备用：尝试调用编辑器方法 GetOrCreateLocalizationID
                var method = type.GetMethod("GetOrCreateLocalizationID", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
                if (method != null)
                    id = method.Invoke(comp, null) as string;
            }

            if (string.IsNullOrEmpty(id)) return;

            // 读取当前文本内容（Text 或 TMP 的 text 属性）
            string defaultText = null;
            var textProp = type.GetProperty("text", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
            if (textProp != null)
            {
                defaultText = textProp.GetValue(comp) as string;
            }

            // 记录
            allKeys.Add(new LocalizationKeyInfo
            {
                key = id,
                scenePath = containerPath,
                gameObjectPath = GetGameObjectPath(comp.transform),
                defaultText = defaultText,
                hasTranslation = false
            });
        }
    }

    /// <summary>
    /// 本地化Key信息
    /// </summary>
    public class LocalizationKeyInfo
    {
        public string key;
        public string scenePath;
        public string gameObjectPath;
        public string defaultText;
        public bool hasTranslation;
    }
}
