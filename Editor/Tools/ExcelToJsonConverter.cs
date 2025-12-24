using UnityEngine;
using System.Collections.Generic;
using System.IO;
using OfficeOpenXml;

namespace LocalizationSystem.Editor
{
    /// <summary>
    /// Excel到JSON转换器
    /// </summary>
    public class ExcelToJsonConverter
    {
        /// <summary>
        /// 将Excel文件转换为JSON
        /// </summary>
        public static void ConvertExcelToJson(string[] filePaths, string outputPath)
        {
            List<LocalizationTextRow> table = new List<LocalizationTextRow>();

            foreach (string file in filePaths)
            {
                try
                {
                    using (FileStream stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        using (ExcelPackage package = new ExcelPackage(stream))
                        {
                            ExcelWorksheet sheet = package.Workbook.Worksheets[1];

                            for (int m = 2; m <= sheet.Dimension.End.Row; m++)
                            {
                                if (sheet.GetValue(m, 1) == null) continue;

                                LocalizationTextRow item = new LocalizationTextRow();
                                item.key = sheet.GetValue(m, 1).ToString();
                                item.translates = new string[LocalizationConfig.LanguageCount];

                                // Runtime表从第4列开始（跳过key/路径/原文）
                                // Preview表从第4列开始（跳过key/路径/原文）
                                int startCol = 4;

                                for (int j = startCol, k = 0; k < LocalizationConfig.LanguageCount; j++, k++)
                                {
                                    item.translates[k] = sheet.GetValue(m, j)?.ToString() ?? "";
                                }

                                table.Add(item);
                            }
                        }
                    }
                }
                catch (FileNotFoundException)
                {
                    Debug.LogWarning($"LocalizationSystem: 文件未找到 {file}");
                    continue;
                }
                catch (DirectoryNotFoundException)
                {
                    Debug.LogWarning($"LocalizationSystem: 目录未找到 {file}");
                    continue;
                }
            }

            // 转换为JSON
            string json = JsonUtilityEx.ToJson(table);
            if (string.IsNullOrEmpty(json))
            {
                Debug.LogError("LocalizationSystem: JSON转换失败！");
                return;
            }

            // 确保目录存在
            string directory = Path.GetDirectoryName(outputPath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // 写入文件
            File.WriteAllText(outputPath, json);
            Debug.Log($"LocalizationSystem: 成功转换 {table.Count} 条数据到JSON");
        }
    }
}
