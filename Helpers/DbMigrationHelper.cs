using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Dapper;
using MySqlConnector;

namespace ElectricalApp.Helpers
{
    public static class DbMigrationHelper
    {
        private static readonly string _connStr = System.Configuration.ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;

        public static void EnsureDatabaseSchema()
        {
            try
            {
                using (var conn = new MySqlConnection(_connStr))
                {
                    conn.Open();
                    
                    // 检查表是否存在
                    var tableExists = conn.ExecuteScalar<int>("SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Parameter'");
                    if (tableExists == 0)
                    {
                        // 如果表完全不存在，可以在这里创建表，但目前假设表存在只是缺字段
                        return;
                    }

                    var columns = conn.Query<string>("SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Parameter'").ToHashSet(StringComparer.OrdinalIgnoreCase);

                    var alterSql = new StringBuilder("ALTER TABLE Parameter ");
                    var columnsToAdd = new List<string>();

                    // Boolean columns (switches)
                    if (!columns.Contains("IsDrvVanityCurrEnabled")) columnsToAdd.Add("ADD COLUMN IsDrvVanityCurrEnabled TINYINT(1) NOT NULL DEFAULT 1");
                    if (!columns.Contains("IsDrvReadingCurrEnabled")) columnsToAdd.Add("ADD COLUMN IsDrvReadingCurrEnabled TINYINT(1) NOT NULL DEFAULT 1");
                    if (!columns.Contains("IsPassVanityCurrEnabled")) columnsToAdd.Add("ADD COLUMN IsPassVanityCurrEnabled TINYINT(1) NOT NULL DEFAULT 1");
                    if (!columns.Contains("IsPassReadingCurrEnabled")) columnsToAdd.Add("ADD COLUMN IsPassReadingCurrEnabled TINYINT(1) NOT NULL DEFAULT 1");
                    
                    // New columns
                    if (!columns.Contains("IsMainReadingCurrEnabled")) columnsToAdd.Add("ADD COLUMN IsMainReadingCurrEnabled TINYINT(1) NOT NULL DEFAULT 1");
                    if (!columns.Contains("IsUsbCurrEnabled")) columnsToAdd.Add("ADD COLUMN IsUsbCurrEnabled TINYINT(1) NOT NULL DEFAULT 1");

                    // String columns
                    if (!columns.Contains("BgImagePath")) columnsToAdd.Add("ADD COLUMN BgImagePath VARCHAR(500) NULL");

                    // Decimal columns (values)
                    var decimalColumns = new[]
                    {
                        "DrvVanityCurrUp", "DrvVanityCurrLow",
                        "DrvReadingCurrUp", "DrvReadingCurrLow",
                        "PassVanityCurrUp", "PassVanityCurrLow",
                        "PassReadingCurrUp", "PassReadingCurrLow",
                        "MainReadingCurrUp", "MainReadingCurrLow",
                        "UsbCurrUp", "UsbCurrLow"
                    };

                    foreach (var col in decimalColumns)
                    {
                        if (!columns.Contains(col))
                        {
                            columnsToAdd.Add($"ADD COLUMN {col} DECIMAL(10,4) NOT NULL DEFAULT 0");
                        }
                    }

                    if (columnsToAdd.Any())
                    {
                        alterSql.Append(string.Join(", ", columnsToAdd));
                        conn.Execute(alterSql.ToString());
                        LogHelper.Log("数据库结构更新成功: 已添加缺失字段到 Parameter 表。");
                    }

                    // Ensure TestRecord table schema
                    var recordColumns = conn.Query<string>("SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'TestRecord'").ToHashSet(StringComparer.OrdinalIgnoreCase);
                    var recordAlterSql = new StringBuilder("ALTER TABLE TestRecord ");
                    var recordColumnsToAdd = new List<string>();

                    if (!recordColumns.Contains("MainReadingCurr")) recordColumnsToAdd.Add("ADD COLUMN MainReadingCurr DECIMAL(10,4) NOT NULL DEFAULT 0");
                    if (!recordColumns.Contains("UsbCurr")) recordColumnsToAdd.Add("ADD COLUMN UsbCurr DECIMAL(10,4) NOT NULL DEFAULT 0");

                    if (recordColumnsToAdd.Any())
                    {
                        recordAlterSql.Append(string.Join(", ", recordColumnsToAdd));
                        conn.Execute(recordAlterSql.ToString());
                        LogHelper.Log("数据库结构更新成功: 已添加缺失字段到 TestRecord 表。");
                    }
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log($"数据库迁移失败: {ex.Message}");
                // 不抛出异常，以免阻止程序启动，但在日志中记录
            }
        }
    }
}
