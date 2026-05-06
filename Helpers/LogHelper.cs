
using System;
using System.Configuration;
using log4net;

namespace ElectricalApp
{
    public class LogHelper
    {
        private static readonly ILog _rootLogger = LogManager.GetLogger(typeof(LogHelper));

        /// <summary>
        /// 与写文件并行：主界面底部等可订阅，用于实时显示最近报错信息。
        /// </summary>
        public static event Action<string>? UiMessage;

        private static void BroadcastUi(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return;
            try { UiMessage?.Invoke(text.Trim()); }
            catch { /* 订阅方异常不影响写文件 */ }
        }

        /// <summary>
        /// 写入日志
        /// </summary>
        /// <param name="ex"></param>
        public static void Log(Exception ex)
        { 
            //写入文件
            _rootLogger.Error($" 【消息】： {ex.Message}\r\n 【堆栈】：{ex.StackTrace.Trim() + (ex.InnerException != null ? "\r\nInnerException：\r\n”" + ex.InnerException.Message + "\r\n" + ex.InnerException.StackTrace.Trim() : "")}\r\n\r\n");
            BroadcastUi($"异常：{ex.Message}");
        }

        /// <summary>
        /// 写入日志
        /// </summary>
        /// <param name="message"></param>
        public static void Log(string message)
        {
            _rootLogger.Error($" 【消息】： {message}\r\n ");
            BroadcastUi(message);
        }
        public static void Log(string title, string message)
        {
            _rootLogger.Error($" 【标题】： {title} 【消息】： {message}\r\n ");
            BroadcastUi($"{title} {message}");
        }

    }
}