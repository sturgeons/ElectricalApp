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

        /// <summary>
        /// 同一日前缀在库里的最大流水。没有记录时返回 -1。
        /// 流水不能用当日条数代替：校验位为空格时生成过程会跳号，条数会落后于真实流水。
        /// </summary>
        int GetMaxUsedSerial(string prefix)
        {
            if (string.IsNullOrEmpty(prefix))
                return -1;

            try
            {
                var rows = _printRecord.QueryWhere("LEFT(ResultCode, 11) = @Prefix", new { Prefix = prefix });
                int max = -1;
                foreach (var row in rows)
                {
                    if (row?.ResultCode != null
                        && BarCodeHelper.TryParseDailySerial(row.ResultCode, out int serial)
                        && serial > max)
                        max = serial;
                }
                return max;
            }
            catch (Exception ex)
            {
                LogHelper.Log(ex);
                return -1;
            }
        }

        string CheckResultCode(string fixed7Digits, string productCode, int year, int dayOfYear, int dailySerial, string source, out int maxUsed)
        {
            int requested = dailySerial;
            int i = 0;
            string barcode = "";
            bool unique = false;
            maxUsed = -1;
            string prefix = "";

            try
            {
                prefix = BarCodeHelper.BuildDailyPrefix(fixed7Digits, productCode, year, dayOfYear);
                maxUsed = GetMaxUsedSerial(prefix);
                if (maxUsed + 1 > dailySerial)
                {
                    // 手动打印以前会先把条数+1，自动打印直接用条数，流水一旦因校验位跳号就会只剩自动失败
                    LogHelper.Log($"打印[{source}] 传入流水{requested}落后于库中同日前缀最大流水{maxUsed}（前缀={prefix}），已改用{maxUsed + 1}。不要用当日条数当下一流水。");
                    dailySerial = maxUsed + 1;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(ex);
                LogHelper.Log($"打印[{source}] 查询最大流水失败，仍从传入流水{requested}开始。fixed7={fixed7Digits}，产品代号={productCode}，年={year}，年积日={dayOfYear}");
            }

            while (i < Utils.MaxWhileCount)
            {
                i++;
                int asked = dailySerial;
                try
                {
                    barcode = BarCodeHelper.GenerateBarcode(fixed7Digits, productCode, year, dayOfYear, dailySerial);
                    if (string.IsNullOrEmpty(barcode))
                    {
                        LogHelper.Log($"打印[{source}] 第{i}次 请求流水{asked} 生成结果为空，改试{asked + 1}");
                        dailySerial++;
                        continue;
                    }

                    int encoded = asked;
                    if (BarCodeHelper.TryParseDailySerial(barcode, out int parsed))
                        encoded = parsed;
                    if (encoded != asked)
                        LogHelper.Log($"打印[{source}] 第{i}次 请求流水{asked} 校验位为空格，条码实际流水{encoded}，条码={barcode}");

                    string safeCode = barcode.Replace("'", "''");
                    int ext = _printRecord.Count($" ResultCode='{safeCode}'  ");
                    if (ext == 0)
                    {
                        unique = true;
                        break;
                    }

                    int next = encoded + 1;
                    LogHelper.Log($"打印[{source}] 第{i}次 条码={barcode} 已存在{ext}条（流水{encoded}），改试{next}");
                    dailySerial = next;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(ex);
                    LogHelper.Log($"打印[{source}] 第{i}次 请求流水{asked} 生成异常：{ex.Message}，改试{asked + 1}");
                    dailySerial++;
                }
            }

            if (!unique)
            {
                LogHelper.Log($"打印[{source}] 连续{Utils.MaxWhileCount}次没有唯一条码。传入流水={requested}，库最大流水={maxUsed}，最后条码={barcode}，最后尝试流水={dailySerial}，前缀={prefix}，fixed7={fixed7Digits}，年={year}，年积日={dayOfYear}");
                return "";
            }

            return barcode;
        }

        /// <summary>
        /// 打印
        /// </summary> 
        /// <param name="dailySerial">调用方传入的当日流水基数（仅作下限，实际取库中最大流水+1）</param>
        /// <param name="barCodeData">二维码信息</param>
        /// <param name="source">自动检测 / 手动打印，写入日志便于对照</param>
        public bool Print(int dailySerial, BarCodeModel barCodeData, out string resultCode, string source = "未标明")
        {
            resultCode = "";
            int requested = dailySerial;
            string barcode = "";
            int maxUsed = -1;
            long insertId = 0;
            string outcome = "未完成";
            StringBuilder log = new StringBuilder();
            try
            {
                if (barCodeData == null)
                {
                    outcome = "条码资料为空";
                    LogHelper.Log($"打印[{source}] 结果={outcome}，未发送打印机");
                    return false;
                }

                var roof = barCodeData.RoofCode?.Trim() ?? "";
                var factory = barCodeData.FactoryCode?.Trim() ?? "";
                var productCode = barCodeData.ProductCode?.Trim() ?? "";
                string name = barCodeData.Name ?? "";
                // 1-7位固定值（含中间空格共 7 字符，与 BarCodeHelper 约定一致）
                string fixed7Digits = roof + " " + factory;
                if (fixed7Digits.Length != 7)
                {
                    outcome = $"顶棚+空格+工厂不是7位(当前{fixed7Digits.Length}位[{fixed7Digits}])";
                    LogPrintEnd(source, outcome, name, requested, maxUsed, barcode, insertId, false);
                    return false;
                }

                if (productCode.Length != 1)
                {
                    outcome = $"产品代号不是1位(当前[{productCode}])";
                    LogPrintEnd(source, outcome, name, requested, maxUsed, barcode, insertId, false);
                    return false;
                }

                int year = DateTime.Now.Year;
                int dayOfYear = DateTime.Now.DayOfYear;
                barcode = CheckResultCode(fixed7Digits, productCode, year, dayOfYear, dailySerial, source, out maxUsed);
                if (string.IsNullOrEmpty(barcode))
                {
                    outcome = "未生成唯一条码";
                    LogPrintEnd(source, outcome, name, requested, maxUsed, barcode, insertId, false);
                    return false;
                }

                // 先写入 out，打印机或后续异常时测试记录仍保留条码
                resultCode = barcode;

                Dictionary<string, string> replaceDict = new Dictionary<string, string>()
                {
                    { "partno", name },
                    { "code", barcode },
                    { "part_code", barCodeData.RoofCode ?? "" },
                    { "supplier_code", barCodeData.FactoryCode ?? "" },
                    { "code_l", fixed7Digits },
                    { "code_r", barcode.Length > 7 ? barcode.Substring(7) : "" },
                    { "tac", barCodeData.CertNo ?? "" },
                    { "YYYY", DateTime.Now.ToString("yyyy") },
                    { "MM", DateTime.Now.ToString("MM") },
                    { "DD", DateTime.Now.ToString("dd") }
                };

                string resultContent = new TemplateService().ReplaceTemplateFields(replaceDict);
                if (string.IsNullOrWhiteSpace(resultContent))
                    LogHelper.Log($"打印[{source}] 模板替换结果为空，条码={barcode}。请检查 TemplatePath 与模板占位符。");

                insertId = _printRecord.Insert(new PrintRecordModel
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
                    outcome = "写入PrintRecord失败";
                    resultCode = "";
                    LogPrintEnd(source, outcome, name, requested, maxUsed, barcode, insertId, false);
                    return false;
                }

                bool printerOk = new PrinterHelper().PrintText(resultContent, log);
                outcome = printerOk ? "打印机已发送" : "条码已入库但打印机未发送";
                LogPrintEnd(source, outcome, name, requested, maxUsed, barcode, insertId, printerOk);
                if (!printerOk)
                    LogHelper.Log($"打印[{source}] 打印机详情：{log}");
                return printerOk;
            }
            catch (Exception ex)
            {
                outcome = "异常中断：" + ex.Message;
                LogHelper.Log(ex);
                LogPrintEnd(source, outcome, barCodeData?.Name ?? "", requested, maxUsed, resultCode, insertId, false);
                return false;
            }
            finally
            {
                if (outcome.StartsWith("异常中断") && log.Length > 0)
                    LogHelper.Log($"打印[{source}] 打印机详情：{log}");
            }
        }

        static void LogPrintEnd(string source, string outcome, string name, int requested, int maxUsed, string barcode, long insertId, bool printerOk)
        {
            int encoded = -1;
            if (!string.IsNullOrEmpty(barcode))
                BarCodeHelper.TryParseDailySerial(barcode, out encoded);
            LogHelper.Log($"打印[{source}] 结果={outcome} 名称={name} 传入流水={requested} 库最大流水={maxUsed} 条码流水={encoded} 条码={barcode} 入库Id={insertId} 打印机={(printerOk ? "已发送" : "未发送")}");
        }

    }
}
