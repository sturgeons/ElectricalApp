
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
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

        /// <summary>当前仍连接、可接收广播的客户端（与接收测量指令共用同一连接）</summary>
        private readonly List<TcpSubscriber> _broadcastSubscribers = new();
        private readonly object _broadcastLock = new();

        // 定义事件，通知外部有电流检测请求
        public event EventHandler<CurrentRequestDto> CurrentTestReceived;

        /// <summary>收到 action=reset 时触发，由主窗体将界面复位为 NC</summary>
        public event EventHandler? UiResetRequested;

        /// <summary>
        /// 向所有已连接本端口的客户端发送测量状态 JSON（UTF-8，每帧一行 JSON）
        /// </summary>
        public Task BroadcastMeasurementStatusAsync(string status, string statusText, string? batchId = null, string? detail = null)
        {
            return Task.Run(() => BroadcastMeasurementStatus(status, statusText, batchId, detail));
        }

        private void BroadcastMeasurementStatus(string status, string statusText, string? batchId, string? detail)
        {
            var dto = new MeasurementBroadcastDto
            {
                Status = status,
                StatusText = statusText,
                Timestamp = DateTime.Now.ToString("o"),
                BatchId = batchId,
                Detail = detail
            };
            var json = JsonConvert.SerializeObject(dto) + "\n";
            var payload = Encoding.UTF8.GetBytes(json);

            List<TcpSubscriber> snapshot;
            lock (_broadcastLock)
                snapshot = _broadcastSubscribers.ToList();

            foreach (var sub in snapshot)
            {
                try
                {
                    if (!sub.Client.Connected) continue;
                    lock (sub.SendLock)
                    {
                        var stream = sub.Client.GetStream();
                        stream.Write(payload, 0, payload.Length);
                        stream.Flush();
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Log($"广播测量状态发送失败：{sub.Client.Client?.RemoteEndPoint} {ex.Message}");
                }
            }
        }

        private void SubscribeBroadcastClient(TcpSubscriber sub)
        {
            lock (_broadcastLock)
                _broadcastSubscribers.Add(sub);
        }

        private void UnsubscribeBroadcastClient(TcpSubscriber sub)
        {
            lock (_broadcastLock)
                _broadcastSubscribers.Remove(sub);
        }

        private sealed class TcpSubscriber
        {
            public TcpClient Client { get; }
            public object SendLock { get; } = new();
            public TcpSubscriber(TcpClient client) => Client = client;
        }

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
        /// 监听 0.0.0.0 时同时接受 IPv4 与 IPv6。指定了具体 IP 时只听该地址。
        /// </summary>
        TcpListener CreateListener(out bool dualStack)
        {
            dualStack = false;
            if (!IPAddress.TryParse(_listenIp, out var ip))
                ip = IPAddress.Any;

            bool wantAll = ip.Equals(IPAddress.Any) || ip.Equals(IPAddress.IPv6Any);
            if (!wantAll)
                return new TcpListener(ip, _listenPort);

            try
            {
                var listener = new TcpListener(IPAddress.IPv6Any, _listenPort);
                listener.Server.DualMode = true;
                dualStack = true;
                return listener;
            }
            catch (Exception ex)
            {
                LogHelper.Log($"IPv6 双栈监听失败，退回只听 IPv4 {_listenIp}:{_listenPort}。Node-RED 不要填 localhost，请填 127.0.0.1。{ex.Message}");
                return new TcpListener(IPAddress.Any, _listenPort);
            }
        }

        string DescribeListening(bool dualStack)
        {
            var lan = string.Join("、", LocalIPv4Addresses());
            if (string.IsNullOrEmpty(lan))
                lan = "未发现网卡 IPv4";

            if (dualStack)
                return $"TCP {_listenPort} 已打开（IPv4 0.0.0.0 和 IPv6 ::）。Node-RED 本机请连接 127.0.0.1 端口 {_listenPort}，不要填 localhost；其他电脑请连接 {lan}，并在 Windows 防火墙放行入站 TCP {_listenPort}。";

            return $"TCP {_listenPort} 已打开，只监听 {_listenIp}。Node-RED 必须连接这个地址。本机网卡：{lan}。若连接超时，请放行防火墙入站 TCP {_listenPort}。";
        }

        static IEnumerable<string> LocalIPv4Addresses()
        {
            var ips = new List<string>();
            try
            {
                foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up)
                        continue;
                    if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback)
                        continue;
                    foreach (var ua in ni.GetIPProperties().UnicastAddresses)
                    {
                        if (ua.Address.AddressFamily == AddressFamily.InterNetwork)
                            ips.Add(ua.Address.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log($"读取本机 IPv4 失败：{ex.Message}");
            }
            return ips.Distinct();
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
                // 0.0.0.0 只绑 IPv4。Node-RED 填 localhost 会优先连 ::1，必须双栈监听。
                bool dualStack = false;
                _tcpListener = CreateListener(out dualStack);
                _tcpListener.Start();
                _isListening = true;

                _cts?.Cancel();
                _cts?.Dispose();
                _cts = new CancellationTokenSource(); // 重置取消令牌

                LogHelper.Log(DescribeListening(dualStack));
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
            var subscriber = new TcpSubscriber(client);
            SubscribeBroadcastClient(subscriber);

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
                        var req = JsonConvert.DeserializeObject<CurrentRequestDto>(receivedData.Trim());
                        if (req == null)
                            continue;

                        if (string.Equals(req.action, Utils.TcpActionReset, StringComparison.OrdinalIgnoreCase))
                        {
                            UiResetRequested?.Invoke(this, EventArgs.Empty);
                            continue;
                        }

                        if (req.action == Utils.CurrentStart)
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
                UnsubscribeBroadcastClient(subscriber);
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

