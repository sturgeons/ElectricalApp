

using System;
using System.Configuration;
using System.IO;
using System.Net.Sockets;
using System.Text;

namespace ElectricalApp
{
    public class PrinterHelper
    {
        private TcpClient _tcpClient;
        private readonly string _printerIp;
        private readonly int _printerPort;
        private readonly int _maxWaitTimeMs;

        public PrinterHelper()
        {
            _printerIp = ConfigurationManager.AppSettings["PrinterIp"] ?? "192.168.0.103";
            _printerPort = int.TryParse(ConfigurationManager.AppSettings["PrinterPort"], out int port) ? port : 9100;
            _maxWaitTimeMs = int.TryParse(ConfigurationManager.AppSettings["MaxWaitTimeMs"], out int time) ? time : 3000;
        }

        /// <summary>
        /// 发送文本内容到打印机
        /// </summary>
        /// <param name="content">要打印的文本内容</param>
        /// <param name="encoding">文本编码（默认GBK，适配多数打印机）</param>
        public bool PrintText(string content, StringBuilder logContentBuilder, Encoding encoding = null)
        {
            encoding ??= Encoding.UTF8;
            byte[] printData = encoding.GetBytes(content);
            return SendDataToPrinter(printData, logContentBuilder);
        }

        /// <summary>
        /// 发送字节数据到打印机（可用于打印图片/二进制指令）
        /// </summary>
        /// <param name="data">要打印的二进制数据</param>
        bool SendDataToPrinter(byte[] data, StringBuilder logContentBuilder)
        {
            NetworkStream stream = null;

            var log = $"_printerIp：{_printerIp}，_printerPort：{_printerPort}，_maxWaitTimeMs：{_maxWaitTimeMs}；";
            try
            {
                _tcpClient = new TcpClient();
                var connectTask = _tcpClient.ConnectAsync(_printerIp, _printerPort);
                if (!connectTask.Wait(_maxWaitTimeMs))
                {
                    logContentBuilder.Append($"连接打印机超时，请检查IP/端口或打印机状态：{log}");
                    return false;
                }

                if (!_tcpClient.Connected)
                {
                    logContentBuilder.Append($"打印机未连接：{log}");
                    return false;
                }

                // 2. 获取网络流并发送数据
                stream = _tcpClient.GetStream();
                stream.Write(data, 0, data.Length);
                stream.Flush(); // 确保数据全部发送
                return true;
                //Console.WriteLine($"成功发送 {data.Length} 字节数据到打印机");
            }
            catch (TimeoutException ex)
            {
                logContentBuilder.Append($"打印机连接超时错误：{ex.Message}：{log}");
                return false;
            }
            catch (SocketException ex)
            {
                logContentBuilder.Append($"打印机网络错误：{ex.Message}，错误码：{ex.SocketErrorCode}：{log}");
                return false;
            }
            catch (IOException ex)
            {
                logContentBuilder.Append($"打印机连数据发送错误：{ex.Message}：{log}");
                return false;
            }
            catch (Exception ex)
            {
                logContentBuilder.Append($"打印机未知错误：{ex.Message}：{log}");
                return false;
            }
            finally
            {
                stream?.Close();
                _tcpClient?.Close();
            }
        }

    }
}