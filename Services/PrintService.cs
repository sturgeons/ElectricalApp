using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;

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
        public bool Print(int dailySerial, BarCodeModel barCodeData,out string resultCode)
        {
            resultCode = "";
            StringBuilder log = new StringBuilder();
            try
            {
                // 1-7位固定值
                //string fixed7Digits = txtRoofCode.Text.Trim() + " " + txtFactoryCode.Text.Trim() + txtProductCode.Text.Trim();
                string fixed7Digits = barCodeData.RoofCode.Trim() + " " + barCodeData.FactoryCode.Trim();
                int year = DateTime.Now.Year;                      // 年份（26=1、27=2、28=3...）
                int dayOfYear = DateTime.Now.DayOfYear;                // 年积日（1-365）
                //int dailySerial = 500;              // 当日流水码（0开始，转36进制后占3位）
                // 生成条形码
                //string barcode = BarCodeHelper.GenerateBarcode(fixed7Digits.Replace(" ", ""), year, dayOfYear, dailySerial);
                string barcode = CheckResultCode(fixed7Digits, barCodeData.ProductCode.Trim(), year, dayOfYear, dailySerial);
                if (string.IsNullOrEmpty(barcode))
                    return false;

                // 3. 定义需要替换的字段和对应的值（键为占位符名称，值为替换后的内容）
                Dictionary<string, string> replaceDict = new Dictionary<string, string>()
                {
                    { "partno", barCodeData.Name },//产品名称
                    { "code", barcode },//二维码
                    { "part_code", barCodeData.RoofCode },//顶棚代号
                    { "supplier_code", barCodeData.FactoryCode },//工厂代号
                    { "code_l", fixed7Digits },//二维码左
                    { "code_r", barcode.Substring(7) },//条码右
                    { "tac", barCodeData.CertNo },//型式验证码
                    { "YYYY", DateTime.Now.ToString("yyyy") },
                    { "MM", DateTime.Now.ToString("MM") },
                    { "DD", DateTime.Now.ToString("dd") }
                };

                // 4. 读取模板并替换字段
                string resultContent = new TemplateService().ReplaceTemplateFields(replaceDict);

                //string printContent =
                //    "测试TCP打印\n" +
                //    "Hello World！\n" +
                //    "IP: 192.168.0.103\n" +
                //    "端口: 9100\n" +
                //    "\x0C"; // 打印并走纸（ESC/POS指令，多数小票机支持）

                var bl = new PrinterHelper().PrintText(resultContent, log);
                if (bl)
                {
                    resultCode = barcode;
                    return _printRecord.Insert(new PrintRecordModel
                    {
                        CertNo = barCodeData.CertNo,
                        FactoryCode = barCodeData.FactoryCode,
                        Name = barCodeData.Name,
                        ParameterId = barCodeData.ParameterId,
                        ProductCode = barCodeData.ProductCode,
                        ResultCode = barcode,
                        RoofCode = barCodeData.RoofCode,
                    }) > 0;
                }
                else
                    return false;
            }
            catch (Exception ex)
            {
                log.Append($"{ex.Message}");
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
