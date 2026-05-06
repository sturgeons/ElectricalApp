using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectricalApp
{
    internal static class Utils
    {
        public static string GetId() => Guid.NewGuid().ToString("N");
        public const int DefaultPageSize = 20;
        public const string CurrentStart = "start_measuring";//启动测试命令
        /// <summary>TCP JSON：复位主界面检测状态为 NC（9202）</summary>
        public const string TcpActionReset = "reset";
        /// <summary>切换视觉工程后等待时间(毫秒)，见 App.config ChangeProjectDelayMs</summary>
        public static int ChangeProjectDelayMs =>
            int.TryParse(ConfigurationManager.AppSettings["ChangeProjectDelayMs"], out int ms) && ms >= 0 ? ms : 3000;
        [Obsolete("请使用 ChangeProjectDelayMs")]
        public static int DelaySendChangeProjectTcp => ChangeProjectDelayMs;
        public const int MaxWhileCount = 10;

        public static DataGridViewTextBoxColumn CreateHeaderText(string ename, string cname, int width = 195, bool isReadOnly = true, bool isVisible = true)
        {

            var col = new DataGridViewTextBoxColumn
            {
                Name = ename, // 列名称 
                DataPropertyName = ename, // 绑定实体的属性名 
                HeaderText = cname, // 中文表头
                Width = width, // 列宽
                ReadOnly = isReadOnly,// 设为只读，防止用户编辑
                Visible = isVisible,
            };
            return col;
        }

    }
}
