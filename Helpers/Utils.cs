using System;
using System.Collections.Generic;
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
        public const int DelaySendChangeProjectTcp = 2000 * 10;//切换拍照设备需要等待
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
