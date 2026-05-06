using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Diagnostics;

namespace ElectricalApp
{
    internal class CameraHelper
    {

        private TcpClient _tcpClient;
        // 基础路径（可根据实际情况调整，建议做成配置项）
        private readonly string _baseImagePath;
        private readonly string _cameraIp;
        private readonly int _maxWaitTimeMs;

        public CameraHelper()
        {
            // 读取配置文件中的参数（核心）
            _baseImagePath = ConfigurationManager.AppSettings["BaseImagePath"] ?? @"E:\TUPIAN\projectData";
            _cameraIp = ConfigurationManager.AppSettings["CameraIp"] ?? "127.0.0.1";
            //_cameraPort = int.TryParse(ConfigurationManager.AppSettings["CameraPort"], out int port) ? port : 60000;
            _maxWaitTimeMs = int.TryParse(ConfigurationManager.AppSettings["MaxWaitTimeMs"], out int time) ? time : 3000;
        }

        /// <summary>
        /// 连接相机并发送拍摄指令（无协议TCP）
        /// </summary>
        public string SendCaptureCommandViaTcp(StringBuilder logContentBuilder, int _cameraPort, string cameraCode, string batchId, out bool isSuccess)
        {
            logContentBuilder.Append($"SendCaptureCommandViaTcp指令ID：{DateTime.Now.ToString("yyyy-MM-dd HH:ss:mm")}，batchId:{batchId}，_cameraIp：{_cameraIp}，_cameraPort：{_cameraPort}，_maxWaitTimeMs：{_maxWaitTimeMs}，cameraCode：{cameraCode}；");

            isSuccess = false;
            NetworkStream stream = null;
            try
            {
                // 1. 建立TCP连接
                _tcpClient = new TcpClient();
                _tcpClient.Connect(IPAddress.Parse(_cameraIp), _cameraPort);
                if (!_tcpClient.Connected)
                {
                    //MessageBox.Show("未连接到相机！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    logContentBuilder.Append("TCP连接失败；");
                    return "";
                }
                logContentBuilder.Append("TCP连接成功；");

                // 2. 构造自定义拍摄指令（无协议约定的字节格式）
                byte[] captureCmd = Encoding.Default.GetBytes(cameraCode); // 按相机手册修改

                // 3. 获取网络流并发送指令
                stream = _tcpClient.GetStream();
                stream.ReadTimeout = _maxWaitTimeMs;
                stream.Write(captureCmd, 0, captureCmd.Length);
                //MessageBox.Show("TCP拍摄指令发送成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                logContentBuilder.Append($"发送指令成功；");

                // 4. 可选：读取相机返回的确认数据
                byte[] response = new byte[1024];
                int readBytes = 0;
                try
                {
                    // 阻塞读取，最长等待3秒，有数据立即返回
                    readBytes = stream.Read(response, 0, response.Length);
                    logContentBuilder.Append($"实际读取字节数成功：{response.Length}；");
                }
                catch (IOException ex)
                {
                    // 捕获3秒超时异常
                    if (ex.Message.Contains("超时") || ex.Message.Contains("Timeout"))
                    {
                        logContentBuilder.Append($"等待{_maxWaitTimeMs / 1000}秒后超时；");
                        //MessageBox.Show($"等待{maxWaitTimeMs / 1000}秒后，相机仍未返回数据！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return "";
                    }
                    throw; // 其他IO异常正常抛出
                }

                if (readBytes > 0)
                {
                    string responseStr = Encoding.ASCII.GetString(response, 0, readBytes);
                    //MessageBox.Show($"相机返回：{responseStr}", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    logContentBuilder.Append($"相机原始返回数据：{responseStr}；");

                    string imagePath = ParseAndCombineImagePath(responseStr, out isSuccess);
                    logContentBuilder.Append($"最终图片路径：{imagePath}；");

                    bool isFileAvailable = WaitForFileAvailable(imagePath, 5000, 100, logContentBuilder);
                    logContentBuilder.Append($"图片是否可用：{isFileAvailable}；图片是否存在：{File.Exists(imagePath)}；");

                    return imagePath;
                    //MessageBox.Show($"拼接后的图片路径：\n{imagePath}", "路径拼接成功", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    //var newFilePath = FileCopyHelper.CopyFileToTodayFolder(imagePath);
                    //logContentBuilder.Append($"拷贝后图片路径：{newFilePath}；");
                }
                else
                    return "";
            }
            catch (Exception ex)
            {
                //MessageBox.Show($"TCP通讯失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                logContentBuilder.Append($"TCP通讯异常：{ex.Message}；");
                return "";
            }
            finally
            {
                // 释放资源
                stream?.Close(); // 先关闭流
                stream?.Dispose();
                _tcpClient?.Close();
                _tcpClient?.Dispose();
                _tcpClient = null;
                logContentBuilder.Append("TCP连接已释放；");
            }
        }

