

using System;
using System.Collections.Generic;
using System.Linq;

namespace ElectricalApp
{
    /// <summary>
    /// 1-7位固定，8-15位规则如下：
    //第8位：固定为D
    //第9为：26年为1,27年为2，28年为3，以此类推
    //第10、11位为：1-365转成36进制，0到9、a到z(不区分大小写)
    //第12、13、14位为：当日的流水码，每日凌晨从0开始计算，0到9、a到z编排转成36进制（同上面）
    //第15位：由前14位数字计算得出，计算方法见图片的表为基础；如果计算结果为空格，重新整个计算一遍。
    /// </summary>
    internal class BarCodeHelper
    {
        // 符号-数值映射表（对应图片中的规则）
        private static readonly Dictionary<char, int> SymbolToValue = new Dictionary<char, int>()
        {
            {'0',0},{'1',1},{'2',2},{'3',3},{'4',4},{'5',5},{'6',6},{'7',7},{'8',8},{'9',9},
            {'A',10},{'B',11},{'C',12},{'D',13},{'E',14},{'F',15},{'G',16},{'H',17},{'I',18},{'J',19},
            {'K',20},{'L',21},{'M',22},{'N',23},{'O',24},{'P',25},{'Q',26},{'R',27},{'S',28},{'T',29},
            {'U',30},{'V',31},{'W',32},{'X',33},{'Y',34},{'Z',35},{'-',36},{'.',37},{' ',38},{'$',39},
            {'/',40},{'+',41},{'%',42} // 补充空格映射（按规则余数43对应空格）
        };

        // 数值-符号映射表（反向查表用，用于计算校验码）
        private static readonly Dictionary<int, char> ValueToSymbol = SymbolToValue.ToDictionary(kv => kv.Value, kv => kv.Key);

        /// <summary>
        /// 当日条码前 11 位：顶棚/工厂 7 位 + 产品代号 + 年份位 + 年积日（36 进制 2 位）。不含流水与校验位。
        /// </summary>
        public static string BuildDailyPrefix(string fixed7Digits, string productCode, int year, int dayOfYear)
        {
            if (fixed7Digits.Length != 7)
                throw new ArgumentException("1-7位固定字符必须是7位");
            if (productCode.Length != 1)
                throw new ArgumentException("8位固定字符必须是1位");
            if (dayOfYear < 1 || dayOfYear > 365)
                throw new ArgumentException("年积日必须在1-365之间");

            char[] prefix = new char[11];
            for (int i = 0; i < 7; i++)
                prefix[i] = char.ToUpper(fixed7Digits[i]);

            prefix[7] = char.ToUpper(productCode[0]);

            int yearDigit = year - 2025;
            if (yearDigit < 1 || yearDigit > 9)
                throw new ArgumentException("年份超出范围（26-34）");
            prefix[8] = yearDigit.ToString()[0];

            string day36 = ConvertTo36Base(dayOfYear).PadLeft(2, '0');
            prefix[9] = char.ToUpper(day36[0]);
            prefix[10] = char.ToUpper(day36[1]);
            return new string(prefix);
        }

        /// <summary>
        /// 从 15 位条码的第 12–14 位解析当日流水（36 进制）。
        /// </summary>
        public static bool TryParseDailySerial(string barcode, out int dailySerial)
        {
            dailySerial = 0;
            if (string.IsNullOrEmpty(barcode) || barcode.Length < 14)
                return false;

            int value = 0;
            for (int i = 11; i <= 13; i++)
            {
                char c = char.ToUpper(barcode[i]);
                if (!SymbolToValue.TryGetValue(c, out int digit) || digit > 35)
                    return false;
                value = value * 36 + digit;
            }

            dailySerial = value;
            return true;
        }

        /// <summary>
        /// 生成符合规则的15位条形码
        /// </summary>
        /// <param name="fixed7Digits">1-7位固定字符</param>
        /// <param name="year">年份（26=1、27=2...）</param>
        /// <param name="dayOfYear">年积日（1-365）</param>
        /// <param name="dailySerial">当日流水码</param>
        /// <returns>15位条形码</returns>
        public static string GenerateBarcode(string fixed7Digits, string productCode, int year, int dayOfYear, int dailySerial)
        {
            if (dailySerial < 0)
                throw new ArgumentException("流水码不能为负数");

            string prefix = BuildDailyPrefix(fixed7Digits, productCode, year, dayOfYear);

            // 步骤1：组装前14位
            char[] barcodeParts = new char[14];
            for (int i = 0; i < prefix.Length; i++)
                barcodeParts[i] = prefix[i];

            // 第12-14位：流水码转36进制（补前导0，确保3位）
            string serial36 = ConvertTo36Base(dailySerial).PadLeft(3, '0');
            barcodeParts[11] = char.ToUpper(serial36[0]);
            barcodeParts[12] = char.ToUpper(serial36[1]);
            barcodeParts[13] = char.ToUpper(serial36[2]);

            // 步骤2：计算校验码（第15位），若为空格则重新生成（此处循环直到非空格）
            char checkCode = ' ';
            string first14 = new string(barcodeParts);
            int checkCodeAttempts = 0;
            int maxCheckCodeAttempts = Utils.MaxWhileCount;

            while (checkCode == ' ' && checkCodeAttempts < maxCheckCodeAttempts)
            {
                checkCodeAttempts++;
                checkCode = CalculateCheckCode(first14);
                // 若校验码为空格，可在此处调整流水码/年积日重新生成前14位（示例中简单循环，实际可按需扩展）
                if (checkCode == ' ' && checkCodeAttempts < maxCheckCodeAttempts)
                {
                    dailySerial++; // 流水码+1重新计算
                    serial36 = ConvertTo36Base(dailySerial).PadLeft(3, '0');
                    barcodeParts[11] = char.ToUpper(serial36[0]);
                    barcodeParts[12] = char.ToUpper(serial36[1]);
                    barcodeParts[13] = char.ToUpper(serial36[2]);
                    first14 = new string(barcodeParts);
                }
            }
            if (checkCode == ' ')
                throw new Exception($"循环{maxCheckCodeAttempts}次生成条形码失败，参数fixed7Digits:{fixed7Digits},year:{year},dayOfYear:{dayOfYear},dailySerial:{dailySerial}");

            // 步骤3：拼接最终15位条形码
            return first14 + checkCode;
        }

        /// <summary>
        /// 将十进制数转换为36进制字符串（0-9、A-Z）
        /// </summary>
        /// <param name="number">十进制数</param>
        /// <returns>36进制字符串</returns>
        private static string ConvertTo36Base(int number)
        {
            if (number == 0) return "0";

            const string chars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string result = "";

            while (number > 0)
            {
                int remainder = number % 36;
                result = chars[remainder] + result;
                number = number / 36;
            }

            return result;
        }

        /// <summary>
        /// 计算前14位的校验码
        /// </summary>
        /// <param name="first14">前14位字符</param>
        /// <returns>校验码字符</returns>
        private static char CalculateCheckCode(string first14)
        {
            // 步骤1：查表求和
            int total = 0;
            foreach (char c in first14)
            {
                if (SymbolToValue.TryGetValue(char.ToUpper(c), out int value))
                    total += value;
                else
                    throw new ArgumentException($"字符{c}不在映射表中，无法计算校验码");
            }

            // 步骤2：总和除以43取余
            int remainder = total % 43;

            // 步骤3：查余数对应的符号
            if (ValueToSymbol.TryGetValue(remainder, out char checkCode))
                return checkCode;
            else
                throw new Exception("余数超出映射表范围，无法获取校验码");
        }
    }
}