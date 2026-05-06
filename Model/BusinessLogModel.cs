using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper.Contrib.Extensions;

namespace ElectricalApp
{

    /// <summary>
    /// 业务日志表
    /// </summary>
    [Table("BusinessLog")]
    public class BusinessLogModel
    {
        [ExplicitKey]
        public string Id { get; set; }

        /// <summary>
        /// 业务编号
        /// </summary>
        public string BusinessId { get; set; }

        /// <summary>
        /// 日志
        /// </summary>
        public string Log { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
         
    }
}

