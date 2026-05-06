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
    public partial class PrintCode : Form
    {
        public BarCodeModel BarCodeData { get; set; }

        private readonly BaseRepository<PrintRecordModel> _printRecord = new BaseRepository<PrintRecordModel>();



        private int _currentPage = 1; // 当前页码 
        private int _pageSize = Utils.DefaultPageSize;
        private readonly PageQueryParam _searchParam = new PageQueryParam(); // 搜索+分页参数

        public PrintCode()
        {
            InitializeComponent();

            InitDataGridViewColumns();

            // 绑定行新增事件（生成序号）
            dgvData.RowsAdded += dgvData_RowsAdded;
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
            dgvData.Columns.Add(Utils.CreateHeaderText("Name", "名称"));
            dgvData.Columns.Add(Utils.CreateHeaderText("RoofCode", "顶棚代号"));
            dgvData.Columns.Add(Utils.CreateHeaderText("FactoryCode", "工厂代号"));
            dgvData.Columns.Add(Utils.CreateHeaderText("ProductCode", "产品代号"));
            dgvData.Columns.Add(Utils.CreateHeaderText("CertNo", "行驶认证号", 230));
            dgvData.Columns.Add(Utils.CreateHeaderText("ResultCode", "条形码", 240));
            dgvData.Columns.Add(Utils.CreateHeaderText("CreateTime", "创建时间", 280));
            dgvData.Columns.Add(Utils.CreateHeaderText("UpdateTime", "更新时间", 280));

            // 行高
            dgvData.RowTemplate.Height = 50;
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


        void InitData()
        {
            if (BarCodeData != null)
            {
                txtName.Text = BarCodeData.Name;
                txtCertNo.Text = BarCodeData.CertNo;
                txtFactoryCode.Text = BarCodeData.FactoryCode;
                txtProductCode.Text = BarCodeData.ProductCode;
                txtRoofCode.Text = BarCodeData.RoofCode;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPrintCode_Click(object sender, EventArgs e)
        {
            //if (!UserForm.IsAdmin)
            //{
            //    MessageBox.Show("无权限操作!");
            //    return;
            //}
            if (BarCodeData == null)
            {
                MessageBox.Show("请先选择条形码!");
                return;
            }
            btnPrintCode.Enabled = false;
            btnPrintCode.Text = "打印中";

            var date = DateTime.Now.Date;
            int dailySerial = _printRecord.Count($" ParameterId={BarCodeData.ParameterId} and CreateTime>= '{date}' and CreateTime<='{date.AddDays(1)}' ");

            string resultCode = "";
            int result = 0;
            int.TryParse(txtPrintCount.Text, out int printCount);
            if (printCount > 0)
            {
                for (var i = 0; i < printCount; i++)
                {
                    dailySerial++;
                    var re = new PrintService().Print(dailySerial, BarCodeData, out resultCode);
                    if (re)
                        result++;
                }
            }
            else
            {
                dailySerial++;
                var re = new PrintService().Print(dailySerial, BarCodeData, out resultCode);
                if (re)
                    result++;
            }


            btnPrintCode.Enabled = true;
            btnPrintCode.Text = "确认打印";

            LoadPageData();
            MessageBox.Show($"成功打印{result}次");
        }

        /*

        void Print(int dailySerial)
        {

            StringBuilder log = new StringBuilder();
            try
            {
                // 1-7位固定值
                string fixed7Digits = txtRoofCode.Text.Trim() + " " + txtFactoryCode.Text.Trim() + txtProductCode.Text.Trim();
                int year = DateTime.Now.Year;                      // 年份（26=1、27=2、28=3...）
                int dayOfYear = DateTime.Now.DayOfYear;                // 年积日（1-365）
                //int dailySerial = 500;              // 当日流水码（0开始，转36进制后占3位）
                // 生成条形码
                string barcode = BarCodeHelper.GenerateBarcode(fixed7Digits.Replace(" ", ""), year, dayOfYear, dailySerial);

                // 3. 定义需要替换的字段和对应的值（键为占位符名称，值为替换后的内容）
                Dictionary<string, string> replaceDict = new Dictionary<string, string>()
                {
                    { "partno", BarCodeData.Name },//产品名称
                    { "code", barcode },//二维码
                    { "part_code", BarCodeData.RoofCode },//顶棚代号
                    { "supplier_code", BarCodeData.FactoryCode },//工厂代号
                    { "code_l", fixed7Digits },//二维码左
                    { "code_r", barcode.Substring(7) },//条码右
                    { "tac", BarCodeData.CertNo },//型式验证码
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

                new PrinterHelper().PrintText(resultContent, log);
                _printRecord.Insert(new PrintRecordModel
                {
                    CertNo = BarCodeData.CertNo,
                    FactoryCode = BarCodeData.FactoryCode,
                    Name = BarCodeData.Name,
                    ParameterId = BarCodeData.ParameterId,
                    ProductCode = BarCodeData.ProductCode,
                    ResultCode = barcode,
                    RoofCode = BarCodeData.RoofCode,
                });
            }
            catch (Exception ex)
            {
                log.Append($"{ex.Message}");
            }
            finally
            {

                var logInfo = log.ToString();
                if (!string.IsNullOrEmpty(logInfo))
                    LogHelper.Log(logInfo);
            }
        }

        */
        private void PrintCode_Load(object sender, EventArgs e)
        {
            InitData();
            LoadPageData();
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

                // 2. 调用分页查询
                PageResult<PrintRecordModel> pageResult = _printRecord.QueryPage(_searchParam);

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
