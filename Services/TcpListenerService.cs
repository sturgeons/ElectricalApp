
using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Newtonsoft.Json;

namespace ElectricalApp
{

    /// <summary>
    /// TCP 监听服务类（可直接集成到 WinForms 程序）
    /// </summary>
    public class TcpListenerService : IDisposable
    {
        // 监听配置
        private TcpListener _tcpListener;
        private CancellationTokenSource _cts; // 取消令牌，用于停止服务
        private readonly string _listenIp;    // 监听IP（0.0.0.0 表示监听所有网卡）
        private readonly int _listenPort;     // 监听端口
        private bool _isListening;            // 是否正在监听
        private bool _disposed = false;


        // 定义事件，通知外部有电流检测请求
        public event EventHandler<CurrentRequestDto> CurrentTestReceived;

        /// <summary>
        /// 初始化TCP监听服务
        /// </summary> 
        public TcpListenerService()
        {
            _listenIp = ConfigurationManager.AppSettings["ListenIp"] ?? "0.0.0.0";
            _listenPort = int.TryParse(ConfigurationManager.AppSettings["ListenPort"], out int port) ? port : 9100;
            _cts = new CancellationTokenSource();
        }

        /// <summary>
        /// 启动TCP监听服务
        /// </summary>
        public async Task StartListeningAsync()
        {
            var baseLog = $"_listenIp：{_listenIp}，_listenPort：{_listenPort}；";
            if (_isListening)
            {
                LogHelper.Log($"TCP监听服务已在运行，无需重复启动：{baseLog}");
                return;
            }

            try
            {
                // 初始化监听器
                IPAddress ipAddress = IPAddress.Parse(_listenIp);
                _tcpListener = new TcpListener(ipAddress, _listenPort);
                _tcpListener.Start();
                _isListening = true;

                _cts?.Cancel();
                _cts?.Dispose();
                _cts = new CancellationTokenSource(); // 重置取消令牌


                LogHelper.Log($"TCP监听服务已启动：{baseLog}");

                // 异步循环监听客户端连接
                while (!_cts.Token.IsCancellationRequested)
                {
                    try
                    {
                        // 等待客户端连接（可取消）
                        TcpClient client = await _tcpListener.AcceptTcpClientAsync(_cts.Token);
                        string clientIp = ((IPEndPoint)client.Client.RemoteEndPoint).ToString();
                        LogHelper.Log($"客户端已连接：{clientIp}；{baseLog}");

                        // 单独处理该客户端的消息（避免阻塞主监听）
                        _ = HandleClientCommunicationAsync(client, _cts.Token);
                    }
                    catch (OperationCanceledException)
                    {
                        LogHelper.Log($"主动停止监听：{baseLog}");
                        break;
                    }
                    catch (Exception ex)
                    {
                        LogHelper.Log($"等待客户端连接异常：{ex.Message}，{baseLog}");
                        await Task.Delay(1000); // 异常后延迟1秒再重试
                    }
                    LogHelper.Log($"持续监听着：{baseLog}");
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log($"TCP监听服务启动失败：{ex.Message}，{baseLog}");
                StopListening();
                throw;
            }
        }

        /// <summary>
        /// 处理单个客户端的通信（接收数据）
        /// </summary>
        /// <param name="client">客户端连接</param>
        /// <param name="token">取消令牌</param>
        private async Task HandleClientCommunicationAsync(TcpClient client, CancellationToken token)
        {
            NetworkStream stream = null;
            string clientIp = ((IPEndPoint)client.Client.RemoteEndPoint).ToString();
            try
            {
                stream = client.GetStream();
                byte[] buffer = new byte[4096]; // 接收缓冲区（可根据数据大小调整）

                LogHelper.Log($"IsCancellationRequested：{!token.IsCancellationRequested}，连接状态：{client.Connected}");
                // 循环接收客户端数据
                while (!token.IsCancellationRequested && client.Connected)
                {
                    int bytesRead;
                    try
                    {
                        bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length, token);
                    }
                    catch (TimeoutException)
                    {
                        LogHelper.Log($"超时继续循环，等待下一次数据：{clientIp}");
                        continue;
                    }

                    if (bytesRead == 0)
                    {
                        LogHelper.Log($"客户端断开连接：{clientIp}");
                        break;
                    }

                    string receivedData = Encoding.GetEncoding("GBK").GetString(buffer, 0, bytesRead);

                    LogHelper.Log($"收到数据：{receivedData}，连接状态：{client.Connected}");
                    try
                    {

                        var req = JsonConvert.DeserializeObject<CurrentRequestDto>(receivedData);
                        if (req != null && req.action == Utils.CurrentStart)
                            CurrentTestReceived?.Invoke(this, req);
                    }
                    catch (Exception ex)
                    {
                        LogHelper.Log($"解析数据异常：{ex.Message}；数据：{receivedData}");
                    }
                }
            }
            catch (IOException ex)
            {
                LogHelper.Log($"客户端通信异常（连接断开）：{ex.Message}");
            }
            catch (Exception ex)
            {
                LogHelper.Log($"客户端通信异常 ：{ex.Message}");
            }
            finally
            {
                // 释放资源
                stream?.Dispose();
                if (client.Connected) client.Close();
                client?.Dispose();
            }
        }


        /// <summary>
        /// 停止TCP监听服务
        /// </summary>
        public void StopListening()
        {
            if (!_isListening || _disposed) return;

            try
            {
                _cts.Cancel(); // 取消异步操作
                _tcpListener?.Stop(); // 停止监听器
                _isListening = false;

                LogHelper.Log($"TCP监听服务已停止");
            }
            catch (Exception ex)
            {
                LogHelper.Log($"停止TCP监听服务异常：{ex.Message}");
            }
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed) return;

            if (disposing)
            {
                // 释放托管资源
                _cts?.Cancel();
                _tcpListener?.Stop();
                _cts?.Dispose();
            }

            // 标记已释放
            _disposed = true;
            _isListening = false;
        }

        // 析构函数：防止未手动Dispose时的资源泄漏
        ~TcpListenerService()
        {
            Dispose(false);
        }
    }
}

