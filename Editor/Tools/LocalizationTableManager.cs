using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using System.IO;
using OfficeOpenXml;

namespace LocalizationSystem.Editor
{
    /// <summary>
    /// 本地化表格管理器
    /// </summary>
    public class LocalizationTableManager
    {
        private static bool hasChanged = false;

        /// <summary>
        /// 解析Excel绝对路径：支持目录或文件路径、相对/绝对路径
        /// </summary>
        private static string ResolveExcelPath(string configuredPath, string defaultFileName)
        {
            if (string.IsNullOrWhiteSpace(configuredPath))
            {
                return Path.Combine(Application.dataPath, "LocalizationSystem/Resources/Localization", defaultFileName);
            }

            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string path = configuredPath.Replace('\\', '/');

            // 以 Assets 开头的项目相对路径
            if (path.StartsWith("Assets/"))
            {
                string abs = Path.Combine(projectRoot, path);
                if (Directory.Exists(abs) || string.IsNullOrEmpty(Path.GetExtension(abs)))
                {
                    abs = Path.Combine(abs, defaultFileName);
                }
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
                return abs;
            }

            // 相对于 Assets 的路径
            {
                string abs = Path.Combine(Application.dataPath, path);
                if (Directory.Exists(abs) || string.IsNullOrEmpty(Path.GetExtension(abs)))
                {
                    abs = Path.Combine(abs, defaultFileName);
                }
                return abs;
            }
        }

        [InitializeOnLoadMethod]
        private static void Initialize()
        {
            PrefabStage.prefabSaved += OnPrefabSaved;
        }

        /// <summary>
        /// Prefab保存时自动同步
        /// </summary>
        private static void OnPrefabSaved(GameObject obj)
        {
            SyncTextTable(obj);
        }

        /// <summary>
        /// 创建Runtime表格
        /// </summary>
        [MenuItem("LocalizationSystem/打开静态文本表格 (RuntimeTable)", false, 1)]
        public static void OpenRuntimeTable()
        {
            string path = ResolveExcelPath(LocalizationConfig.RuntimeTablePath, "RuntimeTable.xlsx");

            if (!File.Exists(path))
            {
                CreateRuntimeTable();
                path = ResolveExcelPath(LocalizationConfig.RuntimeTablePath, "RuntimeTable.xlsx");
            }

            if (File.Exists(path))
            {
                System.Diagnostics.Process.Start(path);
                Debug.Log($"<color=green>✓ 已打开静态文本表格: {path}</color>");
            }
            else
            {
                Debug.LogWarning("静态文本表格不存在，请先创建！");
            }
        }

        /// <summary>
        /// 创建Preview表格
        /// </summary>
        [MenuItem("LocalizationSystem/打开动态文本表格 (PreviewTable)", false, 2)]
        public static void OpenPreviewTable()
        {
            string path = ResolveExcelPath(LocalizationConfig.PreviewTablePath, "PreviewTable.xlsx");

            if (!File.Exists(path))
            {
                CreatePreviewTable();
                path = ResolveExcelPath(LocalizationConfig.PreviewTablePath, "PreviewTable.xlsx");
            }

            if (File.Exists(path))
            {
                System.Diagnostics.Process.Start(path);
                Debug.Log($"<color=green>✓ 已打开动态文本表格: {path}</color>");
            }
            else
            {
                Debug.LogWarning("动态文本表格不存在，请先创建！");
            }
        }

        /// <summary>
        /// Excel转JSON
        /// </summary>
        [MenuItem("LocalizationSystem/将表格转为JSON (Convert to JSON)", false, 3)]
        private static void ConvertToJSON()
        {
            // 使用绝对路径检查文件是否存在
            string runtimePath = ResolveExcelPath(LocalizationConfig.RuntimeTablePath, "RuntimeTable.xlsx");
            string previewPath = ResolveExcelPath(LocalizationConfig.PreviewTablePath, "PreviewTable.xlsx");
            string jsonPath = Path.Combine(Application.dataPath, "LocalizationSystem/Resources/Localization/TextLocalization.json");

            List<string> paths = new List<string>();
            if (File.Exists(runtimePath)) paths.Add(runtimePath);
            if (File.Exists(previewPath)) paths.Add(previewPath);

            if (paths.Count == 0)
            {
                Debug.LogWarning("LocalizationSystem: 没有找到表格文件！");
                return;
            }

            ExcelToJsonConverter.ConvertExcelToJson(paths.ToArray(), jsonPath);

            string assetPath = "Assets/LocalizationSystem/Resources/Localization/TextLocalization.json";
            AssetDatabase.ImportAsset(assetPath);
            Debug.Log("LocalizationSystem: JSON转换完成！");
        }

