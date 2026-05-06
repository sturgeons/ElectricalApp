

using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace ElectricalApp
{
    public class TemplateService
    { 
        private readonly string _templatePath;
        public TemplateService()
        {
            _templatePath = ConfigurationManager.AppSettings["TemplatePath"] ?? @"D:\";
        }

        /// <summary>
        /// 读取模板文件并替换指定字段
        /// </summary>
        /// <param name="templatePath">模板文件路径</param>
        /// <param name="replaceDict">字段替换字典（键=占位符名称，值=替换值）</param>
        /// <param name="placeholderPattern">占位符格式（默认 {{字段名}}）</param>
        /// <returns>替换后的文本内容</returns>
        public string ReplaceTemplateFields(Dictionary<string, string> replaceDict, string placeholderPattern = "[{0}]")
        {
            string templatePath = _templatePath;
            // 验证文件是否存在
            if (!File.Exists(templatePath))
            {
                throw new FileNotFoundException("模板文件不存在", templatePath);
            }

            // 读取模板文件内容（指定UTF8编码避免中文乱码）
            string templateContent = File.ReadAllText(templatePath, Encoding.GetEncoding("GBK"));
            string resultContent = templateContent;

            // 遍历替换字典，逐个替换占位符
            foreach (var kvp in replaceDict)
            {
                // 拼接完整的占位符（例如 {{UserName}}）
                string placeholder = string.Format(placeholderPattern, kvp.Key);
                // 替换所有匹配的占位符
                resultContent = resultContent.Replace(placeholder, kvp.Value);
            }

            return resultContent;
        }

        // 【进阶版】使用正则表达式替换（支持忽略大小写、批量匹配等）
        public string ReplaceTemplateFieldsByRegex(string templatePath, Dictionary<string, string> replaceDict)
        {
            if (!File.Exists(templatePath))
            {
                throw new FileNotFoundException("模板文件不存在", templatePath);
            }

            string templateContent = File.ReadAllText(templatePath, Encoding.GetEncoding("GBK"));

            // 正则匹配 {{任意字段名}} 的格式
            string resultContent = Regex.Replace(templateContent, @"\{\{(\w+)\}\}", match =>
            {
                // 获取匹配到的字段名（例如 UserName）
                string fieldName = match.Groups[1].Value;
                // 如果字典中存在该字段则替换，否则保留原占位符
                return replaceDict.ContainsKey(fieldName) ? replaceDict[fieldName] : match.Value;
            });

            return resultContent;
        }
    }
}