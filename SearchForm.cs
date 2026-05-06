using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ElectricalApp.Helpers;

namespace ElectricalApp
{
    public partial class SearchForm : Form
    {
        private readonly BaseRepository<ParameterModel> _parameter = new BaseRepository<ParameterModel>();
        private readonly BaseRepository<BarCodeModel> _barCode = new BaseRepository<BarCodeModel>();
        private readonly BaseRepository<TestRecordModel> _testRecord = new BaseRepository<TestRecordModel>();

        private int _currentPage = 1; // 当前页码 
        private int _pageSize = Utils.DefaultPageSize;
        private readonly PageQueryParam _searchParam = new PageQueryParam(); // 搜索+分页参数

        public SearchForm()
        {
            InitializeComponent();

            InitDataGridViewColumns();

            // 绑定行新增事件（生成序号）
            dgvData.RowsAdded += dgvData_RowsAdded;

            dgvData.CellFormatting += dgvData_CellFormatting;

            ApplySearchFormChrome();
        }

        private void ApplySearchFormChrome()
        {
            BackColor = HomeUiTheme.AppBg;
            panel1.BackColor = HomeUiTheme.CardBg;
            panelGridHost.BackColor = HomeUiTheme.AppBg;

            var labelFg = Color.FromArgb(51, 65, 85);
            foreach (Control c in panel1.Controls)
            {
                if (c is Label lb)
                {
                    lb.ForeColor = labelFg;
                    if (lb != lblPageInfo)
                        lb.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
                }
            }

            HomeUiTheme.StylePrimaryButton(btnSearch);
            HomeUiTheme.StyleSecondaryButton(btnExporter);
            HomeUiTheme.StyleSecondaryButton(btnPrevPage);
            HomeUiTheme.StyleSecondaryButton(btnNextPage);
            HomeUiTheme.StyleSecondaryButton(btnClose);

            Home.SetDoubleBuffered(dgvData);
            Home.SetDoubleBuffered(panel1);
            Home.SetDoubleBuffered(panelGridHost);

            var searchTip = new ToolTip { ShowAlways = true };
            searchTip.SetToolTip(txtKey, "填写条形码后按生成码/名称模糊查询，并忽略日期范围；留空则按日期筛选。");
        }

        /// <summary>
        /// 组装检测记录查询条件：未填条形码时限制创建时间；填写条形码时仅按条码模糊 + 线束/条码下拉（不限制时间）。
        /// </summary>
        private void BuildTestRecordSearchWhere()
        {
            _searchParam.LikeConditions.Clear();
            var q = txtKey.Text.Trim();
            var hasBarcodeFuzzy = !string.IsNullOrEmpty(q);

            var sb = new StringBuilder();
            if (!hasBarcodeFuzzy)
            {
                sb.Append($"CreateTime >= '{dtpStartDate.Value:yyyy-MM-dd} 00:00:00' AND CreateTime <= '{dtpEndDate.Value:yyyy-MM-dd} 23:59:59'");
            }

            var selectedProduct = cbBoxProduct.SelectedItem as ParameterModel;
            if (selectedProduct != null && selectedProduct.Id != -1)
            {
                if (sb.Length > 0)
                    sb.Append(" AND ");
                sb.Append($"HarnessName = '{SqlEsc(selectedProduct.HarnessName)}'");
            }
            if (cobBoxCode.SelectedValue != null && Convert.ToInt64(cobBoxCode.SelectedValue) > 0)
            {
                if (sb.Length > 0)
                    sb.Append(" AND ");
                sb.Append($"BarCodeId = {cobBoxCode.SelectedValue}");
            }
            if (hasBarcodeFuzzy)
            {
                if (sb.Length > 0)
                    sb.Append(" AND ");
                var esc = SqlEsc(q);
                sb.Append($"(ResultCode LIKE '%{esc}%' OR BarCodeName LIKE '%{esc}%')");
            }

            _searchParam.WhereSql = sb.Length > 0 ? sb.ToString() : "1=1";
        }

        private static string SqlEsc(string s) => (s ?? string.Empty).Replace("'", "''");


