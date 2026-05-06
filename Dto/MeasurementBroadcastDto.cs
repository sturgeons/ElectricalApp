using Newtonsoft.Json;

namespace ElectricalApp
{
    /// <summary>
    /// 向监听端口(如9202)已连接客户端广播的测量状态 JSON
    /// </summary>
    public class MeasurementBroadcastDto
    {
        public const string MessageType = "measurement_status";

        /// <summary>固定为 measurement_status，便于客户端识别</summary>
        [JsonProperty("type")]
        public string Type { get; set; } = MessageType;

        /// <summary>measuring | pass | fail</summary>
        [JsonProperty("status")]
        public string Status { get; set; } = "";

        /// <summary>测量中 | 合格 | 不合格</summary>
        [JsonProperty("statusText")]
        public string StatusText { get; set; } = "";

        /// <summary>本地时间 ISO8601</summary>
        [JsonProperty("timestamp")]
        public string Timestamp { get; set; } = "";

        /// <summary>本次检测批次号</summary>
        [JsonProperty("batchId", NullValueHandling = NullValueHandling.Ignore)]
        public string? BatchId { get; set; }

        /// <summary>失败时的简要说明</summary>
        [JsonProperty("detail", NullValueHandling = NullValueHandling.Ignore)]
        public string? Detail { get; set; }
    }

    /// <summary>status 字段常量</summary>
    public static class MeasurementBroadcastStatus
    {
        public const string Measuring = "measuring";
        public const string Pass = "pass";
        public const string Fail = "fail";
    }
}
