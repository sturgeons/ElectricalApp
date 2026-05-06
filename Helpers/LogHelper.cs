
using System;
using System.Configuration;
using log4net;

namespace ElectricalApp
{
    public class LogHelper
    {
        private static readonly ILog _rootLogger = LogManager.GetLogger(typeof(LogHelper));
        /// <summary>
        /// 写入日志
        /// </summary>
        /// <param name="ex"></param>
        public static void Log(Exception ex)
        { 
            //写入文件
            _rootLogger.Error($" 【消息】： {ex.Message}\r\n 【堆栈】：{ex.StackTrace.Trim() + (ex.InnerException != null ? "\r\nInnerException：\r\n”" + ex.InnerException.Message + "\r\n" + ex.InnerException.StackTrace.Trim() : "")}\r\n\r\n");
        }

        /// <summary>
        /// 写入日志
        /// </summary>
        /// <param name="message"></param>
        public static void Log(string message)
        {
            _rootLogger.Error($" 【消息】： {message}\r\n ");
        }
        public static void Log(string title, string message)
        {
            _rootLogger.Error($" 【标题】： {title} 【消息】： {message}\r\n ");
        }

    }
}