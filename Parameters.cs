using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ElectricalApp
{
    public partial class Parameters : Form
    {
        private readonly BaseRepository<ParameterModel> _parameter = new BaseRepository<ParameterModel>();
        private readonly BaseRepository<BarCodeModel> _barCode = new BaseRepository<BarCodeModel>();

        // 定义事件，保存成功时触发
        public event Action OnDataParametersSaved;
        public ParameterModel ParameterData { get; set; }

        /// <summary>
        /// 参数id
        /// </summary>
        public long ParameterId { get; set; }

        private int _currentPage = 1; // 当前页码 
        private int _pageSize = Utils.DefaultPageSize;
        private readonly PageQueryParam _searchParam = new PageQueryParam(); // 搜索+分页参数

        private BarCode _editForm;

        public Parameters()
        {
            InitializeComponent();


            InitDataGridViewColumns();
            ApplyParametersChrome();

            // 绑定行新增事件（生成序号）
            dgvData.RowsAdded += dgvData_RowsAdded;

            // 初始化编辑窗体并订阅事件
            _editForm = new BarCode();
            _editForm.OnDataBarCodeSaved += LoadPageData; // 订阅保存成功事件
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
            dgvData.Columns.Add(Utils.CreateHeaderText("Index", "序号", 120));
            dgvData.Columns.Add(Utils.CreateHeaderText("Id", "主键", isVisible: false));
            dgvData.Columns.Add(Utils.CreateHeaderText("Name", "名称"));
            dgvData.Columns.Add(Utils.CreateHeaderText("RoofCode", "顶棚代号"));
            dgvData.Columns.Add(Utils.CreateHeaderText("FactoryCode", "工厂代号"));
            dgvData.Columns.Add(Utils.CreateHeaderText("ProductCode", "产品代号"));
            dgvData.Columns.Add(Utils.CreateHeaderText("CertNo", "行驶认证号", 230));
            dgvData.Columns.Add(Utils.CreateHeaderText("CameraProgram", "相机程序"));
            dgvData.Columns.Add(Utils.CreateHeaderText("CreateTime", "创建时间", 280));
            dgvData.Columns.Add(Utils.CreateHeaderText("UpdateTime", "更新时间", 280));

            // ========== 3. 操作列（编辑+删除按钮同列） ==========
            var actionColumn = new DataGridViewActionColumn();
            // 订阅操作按钮点击事件
            actionColumn.ActionButtonClicked += (rowData, actionType) =>
            {
                var barCode = rowData as BarCodeModel; // 转换为你的实体类
                if (barCode == null) return;

                // 处理编辑/删除逻辑
                switch (actionType)
                {
                    case "编辑":
                        //MessageBox.Show($"编辑编码：{barCode.Name}");
                        _editForm.Data = barCode;
                        _editForm.ShowDialog();
                        break;
                    case "删除":
                        if (MessageBox.Show($"确认删除 {barCode.Name} 吗？", "提示", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        {
                            _barCode.Delete(barCode);
                            LoadPageData();
                        }
                        break;
                }
            };
            dgvData.Columns.Add(actionColumn);
            // 行高
            dgvData.RowTemplate.Height = 50;
            HomeUiTheme.StyleDataGrid(dgvData);
            // 参数配置页表格与表头统一 15pt
            dgvData.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft YaHei UI", 15F, FontStyle.Bold, GraphicsUnit.Point);
            dgvData.DefaultCellStyle.Font = new Font("Microsoft YaHei UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            dgvData.ColumnHeadersHeight = 48;
            dgvData.RowTemplate.Height = 52;
        }

        private void ApplyParametersChrome()
        {
            BackColor = HomeUiTheme.AppBg;
            StartPosition = FormStartPosition.CenterParent;

            foreach (var gb in new[] { groupBox4, groupBox1, groupBox3, groupBox2 })
            {
                gb.ForeColor = Color.FromArgb(30, 41, 59);
            }

            HomeUiTheme.StylePrimaryButton(btnSave);
            HomeUiTheme.StyleSecondaryButton(btnAddCode);
            HomeUiTheme.StyleSecondaryButton(btnPrevPage);
            HomeUiTheme.StyleSecondaryButton(btnNextPage);
            HomeUiTheme.StyleSecondaryButton(btnClose);
            HomeUiTheme.StyleSecondaryButton(btnSelectBgImage);

            Home.SetDoubleBuffered(dgvData);
            Home.SetDoubleBuffered(panel1);
        }


        void InitData()
        {
            if (ParameterData != null)
            {
                txtHarnessName.Text = ParameterData.HarnessName;
                txtSpec.Text = ParameterData.Spec;
                radCameraOpen.Checked = ParameterData.CameraStatus;
                txtBgImagePath.Text = ParameterData.BgImagePath;
                chkDrvVanityCurr.Checked = ParameterData.IsDrvVanityCurrEnabled;
                chkDrvReadingCurr.Checked = ParameterData.IsDrvReadingCurrEnabled;
                chkPassVanityCurr.Checked = ParameterData.IsPassVanityCurrEnabled;
                chkPassReadingCurr.Checked = ParameterData.IsPassReadingCurrEnabled;
                chkMainReadingCurr.Checked = ParameterData.IsMainReadingCurrEnabled;
                chkUsbCurr.Checked = ParameterData.IsUsbCurrEnabled;

                txtDrvVanityCurrUp.Text = ParameterData.DrvVanityCurrUp.ToString("0.00");
                txtDrvVanityCurrLow.Text = ParameterData.DrvVanityCurrLow.ToString("0.00");
                txtDrvReadingCurrUp.Text = ParameterData.DrvReadingCurrUp.ToString("0.00");
                txtDrvReadingCurrLow.Text = ParameterData.DrvReadingCurrLow.ToString("0.00");
                txtPassVanityCurrUp.Text = ParameterData.PassVanityCurrUp.ToString("0.00");
                txtPassVanityCurrLow.Text = ParameterData.PassVanityCurrLow.ToString("0.00");
                txtPassReadingCurrUp.Text = ParameterData.PassReadingCurrUp.ToString("0.00");
                txtPassReadingCurrLow.Text = ParameterData.PassReadingCurrLow.ToString("0.00");
               
                txtMainReadingCurrUp.Text = ParameterData.MainReadingCurrUp.ToString("0.00");
                txtMainReadingCurrLow.Text = ParameterData.MainReadingCurrLow.ToString("0.00");
                txtUsbCurrUp.Text = ParameterData.UsbCurrUp.ToString("0.00");
                txtUsbCurrLow.Text = ParameterData.UsbCurrLow.ToString("0.00");
                ParameterId = ParameterData.Id;
                //编辑放开新增条形码按钮
                //btnAddCode.Enabled = true;
            }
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



        private void btnAddCode_Click(object sender, EventArgs e)
        {
            if (ParameterId < 1)
            {
                MessageBox.Show("请先[保存参数配置]再添加条码");
                return; 
            }
            _editForm.ParameterId = ParameterId;
            _editForm.ShowDialog();
        }

        private void btnSelectBgImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                txtBgImagePath.Text = openFileDialog.FileName;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            long id = 0;
            if (ParameterData == null)
            {
                id = _parameter.Insert(new ParameterModel
                {
                    HarnessName = txtHarnessName.Text,
                    Spec = txtSpec.Text,
                    CameraStatus = radCameraOpen.Checked,
                    BgImagePath = txtBgImagePath.Text,
                    IsDrvVanityCurrEnabled = chkDrvVanityCurr.Checked,
                    IsDrvReadingCurrEnabled = chkDrvReadingCurr.Checked,
                    IsPassVanityCurrEnabled = chkPassVanityCurr.Checked,
                    IsPassReadingCurrEnabled = chkPassReadingCurr.Checked,
                    IsMainReadingCurrEnabled = chkMainReadingCurr.Checked,
                    IsUsbCurrEnabled = chkUsbCurr.Checked,
                    DrvVanityCurrUp = TryDecimal(txtDrvVanityCurrUp.Text),
                    DrvVanityCurrLow = TryDecimal(txtDrvVanityCurrLow.Text),
                    DrvReadingCurrUp = TryDecimal(txtDrvReadingCurrUp.Text),
                    DrvReadingCurrLow = TryDecimal(txtDrvReadingCurrLow.Text),
                    PassVanityCurrUp = TryDecimal(txtPassVanityCurrUp.Text),
                    PassVanityCurrLow = TryDecimal(txtPassVanityCurrLow.Text),
                    PassReadingCurrUp = TryDecimal(txtPassReadingCurrUp.Text),
                    PassReadingCurrLow = TryDecimal(txtPassReadingCurrLow.Text),
                  
                    MainReadingCurrUp = TryDecimal(txtMainReadingCurrUp.Text),
                    MainReadingCurrLow = TryDecimal(txtMainReadingCurrLow.Text),
                    UsbCurrUp = TryDecimal(txtUsbCurrUp.Text),
                    UsbCurrLow = TryDecimal(txtUsbCurrLow.Text),
                    CreateTime = DateTime.Now,
                });
                //新增成功放开新增条形码按钮
                if (id > 0)
                {
                    //btnAddCode.Enabled = true;
                    ParameterId = id;
                }
            }
            else
            {
                ParameterData.HarnessName = txtHarnessName.Text;
                ParameterData.Spec = txtSpec.Text;
                ParameterData.CameraStatus = radCameraOpen.Checked;
                ParameterData.BgImagePath = txtBgImagePath.Text;
                ParameterData.IsDrvVanityCurrEnabled = chkDrvVanityCurr.Checked;
                ParameterData.IsDrvReadingCurrEnabled = chkDrvReadingCurr.Checked;
                ParameterData.IsPassVanityCurrEnabled = chkPassVanityCurr.Checked;
                ParameterData.IsPassReadingCurrEnabled = chkPassReadingCurr.Checked;
                ParameterData.IsMainReadingCurrEnabled = chkMainReadingCurr.Checked;
                ParameterData.IsUsbCurrEnabled = chkUsbCurr.Checked;
                ParameterData.DrvVanityCurrUp = TryDecimal(txtDrvVanityCurrUp.Text);
                ParameterData.DrvVanityCurrLow = TryDecimal(txtDrvVanityCurrLow.Text);
                ParameterData.DrvReadingCurrUp = TryDecimal(txtDrvReadingCurrUp.Text);
                ParameterData.DrvReadingCurrLow = TryDecimal(txtDrvReadingCurrLow.Text);
                ParameterData.PassVanityCurrUp = TryDecimal(txtPassVanityCurrUp.Text);
                ParameterData.PassVanityCurrLow = TryDecimal(txtPassVanityCurrLow.Text);
                ParameterData.PassReadingCurrUp = TryDecimal(txtPassReadingCurrUp.Text);
                ParameterData.PassReadingCurrLow = TryDecimal(txtPassReadingCurrLow.Text);
                ParameterData.MainReadingCurrUp = TryDecimal(txtMainReadingCurrUp.Text);
                ParameterData.MainReadingCurrLow = TryDecimal(txtMainReadingCurrLow.Text);
                ParameterData.UsbCurrUp = TryDecimal(txtUsbCurrUp.Text);
                ParameterData.UsbCurrLow = TryDecimal(txtUsbCurrLow.Text);
                ParameterData.UpdateTime = DateTime.Now;
                id = _parameter.Update(ParameterData) ? ParameterData.Id : 0;
            }
            MessageBox.Show(id > 0 ? "保存成功!" : "保存失败!");

            if (id > 0) OnDataParametersSaved?.Invoke(); // 关键：触发事件通知刷新
        }

        decimal TryDecimal(string str)
        {
            decimal.TryParse(str, out var d);
            return d;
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
            // 先获取总页数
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
        private void LoadPageData()
        {
            try
            {
                // 1. 更新全局分页参数
                _searchParam.PageIndex = _currentPage;
                _searchParam.PageSize = _pageSize;
                // 更新模糊查询条件（从搜索框获取）
                _searchParam.LikeConditions.Clear();
                //_searchParam.LikeConditions.Add("Code", txtSearchCode.Text.Trim());
                //_searchParam.LikeConditions.Add("Result", cbxSearchResult.Text.Trim());
                
                string harnessName = txtHarnessName.Text.Trim();
                if (!string.IsNullOrEmpty(harnessName))
                {
                    var paramsWithName = _parameter.QueryWhere($"HarnessName = '{harnessName}'");
                    if (paramsWithName != null && paramsWithName.Count > 0)
                    {
                         var ids = string.Join(",", paramsWithName.Select(p => p.Id));
                         _searchParam.WhereSql = $" ParameterId IN ({ids}) ";
                    }
                    else
                    {
                         _searchParam.WhereSql = $" ParameterId={ParameterId} ";
                    }
                }
                else
                {
                    _searchParam.WhereSql = $" ParameterId={ParameterId} ";
                }

                // 2. 调用分页查询
                PageResult<BarCodeModel> pageResult = _barCode.QueryPage(_searchParam);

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


        private void Parameters_Load(object sender, EventArgs e)
        {
            InitData();
            LoadPageData();
            //if (ParameterId < 1)
            //{
            //    btnAddCode.Enabled = false;
            //}
        }
    }
}
