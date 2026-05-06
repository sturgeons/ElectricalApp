using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ElectricalApp
{
    public partial class ProductForm : Form
    {
        private readonly BaseRepository<ParameterModel> _parameter = new BaseRepository<ParameterModel>();
        private readonly BaseRepository<BarCodeModel> _barCode = new BaseRepository<BarCodeModel>();

        private int _currentPage = 1; // 当前页码 
        private int _pageSize = Utils.DefaultPageSize;
        private readonly PageQueryParam _searchParam = new PageQueryParam(); // 搜索+分页参数

        private Parameters _editForm;

        public ProductForm()
        {
            InitializeComponent();


            InitDataGridViewColumns();
            ApplyProductFormChrome();

            // 绑定行新增事件（生成序号）
            dgvData.RowsAdded += dgvData_RowsAdded;

            dgvData.CellFormatting += dgvData_CellFormatting;

            // 初始化编辑窗体并订阅事件
            _editForm = new Parameters();
            _editForm.OnDataParametersSaved += LoadPageData; // 订阅保存成功事件
        }

        /// <summary>
        /// 初始化DataGridView列
        /// </summary>
        private void InitDataGridViewColumns()
        {
            //关闭自动生成列
            dgvData.AutoGenerateColumns = false;

            // 清空原有列
            dgvData.Columns.Clear();

            // 手动添加列并配置
            dgvData.Columns.Add(Utils.CreateHeaderText("Index", "序号", 100));
            dgvData.Columns.Add(Utils.CreateHeaderText("Id", "主键", isVisible: false));
            dgvData.Columns.Add(Utils.CreateHeaderText("HarnessName", "线束名称"));
            dgvData.Columns.Add(Utils.CreateHeaderText("Spec", "规格"));
            dgvData.Columns.Add(Utils.CreateHeaderText("CameraStatus", "相机状态", 120));
            dgvData.Columns.Add(Utils.CreateHeaderText("DrvVanityCurrUp", "主驾化妆灯电流上限(uA)", 120));
            dgvData.Columns.Add(Utils.CreateHeaderText("DrvVanityCurrLow", "主驾化妆灯电流下限(uA)", 120));
            dgvData.Columns.Add(Utils.CreateHeaderText("DrvReadingCurrUp", "主驾阅读灯电流上限(mA)", 120));
            dgvData.Columns.Add(Utils.CreateHeaderText("DrvReadingCurrLow", "主驾阅读灯电流下限(mA)", 120));
            dgvData.Columns.Add(Utils.CreateHeaderText("PassVanityCurrUp", "副驾化妆灯电流上限(uA)", 120));
            dgvData.Columns.Add(Utils.CreateHeaderText("PassVanityCurrLow", "副驾化妆灯电流下限(uA)", 120));
            dgvData.Columns.Add(Utils.CreateHeaderText("PassReadingCurrUp", "副驾阅读灯电流上限(mA)", 120));
            dgvData.Columns.Add(Utils.CreateHeaderText("PassReadingCurrLow", " 副驾阅读灯电流下限(mA)", 120));
            dgvData.Columns.Add(Utils.CreateHeaderText("MainReadingCurrUp", "主阅读灯电流上限(mA)", 120));
            dgvData.Columns.Add(Utils.CreateHeaderText("MainReadingCurrLow", "主阅读灯电流下限(mA)", 120));
            dgvData.Columns.Add(Utils.CreateHeaderText("UsbCurrUp", "USB模块电流上限(mA)", 120));
            dgvData.Columns.Add(Utils.CreateHeaderText("UsbCurrLow", "USB模块电流下限(mA)", 120));
            var colCreateTime = Utils.CreateHeaderText("CreateTime", "创建时间", 200);
            colCreateTime.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss";
            dgvData.Columns.Add(colCreateTime);

            // ========== 3. 操作列（编辑+删除按钮同列） ==========
            var actionColumn = new DataGridViewActionColumn();
            // 订阅操作按钮点击事件
            actionColumn.ActionButtonClicked += (rowData, actionType) =>
            {
                var parameter = rowData as ParameterModel; // 转换为你的实体类
                if (parameter == null) return;

                // 处理编辑/删除逻辑
                switch (actionType)
                {
                    case "编辑":
                        _editForm.ParameterData = parameter;
                        _editForm.ShowDialog();
                        break;
                    case "删除":
                        if (MessageBox.Show($"确认删除 {parameter.HarnessName} 吗？", "提示", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        {
                            _parameter.Delete(parameter);
                            LoadPageData();
                        }
                        break;
                }
            };
            dgvData.Columns.Add(actionColumn);
            // 行高
            dgvData.RowTemplate.Height = 50;
            HomeUiTheme.StyleDataGrid(dgvData);
        }

        private void ApplyProductFormChrome()
        {
            BackColor = HomeUiTheme.AppBg;
            panel1.BackColor = HomeUiTheme.CardBg;
            panelGridHost.BackColor = HomeUiTheme.AppBg;
            label13.ForeColor = Color.FromArgb(51, 65, 85);

            HomeUiTheme.StylePrimaryButton(btnSearch);
            HomeUiTheme.StyleSecondaryButton(btnAdd);
            HomeUiTheme.StyleSecondaryButton(btnPrevPage);
            HomeUiTheme.StyleSecondaryButton(btnNextPage);
            HomeUiTheme.StyleSecondaryButton(btnClose);

            Home.SetDoubleBuffered(dgvData);
            Home.SetDoubleBuffered(panel1);
            Home.SetDoubleBuffered(panelGridHost);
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
            if (e.RowIndex < 0 || e.Value == null)
                return;

            string columnName = dgvData.Columns[e.ColumnIndex].Name;
            if (columnName == "CameraStatus"   && e.Value is bool)
            {
                bool value = (bool)e.Value;
                e.Value = value ? "开启" : "关闭";
                e.CellStyle.ForeColor = value ? Color.Green : Color.Red;
                e.FormattingApplied = true;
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
            if (list.Count > 0)
            {
                cbBoxProduct.SelectedIndex = 0;
                cbBoxProduct_SelectedIndexChanged(null, null);
            }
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
                    // Use parameterized query to avoid SQL injection and handle special characters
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

            // Reset DataSource to ensure UI updates correctly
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

            LoadPageData();
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            InitData();
            LoadPageData();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            _editForm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            _currentPage = 1;
            LoadPageData();
        }

        /// <summary>
        /// 加载分页数据
        /// </summary>
        private void LoadPageData()
        {
            try
            {
                // 1. 更新全局分页参数
                _searchParam.PageIndex = _currentPage;
                _searchParam.PageSize = _pageSize;
                // 更新模糊查询条件（从搜索框获取）
                _searchParam.LikeConditions.Clear();
                _searchParam.LikeConditions.Add("HarnessName", txtKey.Text.Trim());
                _searchParam.LikeConditions.Add("Spec", txtKey.Text.Trim());

                // 增加下拉框筛选
                var selectedProduct = cbBoxProduct.SelectedItem as ParameterModel;
                if (selectedProduct != null && selectedProduct.Id != -1)
                {
                    _searchParam.WhereSql = $"HarnessName = '{selectedProduct.HarnessName}'";

                    if (cobBoxCode.SelectedItem is BarCodeModel selectedCode && selectedCode.Id != -1)
                    {
                        _searchParam.WhereSql += $" AND Id = {selectedCode.ParameterId}";
                    }
                }
                else
                {
                    _searchParam.WhereSql = "";
                }

                // 2. 调用分页查询
                PageResult<ParameterModel> pageResult = _parameter.QueryPage(_searchParam);

                // 3. 绑定数据+更新UI（仅展示，不解析）
                dgvData.DataSource = pageResult.DataList;

                lblPageInfo.Text = $"第{pageResult.PageIndex}页 / 共{pageResult.TotalPage}页 | 总条数：{pageResult.TotalCount}";

                // 4. 更新全局变量（防止页码越界）
                _currentPage = pageResult.PageIndex;

                // 5. 控制按钮状态
                btnPrevPage.Enabled = _currentPage > 1;
                btnNextPage.Enabled = _currentPage < pageResult.TotalPage;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载数据失败：{ex.Message}");
            }
        }
    }
}