        /// <summary>
        /// 初始化DataGridView列
        /// </summary>
        private void InitDataGridViewColumns()
        {
            //关闭自动生成列
            dgvData.AutoGenerateColumns = false;

            // 清空原有列
            dgvData.Columns.Clear();

            // 与首页 Home 表格列一致
            dgvData.Columns.Add(Utils.CreateHeaderText("Index", "序号", 80));
            dgvData.Columns.Add(Utils.CreateHeaderText("Id", "主键", isVisible: false));
            dgvData.Columns.Add(Utils.CreateHeaderText("HarnessName", "线束名称", 100));
            dgvData.Columns.Add(Utils.CreateHeaderText("BarCodeName", "条码名称", 115));
            dgvData.Columns.Add(Utils.CreateHeaderText("IsResultOK", "最总结果", 82));
            dgvData.Columns.Add(Utils.CreateHeaderText("ResultCode", "条形码", 100));

            var colDrvVanity = Utils.CreateHeaderText("DrvVanityCurr", "主驾化妆灯电流值(uA)", 120);
            colDrvVanity.DefaultCellStyle.Format = "0.00";
            dgvData.Columns.Add(colDrvVanity);

            var colDrvReading = Utils.CreateHeaderText("DrvReadingCurr", "主驾阅读灯电流值(mA)", 120);
            colDrvReading.DefaultCellStyle.Format = "0.00";
            dgvData.Columns.Add(colDrvReading);

            var colPassVanity = Utils.CreateHeaderText("PassVanityCurr", "副驾化妆灯电流值(uA)", 120);
            colPassVanity.DefaultCellStyle.Format = "0.00";
            dgvData.Columns.Add(colPassVanity);

            var colPassReading = Utils.CreateHeaderText("PassReadingCurr", "副驾阅读灯电流值(mA)", 120);
            colPassReading.DefaultCellStyle.Format = "0.00";
            dgvData.Columns.Add(colPassReading);

            var colMainReading = Utils.CreateHeaderText("MainReadingCurr", "主阅读灯电流值(mA)", 120);
            colMainReading.DefaultCellStyle.Format = "0.00";
            dgvData.Columns.Add(colMainReading);

            var colUsb = Utils.CreateHeaderText("UsbCurr", "USB模块电流值(mA)", 120);
            colUsb.DefaultCellStyle.Format = "0.00";
            dgvData.Columns.Add(colUsb);

            dgvData.Columns.Add(Utils.CreateHeaderText("IsCurrentOK", "电流结果", 76));
            dgvData.Columns.Add(Utils.CreateHeaderText("IsVision1OK", "视觉1", 72));
            dgvData.Columns.Add(Utils.CreateHeaderText("IsVision2OK", "视觉2", 72));
            var colCreateTime = Utils.CreateHeaderText("CreateTime", "创建时间", 160);
            colCreateTime.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss";
            dgvData.Columns.Add(colCreateTime);

            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvData.Columns["Index"].FillWeight = 50;
            dgvData.Columns["HarnessName"].MinimumWidth = 68;
            dgvData.Columns["HarnessName"].FillWeight = 62;
            dgvData.Columns["BarCodeName"].MinimumWidth = 72;
            dgvData.Columns["BarCodeName"].FillWeight = 70;
            dgvData.Columns["IsResultOK"].MinimumWidth = 68;
            dgvData.Columns["IsResultOK"].FillWeight = 56;
            dgvData.Columns["ResultCode"].MinimumWidth = 80;
            dgvData.Columns["ResultCode"].FillWeight = 72;
            dgvData.Columns["IsCurrentOK"].MinimumWidth = 56;
            dgvData.Columns["IsCurrentOK"].FillWeight = 44;
            dgvData.Columns["IsVision1OK"].MinimumWidth = 52;
            dgvData.Columns["IsVision1OK"].FillWeight = 40;
            dgvData.Columns["IsVision2OK"].MinimumWidth = 52;
            dgvData.Columns["IsVision2OK"].FillWeight = 40;

            dgvData.RowTemplate.Height = 50;
            HomeUiTheme.StyleDataGrid(dgvData);
        }