        /// <summary>
        /// 创建Runtime表格文件
        /// </summary>
        public static void CreateRuntimeTable(bool alwaysShowPanel = false)
        {
            string path = ResolveExcelPath(LocalizationConfig.RuntimeTablePath, "RuntimeTable.xlsx");
            if (File.Exists(path) && !alwaysShowPanel) return;

            path = EditorUtility.SaveFilePanel("保存Runtime表格", Application.dataPath, "RuntimeTable", "xlsx");
            if (string.IsNullOrEmpty(path)) return;

            LocalizationConfig.RuntimeTablePath = path;

            FileInfo newFile = new FileInfo(path);
            if (newFile.Exists)
            {
                newFile.Delete();
                newFile = new FileInfo(path);
            }

            using (ExcelPackage package = new ExcelPackage(newFile))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Runtime");
                worksheet.Cells[1, 1].Value = "key";
                worksheet.Cells[1, 2].Value = "路径";
                worksheet.Cells[1, 3].Value = "原文";

                for (int i = 0; i < LocalizationConfig.LanguageCount; i++)
                {
                    worksheet.Cells[1, 4 + i].Value = LocalizationHelper.GetLanguageName((LocalizationHelper.LanguageType)i);
                }

                package.Save();
            }

            AssetDatabase.Refresh();
            Debug.Log("LocalizationSystem: Runtime表格创建成功！");
        }

        /// <summary>
        /// 创建Preview表格文件
        /// </summary>
        public static void CreatePreviewTable(bool alwaysShowPanel = false)
        {
            string path = ResolveExcelPath(LocalizationConfig.PreviewTablePath, "PreviewTable.xlsx");
            if (File.Exists(path) && !alwaysShowPanel) return;

            path = EditorUtility.SaveFilePanel("保存Preview表格", Application.dataPath, "PreviewTable", "xlsx");
            if (string.IsNullOrEmpty(path)) return;

            LocalizationConfig.PreviewTablePath = path;

            FileInfo newFile = new FileInfo(path);
            if (newFile.Exists)
            {
                newFile.Delete();
                newFile = new FileInfo(path);
            }

            using (ExcelPackage package = new ExcelPackage(newFile))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Preview");
                worksheet.Cells[1, 1].Value = "key";
                worksheet.Cells[1, 2].Value = "路径";
                worksheet.Cells[1, 3].Value = "原文";

                for (int i = 0; i < LocalizationConfig.LanguageCount; i++)
                {
                    worksheet.Cells[1, 4 + i].Value = LocalizationHelper.GetLanguageName((LocalizationHelper.LanguageType)i);
                }

                package.Save();
            }

