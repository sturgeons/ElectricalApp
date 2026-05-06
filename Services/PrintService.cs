using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectricalApp
{
    internal class PrintService
    {

        private readonly BaseRepository<PrintRecordModel> _printRecord = new BaseRepository<PrintRecordModel>();

        string CheckResultCode(string fixed7Digits, string productCode, int year, int dayOfYear, int dailySerial)
        {
            int i = 0;
            string barcode = "";

            while (i < Utils.MaxWhileCount)
            {
                i++;
                try
                {
                    barcode = BarCodeHelper.GenerateBarcode(fixed7Digits, productCode, year, dayOfYear, dailySerial);
                    if (string.IsNullOrEmpty(barcode))
                    {
                        dailySerial++;
                        continue;
                    }
                    int ext = _printRecord.Count($" ResultCode='{barcode}'  ");
                    if (ext == 0)
                        break;

                    dailySerial++;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(ex);
                    dailySerial++;
                }
            }
            if (i >= Utils.MaxWhileCount)
            {
                LogHelper.Log($"条码循环{Utils.MaxWhileCount}次生成还是重复{barcode}，参数fixed7Digits:{fixed7Digits},year:{year},dayOfYear:{dayOfYear},dailySerial:{dailySerial}");
                barcode = "";
            }

            return barcode;
        }

        /// <summary>
        /// 打印
        /// </summary> 
        /// <param name="dailySerial">当日流水码（0开始，转36进制后占3位）</param>
        /// <param name="barCodeData">二维码信息</param>
        public bool Print(int dailySerial, BarCodeModel barCodeData, out string resultCode)
        {
            resultCode = "";
            StringBuilder log = new StringBuilder();
            try
            {
                if (barCodeData == null)
                {
                    LogHelper.Log("Print：BarCodeModel 为空");
                    return false;
                }

                var roof = barCodeData.RoofCode?.Trim() ?? "";
                var factory = barCodeData.FactoryCode?.Trim() ?? "";
                var productCode = barCodeData.ProductCode?.Trim() ?? "";
                // 1-7位固定值（含中间空格共 7 字符，与 BarCodeHelper 约定一致）
                string fixed7Digits = roof + " " + factory;
                if (fixed7Digits.Length != 7)
                {
                    LogHelper.Log($"Print：顶棚代号+空格+工厂代号须共7位，当前 length={fixed7Digits.Length}，内容=[{fixed7Digits}]");
                    return false;
                }

                if (productCode.Length != 1)
                {
                    LogHelper.Log($"Print：产品代号须为1位，当前=[{productCode}]");
                    return false;
                }

                // 1-7位固定值
                //string fixed7Digits = txtRoofCode.Text.Trim() + " " + txtFactoryCode.Text.Trim() + txtProductCode.Text.Trim();
                int year = DateTime.Now.Year;                      // 年份（26=1、27=2、28=3...）
                int dayOfYear = DateTime.Now.DayOfYear;                // 年积日（1-365）
                //int dailySerial = 500;              // 当日流水码（0开始，转36进制后占3位）
                // 生成条形码
                //string barcode = BarCodeHelper.GenerateBarcode(fixed7Digits.Replace(" ", ""), year, dayOfYear, dailySerial);
                string barcode = CheckResultCode(fixed7Digits, productCode, year, dayOfYear, dailySerial);
                if (string.IsNullOrEmpty(barcode))
                {
                    LogHelper.Log("Print：未能生成唯一条码（规则/流水/重复校验），请检查顶棚代号+工厂代号7位、产品代号1位及 BarCodeHelper 年份规则。");
                    return false;
                }

                // 先写入 out，避免打印机故障导致测试记录 ResultCode 为空
                resultCode = barcode;

                // 3. 定义需要替换的字段和对应的值（键为占位符名称，值为替换后的内容）
                Dictionary<string, string> replaceDict = new Dictionary<string, string>()
                {
                    { "partno", barCodeData.Name ?? "" },//产品名称
                    { "code", barcode },//二维码
                    { "part_code", barCodeData.RoofCode ?? "" },//顶棚代号
                    { "supplier_code", barCodeData.FactoryCode ?? "" },//工厂代号
                    { "code_l", fixed7Digits },//二维码左
                    { "code_r", barcode.Length > 7 ? barcode.Substring(7) : "" },//条码右
                    { "tac", barCodeData.CertNo ?? "" },//型式验证码
                    { "YYYY", DateTime.Now.ToString("yyyy") },
                    { "MM", DateTime.Now.ToString("MM") },
                    { "DD", DateTime.Now.ToString("dd") }
                };

                // 4. 读取模板并替换字段
                string resultContent = new TemplateService().ReplaceTemplateFields(replaceDict);

                // 5. 先入库占用条码，再发打印机（打印机失败时测试记录仍应有条码）
                var insertId = _printRecord.Insert(new PrintRecordModel
                {
                    CertNo = barCodeData.CertNo,
                    FactoryCode = barCodeData.FactoryCode,
                    Name = barCodeData.Name,
                    ParameterId = barCodeData.ParameterId,
                    ProductCode = barCodeData.ProductCode,
                    ResultCode = barcode,
                    RoofCode = barCodeData.RoofCode,
                });
                if (insertId <= 0)
                {
                    LogHelper.Log($"Print：条码{barcode}插入 PrintRecord 失败");
                    resultCode = "";
                    return false;
                }

                var bl = new PrinterHelper().PrintText(resultContent, log);
                if (!bl)
                    LogHelper.Log($"Print：条码{barcode}已入库，但打印机TCP发送失败，请检查 PrinterIp/PrinterPort 与打印机。详情：{log}");

                return bl;
            }
            catch (Exception ex)
            {
                log.Append($"{ex.Message}");
                resultCode = "";
                return false;
            }
            finally
            {

                var logInfo = log.ToString();
                if (!string.IsNullOrEmpty(logInfo))
                    LogHelper.Log(logInfo);
            }
        }

    }
}