        /// <summary>
        /// 序号列生成
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvData_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            // 遍历新增的行，设置序号（分页场景：序号 = 分页偏移 + 行索引 + 1）
            for (int i = e.RowIndex; i < e.RowIndex + e.RowCount; i++)
            {
                int serialNum = (_currentPage - 1) * _searchParam.PageSize + i + 1;
                dgvData.Rows[i].Cells["Index"].Value = serialNum;
            }
        }
        private void dgvData_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            object? raw = e.Value;
            if (raw == null || raw is DBNull) return;

            string columnName = dgvData.Columns[e.ColumnIndex].Name;
            if (columnName == "IsResultOK" || columnName == "IsCurrentOK" || columnName == "IsVision1OK" || columnName == "IsVision2OK")
            {
                if (!TryCoerceToBool(raw, out bool value))
                    return;
                e.Value = value ? "OK" : "NOK";
                e.CellStyle.ForeColor = value ? Color.Green : Color.Red;
                e.FormattingApplied = true;
            }
        }

        private static bool TryCoerceToBool(object raw, out bool value)
        {
            switch (raw)
            {
                case bool b:
                    value = b;
                    return true;
                case byte by:
                    value = by != 0;
                    return true;
                case sbyte sb:
                    value = sb != 0;
                    return true;
                case short s:
                    value = s != 0;
                    return true;
                case ushort us:
                    value = us != 0;
                    return true;
                case int i:
                    value = i != 0;
                    return true;
                case uint ui:
                    value = ui != 0;
                    return true;
                case long l:
                    value = l != 0;
                    return true;
                case ulong ul:
                    value = ul != 0;
                    return true;
                case decimal d:
                    value = d != 0;
                    return true;
                default:
                    value = false;
                    return false;
            }
        }
        void InitData()
        {
            var data = _parameter.GetAll();
            var list = new List<ParameterModel>();
            list.Add(new ParameterModel { Id = -1, HarnessName = "全部" });
            if (data != null)
            {
                // Merge same name (Distinct by HarnessName)
                var distinctData = data.GroupBy(x => x.HarnessName).Select(x => x.First()).ToList();
                list.AddRange(distinctData);
            }

            cbBoxProduct.SelectedIndexChanged -= cbBoxProduct_SelectedIndexChanged;
            cbBoxProduct.SelectedValueChanged -= cbBoxProduct_SelectedIndexChanged;
            cbBoxProduct.DataSource = null;
            cbBoxProduct.Items.Clear();
            cbBoxProduct.DisplayMember = "HarnessName";
            cbBoxProduct.ValueMember = "Id";
            cbBoxProduct.DataSource = list;
            cbBoxProduct.SelectedIndexChanged += cbBoxProduct_SelectedIndexChanged;

            if (cbBoxProduct.Items.Count > 0)
            {
                cbBoxProduct.SelectedIndex = 0;
                cbBoxProduct_SelectedIndexChanged(null, null);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            _currentPage = 1;
            LoadPageData();
        }

        private void SearchForm_Load(object sender, EventArgs e)
        {
            dtpStartDate.Value = DateTime.Now.Date;
            dtpEndDate.Value = DateTime.Now.Date;
            InitData();
            LoadPageData();
        }

        private void cbBoxProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selectedProduct = cbBoxProduct.SelectedItem as ParameterModel;
            var list = new List<BarCodeModel>();
            list.Add(new BarCodeModel { Id = -1, Name = "全部" });

            if (selectedProduct != null && selectedProduct.Id != -1)
            {
                // Find all parameters with this HarnessName
                string harnessName = selectedProduct.HarnessName?.Trim();
                if (!string.IsNullOrEmpty(harnessName))
                {
                    var paramsWithName = _parameter.QueryWhere("HarnessName = @HarnessName", new { HarnessName = harnessName });
                    if (paramsWithName != null && paramsWithName.Count > 0)
                    {
                        var paramIds = string.Join(",", paramsWithName.Select(p => p.Id));
                        if (!string.IsNullOrEmpty(paramIds))
                        {
                            var data = _barCode.QueryWhere($"ParameterId IN ({paramIds})");
                            if (data != null)
                            {
                                list.AddRange(data);
                            }
                        }
                    }
                }
            }

            cobBoxCode.DataSource = null;
            cobBoxCode.DisplayMember = "Name";
            cobBoxCode.ValueMember = "Id";
            cobBoxCode.DataSource = list;
            if (cobBoxCode.Items.Count > 0)
            {
                cobBoxCode.SelectedIndex = 0;
            }
            if (list.Count <= 1)
            {
                cobBoxCode.Text = string.Empty;
            }
        }

        private void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                LoadPageData();
            }
        }

        private void btnNextPage_Click(object sender, EventArgs e)
        {
            int totalPage = (int)Math.Ceiling((double)_searchParam.PageSize / _currentPage);
            if (_currentPage < totalPage)
            {
                _currentPage++;
                LoadPageData();
            }
        }

        /// <summary>
        /// 加载分页数据
        /// </summary>
        private List<TestRecordModel> LoadPageData()
        {
            try
            {
                // 1. 更新全局分页参数
                _searchParam.PageIndex = _currentPage;
                _searchParam.PageSize = _pageSize;
                _searchParam.LikeConditions.Clear();

                BuildTestRecordSearchWhere();

                // 2. 调用分页查询
                PageResult<TestRecordModel> pageResult = _testRecord.QueryPage(_searchParam);

                // 3. 绑定数据+更新UI（仅展示，不解析）
                dgvData.DataSource = pageResult.DataList;



                lblPageInfo.Text = $"第{pageResult.PageIndex}页 / 共{pageResult.TotalPage}页 | 总条数：{pageResult.TotalCount}";

                // 4. 更新全局变量（防止页码越界）
                _currentPage = pageResult.PageIndex;

                // 5. 控制按钮状态
                btnPrevPage.Enabled = _currentPage > 1;
                btnNextPage.Enabled = _currentPage < pageResult.TotalPage;

                return pageResult.DataList;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载数据失败：{ex.Message}");
                return null;
            }
        }

        private void btnExporter_Click(object sender, EventArgs e)
        {

            _searchParam.PageIndex = _currentPage;
            _searchParam.PageSize = _pageSize;
            _searchParam.LikeConditions.Clear();

            BuildTestRecordSearchWhere();

            try
            {
                PageResult<TestRecordModel> pageResult = _testRecord.QueryPage(_searchParam);

                var columnMaps = new Dictionary<string, string>
                {
                    { "HarnessName", "线束名称" },
                    { "BarCodeName", "条码名称" },
                    { "IsResultOK", "最总结果" },
                    { "ResultCode", "条形码" },
                    { "DrvVanityCurr", "主驾化妆灯电流值(uA)" },
                    { "DrvReadingCurr", "主驾阅读灯电流值(mA)" },
                    { "PassVanityCurr", "副驾化妆灯电流值(uA)" },
                    { "PassReadingCurr", "副驾阅读灯电流值(mA)" },
                    { "MainReadingCurr", "主阅读灯电流值(mA)" },
                    { "UsbCurr", "USB模块电流值(mA)" },
                    { "IsCurrentOK", "电流结果" },
                    { "IsVision1OK", "视觉1" },
                    { "IsVision2OK", "视觉2" },
                    { "CreateTime", "创建时间" },
                    { "UpdateTime", "更新时间" }
                };

                var excelBytes = ExcelHelper.ExportToExcel(pageResult.DataList, "检测数据", columnMaps);

                using (var saveFileDialog = new SaveFileDialog())
                {
                    // 设置对话框属性
                    saveFileDialog.Title = "选择Excel文件保存位置";
                    saveFileDialog.Filter = "Excel文件 (*.xlsx)|*.xlsx"; // 仅显示xlsx格式
                    saveFileDialog.FileName = $"检测数据_{DateTime.Now:yyyyMMddHHmmss}"; // 默认文件名
                    saveFileDialog.DefaultExt = "xlsx";
                    saveFileDialog.OverwritePrompt = true; // 覆盖前提示
                    saveFileDialog.RestoreDirectory = true; // 关闭后恢复原目录

                    // 显示对话框并判断用户是否确认
                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        // 保存文件到用户选择的路径
                        ExcelHelper.SaveExcelFile(excelBytes, saveFileDialog.FileName);
                        MessageBox.Show($"导出成功！文件已保存至：{saveFileDialog.FileName}", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        // 用户取消选择
                        MessageBox.Show("已取消文件保存", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导出失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SearchForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}
