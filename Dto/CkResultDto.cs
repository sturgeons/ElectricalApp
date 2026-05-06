using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectricalApp
{
    public class CkResultDto
    {
        /// <summary>
        /// 检测类型
        /// </summary>
        public CkResultType CkResultType { get; set; }
        /// <summary>
        /// 检测是否成功
        /// </summary>
        public bool IsSuccess { get; set; }
        /// <summary>
        /// 图片路径
        /// </summary>
        public string ImaPath { get; set; }
        /// <summary>
        /// 日志
        /// </summary>
        public string Log { get; set; }
    }
}