            AssetDatabase.Refresh();
            Debug.Log("LocalizationSystem: Preview表格创建成功！");
        }

        /// <summary>
        /// 读取单行数据
        /// </summary>
        public static string[] ReadRow(string key)
        {
            LocalizationTextRow[] lines = LocalizationHelper.ReadFromJSON();
            if (lines == null) return null;

            foreach (var line in lines)
            {
                if (line.key == key)
                {
                    return line.translates;
                }
            }
            return null;
        }

        /// <summary>
        /// 从表格读取所有数据
        /// </summary>
        private static List<string[]> ReadAllFromTable()
        {
            List<string[]> lines = new List<string[]>();
            string runtimePath = ResolveExcelPath(LocalizationConfig.RuntimeTablePath, "RuntimeTable.xlsx");
            if (!File.Exists(runtimePath)) return lines;

            using (FileStream stream = new FileStream(runtimePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                using (ExcelPackage package = new ExcelPackage(stream))
                {
                    ExcelWorksheet sheet = package.Workbook.Worksheets[1];
                    for (int m = 2; m <= sheet.Dimension.End.Row; m++)
                    {
                        string[] line = new string[LocalizationConfig.LanguageCount + 3];
                        for (int j = 1; j <= LocalizationConfig.LanguageCount + 3; j++)
                        {
                            line[j - 1] = sheet.GetValue(m, j)?.ToString() ?? "";
                        }
                        lines.Add(line);
                    }
                }
            }
            return lines;
        }

        /// <summary>
        /// 写入所有数据到表格
        /// </summary>
        private static void WriteAllToTable(List<string[]> list)
        {
            string path = ResolveExcelPath(LocalizationConfig.RuntimeTablePath, "RuntimeTable.xlsx");
            if (string.IsNullOrEmpty(path)) return;

            try
            {
                FileInfo newFile = new FileInfo(path);
                if (newFile.Exists)
                {
                    newFile.Delete();
                    newFile = new FileInfo(path);
                }

                using (ExcelPackage package = new ExcelPackage(newFile))
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Runtime");
                    worksheet.Cells[1, 1].Value = "key";
                    worksheet.Cells[1, 2].Value = "路径";
                    worksheet.Cells[1, 3].Value = "原文";

                    for (int i = 0; i < LocalizationConfig.LanguageCount; i++)
                    {
                        worksheet.Cells[1, 4 + i].Value = LocalizationHelper.GetLanguageName((LocalizationHelper.LanguageType)i);
                    }

                    for (int i = 0; i < list.Count; i++)
                    {
                        for (int j = 0; j < list[i].Length; j++)
                        {
                            worksheet.Cells[2 + i, 1 + j].Value = list[i][j];
                        }
                    }

                    package.Save();
                }
            }
            catch (IOException)
            {
                Debug.LogError("LocalizationSystem: 无法写入表格，请检查文件是否被占用！");
            }
        }

        /// <summary>
        /// 同步文本到表格
        /// </summary>
        private static void SyncTextTable(GameObject gameObject)
        {
            string runtimePath = ResolveExcelPath(LocalizationConfig.RuntimeTablePath, "RuntimeTable.xlsx");
            if (!File.Exists(runtimePath))
            {
                CreateRuntimeTable();
            }

            hasChanged = false;
            string prefabPath = PrefabStageUtility.GetCurrentPrefabStage()?.assetPath ?? "";

            List<string[]> list = RemovePathData(prefabPath);
            SyncGameObjectTexts(prefabPath, gameObject, list);

            if (hasChanged)
            {
                WriteAllToTable(list);
                Debug.Log($"LocalizationSystem: 已同步 {gameObject.name} 的本地化文本");
            }
        }

        /// <summary>
        /// 移除指定路径的数据
        /// </summary>
        private static List<string[]> RemovePathData(string filePath)
        {
            List<string[]> list = new List<string[]>();
            List<string[]> lines = ReadAllFromTable();

            foreach (string[] line in lines)
            {
                string truePath = "";
                string[] paths = line[1].Split(new[] { " && " }, System.StringSplitOptions.None);

                foreach (string p in paths)
                {
                    if (!p.StartsWith(filePath))
                    {
                        truePath = MergePath(truePath, p);
                    }
                }

                if (truePath == "")
                {
                    bool hasTranslation = false;
                    for (int i = 3; i < line.Length; i++)
                    {
                        hasTranslation |= line[i] != "";
                    }
                    if (hasTranslation)
                    {
                        line[1] = line[2] = "";
                        list.Add(line);
                    }
                }
                else
                {
                    line[1] = truePath;
                    list.Add(line);
                }
            }
            return list;
        }

        /// <summary>
        /// 提取GameObject的本地化文本
        /// </summary>
        private static void SyncGameObjectTexts(string filePath, GameObject root, List<string[]> list)
        {
            ILocalizationText[] texts = root.GetComponentsInChildren<ILocalizationText>(true);

            foreach (var txt in texts)
            {
                if (!txt.ignoreLocalization &&
                    txt.localizationType == LocalizationHelper.TextLocalizationType.RuntimeUse &&
                    !string.IsNullOrEmpty(txt.localizationID))
                {
                    hasChanged = true;

                    string[] item = new string[LocalizationConfig.LanguageCount + 3];
                    for (int i = 0; i < item.Length; i++)
                    {
                        item[i] = "";
                    }

                    item[0] = txt.localizationID;
                    item[2] = txt.text;

                    // 构建路径
                    Transform trans = txt.transform;
                    while (trans != root.transform)
                    {
                        item[1] = "/" + trans.name + item[1];
                        trans = trans.parent;
                    }
                    item[1] = filePath + "/" + root.name + item[1];

                    AddItem(item, list);
                }
            }
        }

        /// <summary>
        /// 添加项到列表
        /// </summary>
        private static void AddItem(string[] item, List<string[]> list)
        {
            bool found = false;
            foreach (string[] line in list)
            {
                if (line[0] == item[0])
                {
                    found = true;
                    if (line[2] != item[2] && line[1] != "")
                    {
                        Debug.LogWarning($"LocalizationSystem: Key冲突！{line[1]} 和 {item[1]} 使用了相同的Key，但原文不同");
                    }
                    line[1] = MergePath(line[1], item[1]);
                    line[2] = item[2];
                    break;
                }
            }

            if (!found)
            {
                list.Add(item);
            }
        }

        /// <summary>
        /// 合并路径
        /// </summary>
        private static string MergePath(string originPath, string newPath)
        {
            if (newPath == "") return originPath;
            if (originPath == "") return newPath;
            return originPath + " && " + newPath;
        }
    }
}
