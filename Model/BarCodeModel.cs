using Dapper.Contrib.Extensions;
using ElectricalApp;

/// <summary>
/// 二维码实体类
/// </summary>
[Table("BarCode")]
public class BarCodeModel: BaseModel
{
    /// <summary>
    /// 名称
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 参数id
    /// </summary>
    public long ParameterId { get; set; }

    /// <summary>
    /// 顶棚代号
    /// </summary>
    public string RoofCode { get; set; }

    /// <summary>
    /// 工厂代号
    /// </summary>
    public string FactoryCode { get; set; }

    /// <summary>
    /// 产品代号
    /// </summary>
    public string ProductCode { get; set; }

    /// <summary>
    /// 行驶认证号
    /// </summary>
    public string CertNo { get; set; }

    /// <summary>
    /// 相机程序（如：J01有窗）
    /// </summary>
    public string CameraProgram { get; set; }

}