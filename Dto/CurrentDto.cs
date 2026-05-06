using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ElectricalApp
{
    public class CurrentRequestDto
    {
        public string action { get; set; }
        public decimal usb { get; set; }
        /// <summary>
        /// 主驾驶侧阅读灯
        /// </summary>
        [JsonProperty("driver_read_light")]
        public decimal driver_reading_light { get; set; }
        /// <summary>
        /// 副驾驶侧阅读灯
        /// </summary>
        [JsonProperty("passenger_read_light")]
        public decimal passenger_reading_light { get; set; }
        /// <summary>
        /// 主驾驶侧化妆灯
        /// </summary>
        [JsonProperty("driver_vanity_light")]
        public decimal driver_vanity_light { get; set; }
        /// <summary>
        /// 副驾驶侧化妆灯
        /// </summary>
        [JsonProperty("passenger_vanity_light")]
        public decimal passenger_vanity_light { get; set; }

        /// <summary>
        /// 主阅读灯电流
        /// </summary>
        [JsonProperty("main_read_light")]
        public decimal main_read_light { get; set; }

        /// <summary>
        /// USB模块电流
        /// </summary>
        [JsonProperty("msg_payload_USB")]
        public decimal msg_payload_USB { get; set; }

    }
}
