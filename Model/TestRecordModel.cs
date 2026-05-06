 
using Dapper.Contrib.Extensions;
using ElectricalApp;

/// <summary>
/// 测试实体类
/// </summary>
[Table("TestRecord")]
public class TestRecordModel : BaseModel
{
    /// <summary>
    /// 线束名称
    /// </summary>
    public string HarnessName { get; set; }

    /// <summary>
    /// 参数id
    /// </summary>
    public long ParameterId { get; set; }

    /// <summary>
    /// 二维码id
    /// </summary>
    public long BarCodeId { get; set; }

    /// <summary>
    /// 条码名称
    /// </summary>
    public string BarCodeName { get; set; }

    // ========== 主驾驶侧 ==========
    /// <summary>
    /// 主驾化妆灯电流值(uA)
    /// </summary>
    public decimal DrvVanityCurr { get; set; } 

    /// <summary>
    /// 主驾传感器电阻值(kΩ)
    /// </summary>
    public decimal DrvSensorRes { get; set; }

    /// <summary>
    /// 主驾阅读灯电流值(mA)
    /// </summary>
    public decimal DrvReadingCurr { get; set; }

    // ========== 副驾驶侧 ==========
    /// <summary>
    /// 副驾化妆灯电流值(uA)
    /// </summary>
    public decimal PassVanityCurr { get; set; }

    /// <summary>
    /// 副驾阅读灯电流值(mA)
    /// </summary>
    public decimal PassReadingCurr { get; set; }

    /// <summary>
    /// 主阅读灯电流值(mA)
    /// </summary>
    public decimal MainReadingCurr { get; set; }

    /// <summary>
    /// USB模块电流值(mA)
    /// </summary>
    public decimal UsbCurr { get; set; }

    /// <summary>
    /// 电流结果（OK/NOK）
    /// </summary>
    public bool IsCurrentOK { get; set; }

    /// <summary>
    /// 视觉1（OK/NOK）
    /// </summary>
    public bool IsVision1OK { get; set; }

    /// <summary>
    /// 视觉2（OK/NOK）
    /// </summary>
    public bool IsVision2OK { get; set; }

    /// <summary>
    /// 视觉1检测图片
    /// </summary>
    public string Vision1Path { get; set; }

    /// <summary>
    /// 视觉2检测图片
    /// </summary>
    public string Vision2Path { get; set; }

    /// <summary>
    /// 最终检测结果
    /// </summary>

    public bool IsResultOK { get; set; }

    /// <summary>
    /// 规则信息
    /// </summary>
    public string Rule { get; set; }

    /// <summary>
    /// 相机程序（如：J01有窗）
    /// </summary>
    public string CameraProgram { get; set; }
    public string BatchId { get; set; }

    /// <summary>
    /// 生成条形码
    /// </summary>
    public string ResultCode { get; set; }
}