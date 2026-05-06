
using System;
using System.IO;


namespace ElectricalApp
{

    /// <summary>
    /// 文件拷贝帮助类
    /// 用于将指定文件拷贝到以当日日期命名的文件夹中
    /// </summary>
    public static class FileCopyHelper
    {
        /// <summary>
        /// 将指定文件拷贝到当日日期命名的文件夹中
        /// </summary>
        /// <param name="sourceFilePath">源文件完整路径（例如：D:\test\file.txt）</param>
        /// <param name="targetRootDir">目标根目录（拷贝后的文件夹会创建在此目录下）</param>
        /// <param name="overwrite">是否覆盖已存在的目标文件</param>
        /// <returns>拷贝后的文件完整路径</returns>
        /// <exception cref="FileNotFoundException">源文件不存在时抛出</exception>
        /// <exception cref="ArgumentException">参数不合法时抛出</exception>
        /// <exception cref="IOException">文件操作异常时抛出</exception>
        public static string CopyFileToTodayFolder(string sourceFilePath, string targetRootDir, bool overwrite = true)
        {
            // 1. 参数校验
            if (string.IsNullOrWhiteSpace(sourceFilePath))
            {
                throw new ArgumentException("源文件路径不能为空", nameof(sourceFilePath));
            }

            if (string.IsNullOrWhiteSpace(targetRootDir))
            {
                throw new ArgumentException("目标根目录不能为空", nameof(targetRootDir));
            }

            // 2. 检查源文件是否存在
            if (!File.Exists(sourceFilePath))
            {
                throw new FileNotFoundException("源文件不存在", sourceFilePath);
            }

            try
            {
                // 3. 获取当日日期文件夹名称（格式：yyyy-MM-dd）
                string todayFolderName = DateTime.Now.ToString("yyyy-MM-dd");

                // 4. 拼接目标文件夹完整路径
                string targetFolderPath = Path.Combine(targetRootDir, todayFolderName);

                // 5. 如果目标文件夹不存在则创建
                if (!Directory.Exists(targetFolderPath))
                {
                    Directory.CreateDirectory(targetFolderPath);
                }

                // 6. 获取源文件名（包含扩展名）
                string fileName = Path.GetFileName(sourceFilePath);

                // 7. 拼接目标文件完整路径
                string targetFilePath = Path.Combine(targetFolderPath, fileName);

                // 8. 执行文件拷贝
                File.Copy(sourceFilePath, targetFilePath, overwrite);

                // 9. 返回拷贝后的文件路径
                return targetFilePath;
            }
            catch (Exception ex)
            {
                // 包装异常信息，便于排查
                throw new IOException($"拷贝文件失败：{ex.Message}", ex);
            }
        }

        /// <summary>
        /// 重载方法：使用默认的目标根目录（程序运行目录）
        /// </summary>
        /// <param name="sourceFilePath">源文件完整路径</param>
        /// <param name="overwrite">是否覆盖已存在的目标文件</param>
        /// <returns>拷贝后的文件完整路径</returns>
        public static string CopyFileToTodayFolder(string sourceFilePath, bool overwrite = true)
        {
            // 使用程序当前运行目录作为目标根目录
            string targetRootDir = AppDomain.CurrentDomain.BaseDirectory+"/Images";
            return CopyFileToTodayFolder(sourceFilePath, targetRootDir, overwrite);
        }
    }
}