using System.Text;
using log4net;
using log4net.Config;
using Newtonsoft.Json;
using ElectricalApp.Helpers;

namespace ElectricalApp
{
    internal static class Program
    {

        private static TcpListenerService _tcpListenerService;
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // 检查并更新数据库结构
            DbMigrationHelper.EnsureDatabaseSchema();


            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            string assemblyFilePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
            string assemblyDirPath = System.IO.Path.GetDirectoryName(assemblyFilePath);
            string configFilePath = assemblyDirPath + "\\log4net.config";
            //��־����
            XmlConfigurator.Configure(new System.IO.FileInfo(configFilePath));

            Home mainForm = new Home();
            _ = mainForm.Handle;

            StringBuilder logContentBuilder = new StringBuilder();
            bool isListenerStarted = false;

            try
            {
                _tcpListenerService = new TcpListenerService();
                _tcpListenerService.CurrentTestReceived += TcpListenerService_CurrentTestReceived;

                var listenTask = _tcpListenerService.StartListeningAsync();

                isListenerStarted = true;
                logContentBuilder.Append("TCP���������ʼ���ɹ��������������");

                _ = listenTask.ContinueWith(t =>
                {
                    if (t.Exception != null)
                    {
                        string error = $"�������������쳣��{t.Exception.InnerException?.Message}";
                        logContentBuilder.Append(error);
                    }
                }, TaskContinuationOptions.OnlyOnFaulted);

            }
            catch (Exception ex)
            {
                logContentBuilder.Append($"TCP������������ʧ�ܣ�{ex.Message}");

                MessageBox.Show(logContentBuilder.ToString(), "��������ʧ��", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // ֱ���˳���������������
            }
            finally
            {
                var log = logContentBuilder.ToString();
                if (!string.IsNullOrEmpty(log))
                    LogHelper.Log(log);
            }


            if (isListenerStarted)
            {

                LogHelper.Log("ϵͳ�����ɹ�������");
              
                // ����ر�ʱֹͣ����
                mainForm.FormClosed += (s, e) =>
                {
                    _tcpListenerService?.Dispose();
                };
                Application.Run(mainForm); // ��ȷ����Ϣѭ�����رմ����ִ�к����߼�

            }
        }

        ///����TCP�����ָ���¼����л���UI�߳�ִ��  
        private static void TcpListenerService_CurrentTestReceived(object sender, CurrentRequestDto e)
        {
            if (Home.Instance == null || Home.Instance.IsDisposed)
            {
                LogHelper.Log("������δ��ʼ�������ͷţ��޷���������");
                return;
            }
            if (!Home.Instance.IsHandleCreated)
            {
                LogHelper.Log("����������δ����������ǿ�ƴ�������������" + JsonConvert.SerializeObject(e));
                // ǿ�ƴ������
                _ = Home.Instance.Handle;
                // �ٴμ�飬��ʧ�����¼��־
                if (!Home.Instance.IsHandleCreated)
                {
                    LogHelper.Log("ǿ�ƴ������ʧ�ܣ���������������");
                    return;
                }
            }

            try
            {
                if (Home.Instance.InvokeRequired)
                {
                    // �첽���ñ������������߳�
                    Home.Instance.BeginInvoke(new Action(() =>
                    {
                        try
                        {
                            Home.Instance.Testing(e);
                        }
                        catch (Exception ex)
                        {
                            LogHelper.Log($"ִ��Testing�����쳣��{ex.Message}\n{ex.StackTrace}");
                        }
                    }), null);
                }
                else
                {
                    Home.Instance.Testing(e);
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log($"���̵߳���UI�쳣��{ex.Message}\n{ex.StackTrace}");
            }

        }


    }
}