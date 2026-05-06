using System.Configuration;
using System.Drawing;
using System.Text;

namespace ElectricalApp
{
    /// <summary>
    /// 等待相机图片写入完成后再加载，避免半成品 JPEG 显示灰色块
    /// </summary>
    internal static class ImageFileHelper
    {
        private const int CheckIntervalMs = 150;
        private const int RequiredStableChecks = 3;

        public static int GetStableWaitMs()
        {
            return int.TryParse(ConfigurationManager.AppSettings["ImageFileStableWaitMs"], out int ms) && ms > 0
                ? ms
                : 8000;
        }

        /// <summary>
        /// 等待文件存在、大小连续稳定且能成功解码
        /// </summary>
        public static bool WaitUntilReady(string path, StringBuilder? log = null, int? maxWaitMs = null)
        {
            if (string.IsNullOrWhiteSpace(path)) return false;

            var timeout = maxWaitMs ?? GetStableWaitMs();
            long lastSize = -1;
            int stableCount = 0;
            var elapsed = 0;

            while (elapsed < timeout)
            {
                if (!File.Exists(path))
                {
                    lastSize = -1;
                    stableCount = 0;
                }
                else
                {
                    try
                    {
                        var length = new FileInfo(path).Length;
                        if (length <= 0)
                        {
                            stableCount = 0;
                            lastSize = -1;
                        }
                        else if (length == lastSize)
                        {
                            stableCount++;
                            if (stableCount >= RequiredStableChecks)
                            {
                                if (CanDecodeImage(path))
                                {
                                    log?.Append($"图片就绪，大小:{length}字节；");
                                    return true;
                                }
                                stableCount = 0;
                            }
                        }
                        else
                        {
                            lastSize = length;
                            stableCount = 1;
                        }
                    }
                    catch (IOException ex)
                    {
                        log?.Append($"等待图片写入:{ex.Message}；");
                        stableCount = 0;
                    }
                }

                Thread.Sleep(CheckIntervalMs);
                elapsed += CheckIntervalMs;
            }

            log?.Append($"等待{timeout}ms后图片仍未完整:{path}；");
            return false;
        }

        private static bool CanDecodeImage(string path)
        {
            try
            {
                using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var img = Image.FromStream(fs);
                return img.Width > 0 && img.Height > 0;
            }
            catch
            {
                return false;
            }
        }

        public static Bitmap? LoadBitmap(string path)
        {
            try
            {
                using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var img = Image.FromStream(fs);
                return new Bitmap(img);
            }
            catch
            {
                return null;
            }
        }
    }
}