        /// <summary>
        /// 等待文件可用（解决文件被占用问题）
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <param name="maxWaitMs">最大等待时间(ms)</param>
        /// <param name="retryIntervalMs">重试间隔(ms)</param>
        /// <param name="log">日志构建器</param>
        /// <returns>文件是否可用</returns>
        private bool WaitForFileAvailable(string filePath, int maxWaitMs, int retryIntervalMs, StringBuilder log)
        {
            if (string.IsNullOrEmpty(filePath)) return false;

            int elapsedMs = 0;
            while (elapsedMs < maxWaitMs)
            {
                try
                {
                    // 尝试以读写方式打开文件，验证是否被占用
                    using (var fs = File.Open(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                    {
                        return true; // 打开成功，文件可用
                    }
                }
                catch (IOException)
                {
                    // 文件被占用，等待后重试
                    Thread.Sleep(retryIntervalMs);
                    elapsedMs += retryIntervalMs;
                }
                catch (Exception ex)
                {
                    log.Append($"等待文件可用时异常：{ex.Message}；");
                    return false;
                }
            }

            log.Append($"等待{maxWaitMs}ms后文件仍被占用：{filePath}；");
            return false;
        }
        /// <summary>
        /// 核心方法：解析相机返回字符串，拼接图片完整路径
        /// </summary>
        /// <param name="cameraResponse">相机原始返回字符串（如：1,1,1,2307241510024461-25-1-,1;）</param>
        /// <returns>拼接后的完整图片路径</returns>
        private string ParseAndCombineImagePath(string cameraResponse, out bool isSuccess)
        {
            isSuccess = false;
            try
            {
                // 步骤1：清洗原始字符串（去除分号、回车、换行、空字符、空格等）
                string cleanResponse = cameraResponse
                    .Trim(';', '\r', '\n', '\0', ' ') // 去除末尾的分号、回车换行、空字符
                    .Replace("\r", "")
                    .Replace("\n", "");

                // 步骤2：按逗号分割字符串，提取字段
                string[] fields = cleanResponse.Split(',');
                // 校验字段数量是否符合要求（必须是5个）
                if (fields.Length != 5)
                {
                    throw new ArgumentException($"返回数据格式错误，需包含5个字段，实际：{fields.Length}个");
                }

                // 步骤3：解析每个字段（转换为数字，方便映射）
                // 字段1：Project编号（0=Project_0，1=Project_1...）
                if (!int.TryParse(fields[0], out int projectNum))
                {
                    throw new ArgumentException($"Project编号解析失败：{fields[0]}");
                }
                // 字段2：Camera编号（1=Camera1，2=Camera2...）
                if (!int.TryParse(fields[1], out int cameraNum))
                {
                    throw new ArgumentException($"Camera编号解析失败：{fields[1]}");
                }
                // 字段3：图片类型（1=OKImages，2=NGImages）
                if (!int.TryParse(fields[2], out int imageTypeNum))
                {
                    throw new ArgumentException($"图片类型解析失败：{fields[2]}");
                }
                // 字段4：文件名（直接使用，如2307241510024461-25-1-）
                string fileNamePrefix = fields[3].Trim();
                if (string.IsNullOrEmpty(fileNamePrefix))
                {
                    throw new ArgumentException("文件前缀不能为空");
                }
                // 字段5：状态（仅校验，路径拼接不使用）
                if (!int.TryParse(fields[4], out int status))
                {
                    throw new ArgumentException($"状态解析失败：{fields[4]}");
                }
                isSuccess = status == 1;//1是ok,2是ng
                // 步骤4：映射字段到路径片段
                string projectFolder = $"Project_{projectNum}"; // Project_1
                string cameraFolder = $"Camera{cameraNum}";     // Camera1
                // 映射图片类型文件夹
                string imageTypeFolder = imageTypeNum switch
                {
                    1 => "OKImages",
                    2 => "NGImages",
                    3 => "grabImages",
                    _ => throw new ArgumentException($"不支持的图片类型编号：{imageTypeNum}（仅支持1=OK，2=NG，3=grabImages）")
                };
                // 拼接完整文件名（加.jpg后缀）
                string fullFileName = $"{fileNamePrefix}.jpg";

                // 步骤5：拼接完整路径（使用Path.Combine避免路径分隔符问题）
                string fullImagePath = Path.Combine(
                    _baseImagePath,
                    projectFolder,
                    cameraFolder,
                    "hisImages", // 固定文件夹
                    imageTypeFolder,
                    fullFileName
                );

                return fullImagePath;
            }
            catch (Exception ex)
            {
                //MessageBox.Show($"路径拼接失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw new Exception($"路径拼接失败：{ex.Message}");
            }
        }


        /// <summary>
        /// 切换工程
        /// </summary>
        /// <param name="logContentBuilder"></param>
        /// <param name="_cameraPort"></param>
        /// <param name="projectCode"></param>
        /// <returns></returns>
        public bool SendChangeProjectTcp(StringBuilder logContentBuilder, int _cameraPort, string projectCode)
        {
            logContentBuilder.Append($"SendChangeProjectTcp指令ID：{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}，_cameraIp：{_cameraIp}，_cameraPort：{_cameraPort}，_maxWaitTimeMs：{_maxWaitTimeMs}，projectCode：{projectCode}；");

            NetworkStream stream = null;
            try
            {
                // 1. 建立TCP连接
                _tcpClient = new TcpClient();
                _tcpClient.Connect(IPAddress.Parse(_cameraIp), _cameraPort);
                if (!_tcpClient.Connected)
                {
                    //MessageBox.Show("未连接到相机！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    logContentBuilder.Append("TCP连接失败；");
                    return false;
                }
                logContentBuilder.Append("TCP连接成功；");

                // 2. 构造自定义拍摄指令（无协议约定的字节格式）
                byte[] captureCmd = Encoding.Default.GetBytes(projectCode);

                // 3. 获取网络流并发送指令
                  stream = _tcpClient.GetStream();
                stream.ReadTimeout = _maxWaitTimeMs;
                stream.Write(captureCmd, 0, captureCmd.Length);
                //MessageBox.Show("TCP拍摄指令发送成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                logContentBuilder.Append($"发送指令成功；");
                return true;
            }
            catch (Exception ex)
            {
                //MessageBox.Show($"TCP通讯失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                logContentBuilder.Append($"TCP通讯异常：{ex.Message}；");
                return false;
            }
            finally
            {
                // 释放资源
                stream?.Close();
                stream?.Dispose();
                _tcpClient?.Close();
                _tcpClient?.Dispose();
                _tcpClient = null;
                logContentBuilder.Append("TCP连接已释放；");
            }
        }

    }
}
