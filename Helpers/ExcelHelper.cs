using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using OfficeOpenXml;
using System.Drawing;

public class ExcelHelper
{
    /// <summary>
    /// 导出List数据到Excel（支持布尔值自定义转换）
    /// </summary>
    /// <typeparam name="T">数据类型</typeparam>
    /// <param name="dataList">数据列表</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="columnMaps">列名映射（Key：属性名，Value：Excel列标题）</param>
    /// <param name="boolValueMaps">布尔值转换映射（可选，默认true=成功，false=失败）</param>
    /// <returns>Excel文件字节数组</returns>
    public static byte[] ExportToExcel<T>(List<T> dataList, string sheetName = "数据导出", Dictionary<string, string> columnMaps = null, Dictionary<bool, string> boolValueMaps = null)
    {
        // 初始化布尔值映射（默认：true=成功，false=失败）
        boolValueMaps ??= new Dictionary<bool, string>
        {
            { true, "成功" },
            { false, "失败" }
        };

        using (var package = new ExcelPackage())
        {
            var worksheet = package.Workbook.Worksheets.Add(sheetName);

            // 处理列名映射
            if (columnMaps == null || columnMaps.Count == 0)
            {
                columnMaps = typeof(T).GetProperties()
                    .ToDictionary(p => p.Name, p => p.Name);
            }

            // 1. 写入表头
            int colIndex = 1;
            foreach (var map in columnMaps)
            {
                worksheet.Cells[1, colIndex].Value = map.Value;
                // 表头样式
                worksheet.Cells[1, colIndex].Style.Font.Bold = true;
                worksheet.Cells[1, colIndex].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                worksheet.Cells[1, colIndex].Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                colIndex++;
            }

            // 2. 写入数据行（核心：增加布尔值转换）
            int rowIndex = 2;
            foreach (var item in dataList)
            {
                colIndex = 1;
                foreach (var map in columnMaps)
                {
                    PropertyInfo property = typeof(T).GetProperty(map.Key);
                    if (property != null)
                    {
                        object value = property.GetValue(item);

                        // ========== 关键：布尔值转换 ==========
                        if (value is bool boolValue)
                        {
                            // 替换为自定义文字（成功/失败）
                            worksheet.Cells[rowIndex, colIndex].Value = boolValueMaps[boolValue];
                        }
                        // 处理日期格式（可选优化）
                        else if (value is DateTime dateValue)
                        {
                            worksheet.Cells[rowIndex, colIndex].Value = dateValue.ToString("yyyy-MM-dd HH:mm:ss");
                            worksheet.Cells[rowIndex, colIndex].Style.Numberformat.Format = "yyyy-MM-dd HH:mm:ss";
                        }
                        else
                        {
                            // 其他类型直接写入
                            worksheet.Cells[rowIndex, colIndex].Value = value ?? "";
                        }
                    }
                    colIndex++;
                }
                rowIndex++;
            }

            // 自动调整列宽
            worksheet.Cells.AutoFitColumns();

            return package.GetAsByteArray();
        }
    }

    // 保存文件方法不变（复用原有逻辑）
    public static void SaveExcelFile(byte[] fileBytes, string filePath)
    {
        var directory = Path.GetDirectoryName(filePath);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }
        File.WriteAllBytes(filePath, fileBytes);
    }
}