
using Dapper.Contrib.Extensions;
using ElectricalApp;

/// <summary>
/// 线束配置实体类
/// </summary>
[Table("Parameter")]
public class ParameterModel: BaseModel
{
    /// <summary>
    /// 线束名称
    /// </summary>
    public string HarnessName { get; set; }

    /// <summary>
    /// 规格
    /// </summary>
    public string Spec { get; set; }

    /// <summary>
    /// 相机状态（0:关闭, 1:开启）
    /// </summary>
    public bool CameraStatus { get; set; }

    /// <summary>
    /// 电流检测背景图片路径
    /// </summary>
    public string BgImagePath { get; set; }

    // ========== 主驾驶侧 ==========
    /// <summary>
    /// 主驾化妆灯电流检测开关
    /// </summary>
    public bool IsDrvVanityCurrEnabled { get; set; } = true;

    /// <summary>
    /// 主驾化妆灯电流上限(uA)
    /// </summary>
    public decimal DrvVanityCurrUp { get; set; }

    /// <summary>
    /// 主驾化妆灯电流下限(uA)
    /// </summary>
    public decimal DrvVanityCurrLow { get; set; }

    /// <summary>
    /// 主驾阅读灯电流检测开关
    /// </summary>
    public bool IsDrvReadingCurrEnabled { get; set; } = true;

    /// <summary>
    /// 主驾阅读灯电流上限(mA)
    /// </summary>
    public decimal DrvReadingCurrUp { get; set; }

    /// <summary>
    /// 主驾阅读灯电流下限(mA)
    /// </summary>
    public decimal DrvReadingCurrLow { get; set; }

    // ========== 副驾驶侧 ==========
    /// <summary>
    /// 副驾化妆灯电流检测开关
    /// </summary>
    public bool IsPassVanityCurrEnabled { get; set; } = true;

    /// <summary>
    /// 副驾化妆灯电流上限(uA)
    /// </summary>
    public decimal PassVanityCurrUp { get; set; }

    /// <summary>
    /// 副驾化妆灯电流下限(uA)
    /// </summary>
    public decimal PassVanityCurrLow { get; set; }

    /// <summary>
    /// 副驾传感器电阻上限(kΩ)
    /// </summary>
    public decimal PassSensorResUp { get; set; }

    /// <summary>
    /// 副驾传感器电阻下限(kΩ)
    /// </summary>
    public decimal PassSensorResLow { get; set; }

    /// <summary>
    /// 副驾阅读灯电流检测开关
    /// </summary>
    public bool IsPassReadingCurrEnabled { get; set; } = true;

    /// <summary>
    /// 副驾阅读灯电流上限(mA)
    /// </summary>
    public decimal PassReadingCurrUp { get; set; }

    /// <summary>
    /// 副驾阅读灯电流下限(mA)
    /// </summary>
    public decimal PassReadingCurrLow { get; set; }

    // ========== 新增检测项 ==========
    /// <summary>
    /// 主阅读灯电流检测开关
    /// </summary>
    public bool IsMainReadingCurrEnabled { get; set; } = true;

    /// <summary>
    /// 主阅读灯电流上限(mA)
    /// </summary>
    public decimal MainReadingCurrUp { get; set; }

    /// <summary>
    /// 主阅读灯电流下限(mA)
    /// </summary>
    public decimal MainReadingCurrLow { get; set; }

    /// <summary>
    /// USB模块电流检测开关
    /// </summary>
    public bool IsUsbCurrEnabled { get; set; } = true;

    /// <summary>
    /// USB模块电流上限(mA)
    /// </summary>
    public decimal UsbCurrUp { get; set; }

    /// <summary>
    /// USB模块电流下限(mA)
    /// </summary>
    public decimal UsbCurrLow { get; set; }
     
}