using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ElectricalApp
{
    public partial class Home : Form
    {
        private readonly BaseRepository<BusinessLogModel> _businessLog = new BaseRepository<BusinessLogModel>();
        private readonly BaseRepository<ParameterModel> _parameter = new BaseRepository<ParameterModel>();
        private readonly BaseRepository<BarCodeModel> _barCode = new BaseRepository<BarCodeModel>();
        private readonly BaseRepository<TestRecordModel> _testRecord = new BaseRepository<TestRecordModel>();
        private readonly BaseRepository<PrintRecordModel> _printRecord = new BaseRepository<PrintRecordModel>();
        private static string CurrentProject = "";

        private int _currentPage = 1; // 当前页码 
        private int _pageSize = Utils.DefaultPageSize;
        private readonly PageQueryParam _searchParam = new PageQueryParam(); // 搜索+分页参数

        private PrintCode _editPrintCode;

        public static Home Instance { get; private set; }
        public Home()
        {
            InitializeComponent();
            Instance = this;

            _editPrintCode = new PrintCode();

            // Configure Status Indicators
            ConfigureStatusLabel(radVanityOK);
            ConfigureStatusLabel(radVision1OK);
            ConfigureStatusLabel(radVision2OK);

            radVanityFail.Hide();
            radVision1Fail.Hide();
            radVision2Fail.Hide();
            
            radDrvReadingCurrFail.Hide();
            radDrvReadingCurrOK.Hide();
            radDrvVanityCurrFail.Hide();
            radDrvVanityCurrOK.Hide();
            radPassReadingCurrFail.Hide();
            radPassReadingCurrOK.Hide();
            radPassVanityCurrFail.Hide();
            radPassVanityCurrOK.Hide();

            // Initialize Result Status
            labResultStatus.Text = "NC";
            labResultStatus.ForeColor = Color.White;


            InitDataGridViewColumns();

            // 绑定行新增事件（生成序号）
            dgvData.RowsAdded += dgvData_RowsAdded;
            dgvData.CellFormatting += dgvData_CellFormatting;

            // 开启双缓冲减少闪烁
            this.DoubleBuffered = true;
            SetDoubleBuffered(panel6);
            SetDoubleBuffered(tlpCenterDetails);
            
            InitData();
        }

        public static void SetDoubleBuffered(Control control)
        {
            if (System.Windows.Forms.SystemInformation.TerminalServerSession)
                return;
            System.Reflection.PropertyInfo aProp = typeof(System.Windows.Forms.Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            aProp.SetValue(control, true, null);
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
            dgvData.Columns.Add(Utils.CreateHeaderText("Index", "序号", 80));
            dgvData.Columns.Add(Utils.CreateHeaderText("Id", "主键", isVisible: false));
            dgvData.Columns.Add(Utils.CreateHeaderText("HarnessName", "线束名称"));
            dgvData.Columns.Add(Utils.CreateHeaderText("BarCodeName", "二维码名称"));
            dgvData.Columns.Add(Utils.CreateHeaderText("IsResultOK", "最终检测结果", 100));
            dgvData.Columns.Add(Utils.CreateHeaderText("ResultCode", "条形码", 100));
            
            var colDrvVanity = Utils.CreateHeaderText("DrvVanityCurr", "主驾化妆灯电流值(uA)", 120);
            colDrvVanity.DefaultCellStyle.Format = "0.00";
            dgvData.Columns.Add(colDrvVanity);

            var colDrvReading = Utils.CreateHeaderText("DrvReadingCurr", "主驾阅读灯电流值(uA)", 120);
            colDrvReading.DefaultCellStyle.Format = "0.00";
            dgvData.Columns.Add(colDrvReading);

            var colPassVanity = Utils.CreateHeaderText("PassVanityCurr", "副驾化妆灯电流值(uA)", 120);
            colPassVanity.DefaultCellStyle.Format = "0.00";
            dgvData.Columns.Add(colPassVanity);

            var colPassReading = Utils.CreateHeaderText("PassReadingCurr", "副驾阅读灯电流值(uA)", 120);
            colPassReading.DefaultCellStyle.Format = "0.00";
            dgvData.Columns.Add(colPassReading);

            dgvData.Columns.Add(Utils.CreateHeaderText("IsCurrentOK", "电流检测结果", 100));
            dgvData.Columns.Add(Utils.CreateHeaderText("IsVision1OK", "视觉1检测结果", 100));
            dgvData.Columns.Add(Utils.CreateHeaderText("IsVision2OK", "视觉2检测结果", 100));
            var colCreateTime = Utils.CreateHeaderText("CreateTime", "创建时间", 160);
            colCreateTime.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss";
            dgvData.Columns.Add(colCreateTime);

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

        private void dgvData_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null)
                return;

            string columnName = dgvData.Columns[e.ColumnIndex].Name;
            if ((columnName == "IsResultOK" || columnName == "IsCurrentOK" || columnName == "IsVision1OK" || columnName == "IsVision2OK") && e.Value is bool)
            {
                bool value = (bool)e.Value;
                e.Value = value ? "OK" : "NOK";
                e.CellStyle.ForeColor = value ? Color.Green : Color.Red;
                e.FormattingApplied = true;
            }
        }
        void InitData()
        {
            try
            {
                var data = _parameter.GetAll();

                // 构造下拉框数据源（增加默认选项）
                var list = new List<ParameterModel>();
                list.Add(new ParameterModel { Id = -1, HarnessName = "请选择线束" });
                if (data != null)
                {
                    // Merge same name (Distinct by HarnessName)
                    var distinctData = data.GroupBy(x => x.HarnessName).Select(x => x.First()).ToList();
                    list.AddRange(distinctData);
                }

                cbBoxProduct.SelectedIndexChanged -= cbBoxProduct_SelectedIndexChanged;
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
            catch (Exception ex)
            {
                LogHelper.Log(ex);
                MessageBox.Show($"加载线束数据失败: {ex.Message}");
            }
        }
        private void btnParameter_Click(object sender, EventArgs e)
        {
            PasswordForm passwordForm = new PasswordForm();
            passwordForm.ShowDialog();
            if (!passwordForm.IsVerified) return;

            ProductForm parameters = new ProductForm();
            parameters.ShowDialog();
            InitData();
        }


        private void btnPrint_Click(object sender, EventArgs e)
        {
            var boxCode = (cobBoxCode.SelectedItem as BarCodeModel);
            if (boxCode == null)
            {
                MessageBox.Show("请选择条形码!");
                return;
            }

            PasswordForm passwordForm = new PasswordForm();
            passwordForm.ShowDialog();
            if (!passwordForm.IsVerified) return;

            _editPrintCode.BarCodeData = boxCode;
            _editPrintCode.ShowDialog();
        }

        private void btnChangeUser_Click(object sender, EventArgs e)
        {
            UserForm userForm = new UserForm();
            userForm.ShowDialog();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchForm searchForm = new SearchForm();
            searchForm.ShowDialog();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
        }

        private void ConfigureStatusLabel(RadioButton rb)
        {
            rb.AutoCheck = false;
            rb.Appearance = Appearance.Button;
            rb.FlatStyle = FlatStyle.Flat;
            rb.FlatAppearance.BorderSize = 0;
            rb.BackColor = Color.FromArgb(0,139,139);
            rb.ForeColor = Color.White;
            rb.Text = "NC";
            rb.Show();
        }

        private void UpdateStatusLabel(RadioButton rb, bool? isSuccess)
        {
            if (isSuccess.HasValue)
            {
                rb.Text = isSuccess.Value ? "OK" : "NOK";
                rb.ForeColor = isSuccess.Value ? Color.Green : Color.Red;
            }
            else
            {
                rb.Text = "NC";
                rb.ForeColor = Color.White;
            }
        }

        public void Testing(CurrentRequestDto currentRequest)
        {
            var product = (cbBoxProduct.SelectedItem as ParameterModel);
            if (product == null)
            {
                MessageBox.Show("请选择线束!");
                return;
            }
            var boxCode = (cobBoxCode.SelectedItem as BarCodeModel);
            if (boxCode == null)
            {
                MessageBox.Show("请选择条形码!");
                return;
            }
            // Ensure we use the correct ParameterModel associated with the selected BarCode
            if (boxCode.ParameterId > 0 && boxCode.ParameterId != product.Id)
            {
                 var realProducts = _parameter.QueryWhere($"Id={boxCode.ParameterId}");
                 if (realProducts != null && realProducts.Count > 0)
                     product = realProducts[0];
            }

            btnCheck.Text = "检测中。。。";
            btnCheck.Enabled = false;
            
            labResultStatus.Text = "NC";
            labResultStatus.ForeColor = Color.White;
            UpdateStatusLabel(radVanityOK, null);
            UpdateStatusLabel(radVision1OK, null);
            UpdateStatusLabel(radVision2OK, null);

            var cameraPort01 = int.TryParse(ConfigurationManager.AppSettings["CameraPort01"], out int port01) ? port01 : 8000;
            var cameraPort02 = int.TryParse(ConfigurationManager.AppSettings["CameraPort02"], out int port02) ? port02 : 8001;
            var cameraCode01 = ConfigurationManager.AppSettings["CameraCode01"] ?? "TC01#";
            var cameraCode02 = ConfigurationManager.AppSettings["CameraCode02"] ?? "TC02#";

            var batchId = Utils.GetId();
            try
            {
                /*
                StringBuilder logSendChangeProjectTcp = new StringBuilder();
                if (CurrentProject != boxCode.CameraProgram)
                {
                    CurrentProject = boxCode.CameraProgram;
                    var pCode = "";
                    if (CurrentProject == "J01有窗")
                        pCode = ConfigurationManager.AppSettings["ProjectCode01"];
                    if (CurrentProject == "J01无窗")
                        pCode = ConfigurationManager.AppSettings["ProjectCode02"];

                    if (!string.IsNullOrEmpty(pCode))
                    {
                        btnCheck.Text = $"切换视觉设备,需等{Utils.DelaySendChangeProjectTcp / 1000}秒";
                        btnCheck.BackColor = Color.Yellow;
                        var bl = new CameraHelper().SendChangeProjectTcp(logSendChangeProjectTcp, cameraPort01, pCode);
                        if (bl)
                        {
                            Task.Delay(Utils.DelaySendChangeProjectTcp).Wait();
                            btnCheck.Text = "检测中。。。";
                        }
                        btnCheck.BackColor = SystemColors.Control;
                    }
                }
                */
                var resuls = new ConcurrentBag<CkResultDto>();

                var taskList = new List<Task>();
                if (product.CameraStatus)
                {
                    taskList.Add(Task.Factory.StartNew(() =>
                    {
                        StringBuilder log = new StringBuilder();
                        var isSuccess = false;
                        var imgPath = new CameraHelper().SendCaptureCommandViaTcp(log, cameraPort01, cameraCode01, batchId, out isSuccess);
                        resuls.Add(new CkResultDto
                        {
                            CkResultType = CkResultType.Camera01,
                            ImaPath = imgPath,
                            Log = log.ToString(),
                            IsSuccess = isSuccess
                        });
                    }));

                    taskList.Add(Task.Factory.StartNew(() =>
                    {
                        StringBuilder log = new StringBuilder();
                        var isSuccess = false;
                        var imgPath = new CameraHelper().SendCaptureCommandViaTcp(log, cameraPort02, cameraCode02, batchId, out isSuccess);
                        resuls.Add(new CkResultDto
                        {
                            CkResultType = CkResultType.Camera02,
                            ImaPath = imgPath,
                            Log = log.ToString(),
                            IsSuccess = isSuccess
                        });
                    }));

                    Task.WaitAll(taskList.ToArray());
                }

                string noPicturePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sysimg", "noPicture.png");
                if (!File.Exists(noPicturePath))
                {
                     noPicturePath = @"E:\Csharp项目\j01-eletric-check-master\ElectricalApp\sysimg\noPicture.png";
                }

                if (product.CameraStatus)
                {
                    var cam1Path = resuls.FirstOrDefault(f => f.CkResultType == CkResultType.Camera01)?.ImaPath;
                    if (!string.IsNullOrEmpty(cam1Path) && File.Exists(cam1Path))
                    {
                        try
                        {
                            piBoxVision1.ImageLocation = cam1Path;
                            piBoxVision1.Load();
                            piBoxVision1.Refresh();
                        }
                        catch (Exception ex)
                        {
                            LogHelper.Log(ex);
                            piBoxVision1.ImageLocation = noPicturePath;
                        }
                    }
                    else
                    {
                         piBoxVision1.ImageLocation = noPicturePath;
                    }

                    var cam2Path = resuls.FirstOrDefault(f => f.CkResultType == CkResultType.Camera02)?.ImaPath;
                    if (!string.IsNullOrEmpty(cam2Path) && File.Exists(cam2Path))
                    {
                        try
                        {
                            piBoxVision2.ImageLocation = cam2Path;
                            piBoxVision2.Load();
                            piBoxVision2.Refresh();
                        }
                        catch (Exception ex)
                        {
                             LogHelper.Log(ex);
                             piBoxVision2.ImageLocation = noPicturePath;
                        }
                    }
                     else
                    {
                         piBoxVision2.ImageLocation = noPicturePath;
                    }
                }
                else
                {
                     piBoxVision1.ImageLocation = noPicturePath;
                     piBoxVision2.ImageLocation = noPicturePath;
                }

                //var testLog = $";img1:{resuls.FirstOrDefault(f => f.CkResultType == CkResultType.Camera01)?.ImaPath},ok1:{File.Exists(resuls.FirstOrDefault(f => f.CkResultType == CkResultType.Camera01)?.ImaPath)};";
                //testLog += $"img2:{resuls.FirstOrDefault(f => f.CkResultType == CkResultType.Camera02)?.ImaPath},ok2:{File.Exists(resuls.FirstOrDefault(f => f.CkResultType == CkResultType.Camera02)?.ImaPath)}";

                Task.Run(() =>
                {
                    var logs = resuls.Select(f => f.Log).ToList();
                    _businessLog.Insert(new BusinessLogModel
                    {
                        Id = Utils.GetId(),
                        BusinessId = batchId,
                        Log = string.Join(";", logs),
                        //Log = string.Join(";", logs)+ testLog,
                        CreateTime = DateTime.Now
                    });
                });

                txtDrvVanityCurr.Text = currentRequest.driver_vanity_light.ToString("0.00");
                txtDrvReadingCurr.Text = currentRequest.driver_reading_light.ToString("0.00");
                txtPassVanityCurr.Text = currentRequest.passenger_vanity_light.ToString("0.00");
                txtPassReadingCurr.Text = currentRequest.passenger_reading_light.ToString("0.00");



                var cameral01IsSuccess = resuls.FirstOrDefault(f => f.CkResultType == CkResultType.Camera01)?.IsSuccess;
                UpdateStatusLabel(radVision1OK, cameral01IsSuccess);


                var cameral02IsSuccess = resuls.FirstOrDefault(f => f.CkResultType == CkResultType.Camera02)?.IsSuccess;
                UpdateStatusLabel(radVision2OK, cameral02IsSuccess);

                string greenPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sysimg", "green.png");
                if (!File.Exists(greenPath))
                {
                    // Fallback to source directory for debugging
                    greenPath = @"E:\Csharp项目\j01-eletric-check-master\ElectricalApp\sysimg\green.png";
                }

                string redPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sysimg", "red.png");
                if (!File.Exists(redPath))
                {
                    redPath = @"E:\Csharp项目\j01-eletric-check-master\ElectricalApp\sysimg\red.png";
                }

                // Reset Status Icons
                pbPassVanityStatus.ImageLocation = null;
                pbPassReadingStatus.ImageLocation = null;
                pbDrvVanityStatus.ImageLocation = null;
                pbDrvReadingStatus.ImageLocation = null;
                pbMainReadingStatus.ImageLocation = null;
                pbUsbCurrStatus.ImageLocation = null;

                // Handle Visibility based on Configuration
                lblMainReadingCurr.Visible = product.IsMainReadingCurrEnabled;
                txtMainReadingCurr.Visible = product.IsMainReadingCurrEnabled;
                pbMainReadingStatus.Visible = product.IsMainReadingCurrEnabled;

                lblUsbCurr.Visible = product.IsUsbCurrEnabled;
                txtUsbCurr.Visible = product.IsUsbCurrEnabled;
                pbUsbCurrStatus.Visible = product.IsUsbCurrEnabled;

                var isCurrentOK = true;
                if (product.IsDrvVanityCurrEnabled && currentRequest.driver_vanity_light >= 0)
                {
                    bool ok = currentRequest.driver_vanity_light >= product.DrvVanityCurrLow && currentRequest.driver_vanity_light <= product.DrvVanityCurrUp;
                    if (!ok) isCurrentOK = false;
                    pbDrvVanityStatus.ImageLocation = ok ? greenPath : redPath;
                }

                if (product.IsDrvReadingCurrEnabled && currentRequest.driver_reading_light >= 0)
                {
                    bool ok = currentRequest.driver_reading_light >= product.DrvReadingCurrLow && currentRequest.driver_reading_light <= product.DrvReadingCurrUp;
                    if (!ok) isCurrentOK = false;
                    pbDrvReadingStatus.ImageLocation = ok ? greenPath : redPath;
                }

                if (product.IsPassVanityCurrEnabled && currentRequest.passenger_vanity_light >= 0)
                {
                    bool ok = currentRequest.passenger_vanity_light >= product.PassVanityCurrLow && currentRequest.passenger_vanity_light <= product.PassVanityCurrUp;
                    if (!ok) isCurrentOK = false;
                    pbPassVanityStatus.ImageLocation = ok ? greenPath : redPath;
                }

                if (product.IsPassReadingCurrEnabled && currentRequest.passenger_reading_light >= 0)
                {
                    bool ok = currentRequest.passenger_reading_light >= product.PassReadingCurrLow && currentRequest.passenger_reading_light <= product.PassReadingCurrUp;
                    if (!ok) isCurrentOK = false;
                    pbPassReadingStatus.ImageLocation = ok ? greenPath : redPath;
                }

                if (product.IsMainReadingCurrEnabled && currentRequest.main_read_light >= 0)
                {
                    bool ok = currentRequest.main_read_light >= product.MainReadingCurrLow && currentRequest.main_read_light <= product.MainReadingCurrUp;
                    if (!ok) isCurrentOK = false;
                    pbMainReadingStatus.ImageLocation = ok ? greenPath : redPath;
                    txtMainReadingCurr.Text = currentRequest.main_read_light.ToString("0.00");
                }

                if (product.IsUsbCurrEnabled && currentRequest.msg_payload_USB >= 0)
                {
                    bool ok = currentRequest.msg_payload_USB >= product.UsbCurrLow && currentRequest.msg_payload_USB <= product.UsbCurrUp;
                    if (!ok) isCurrentOK = false;
                    pbUsbCurrStatus.ImageLocation = ok ? greenPath : redPath;
                    txtUsbCurr.Text = currentRequest.msg_payload_USB.ToString("0.00");
                }

                UpdateStatusLabel(radVanityOK, isCurrentOK);

                var isResultOK = isCurrentOK;
                if (product.CameraStatus)
                    isResultOK = isResultOK && resuls.All(f => f != null && f.IsSuccess);


                labResultStatus.Text = isResultOK ? "OK" : "NOK";
                labResultStatus.ForeColor = isResultOK ? Color.Green : Color.Red;
                string resultCode = "";
                if (isResultOK)
                {

                    var date = DateTime.Now.Date;
                    int dailySerial = _printRecord.Count($" ParameterId={boxCode.ParameterId} and CreateTime>= '{date}' and CreateTime<='{date.AddDays(1)}' ");
                    new PrintService().Print(dailySerial, boxCode, out resultCode);
                }

                _testRecord.Insert(new TestRecordModel
                {
                    HarnessName = product.HarnessName,
                    ParameterId = product.Id,
                    BarCodeId = boxCode.Id,
                    BarCodeName = boxCode.Name,
                    DrvVanityCurr = currentRequest.driver_vanity_light,
                    DrvReadingCurr = currentRequest.driver_reading_light,
                    PassVanityCurr = currentRequest.passenger_vanity_light,
                    PassReadingCurr = currentRequest.passenger_reading_light,
                    MainReadingCurr = currentRequest.main_read_light,
                    UsbCurr = currentRequest.msg_payload_USB,
                    IsCurrentOK = isCurrentOK,

                    IsVision1OK = (cameral01IsSuccess.HasValue && cameral01IsSuccess.Value),
                    IsVision2OK = (cameral02IsSuccess.HasValue && cameral02IsSuccess.Value),
                    Vision1Path = piBoxVision1.ImageLocation,
                    Vision2Path = piBoxVision2.ImageLocation,
                    IsResultOK = isResultOK,
                    Rule = JsonConvert.SerializeObject(product),
                    CameraProgram = boxCode.CameraProgram,
                    BatchId = batchId,
                    ResultCode = resultCode,
                });
                LoadPageData();
            }
            catch (Exception ex)
            {
                LogHelper.Log(ex);
                MessageBox.Show($"检测失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCheck.Enabled = true;
                btnCheck.Text = "检测结果";
            }



        }
        /// <summary>
        /// 切换相机
        /// </summary>
        void ChangeCamera(BarCodeModel boxCode, StringBuilder logSendChangeProjectTcp, int cameraPort)
        {
            if (CurrentProject == boxCode.CameraProgram)
                return;
            CurrentProject = boxCode.CameraProgram;
            var pCode = "";
            if (CurrentProject == "J01有窗")
                pCode = ConfigurationManager.AppSettings["ProjectCode01"];
            if (CurrentProject == "J01无窗")
                pCode = ConfigurationManager.AppSettings["ProjectCode02"];

            if (!string.IsNullOrEmpty(pCode))
            {
                btnCheck.BackColor = Color.Yellow;
                btnCheck.Text = $"切换视觉设备,需等{Utils.DelaySendChangeProjectTcp / 1000}秒";
                var bl = new CameraHelper().SendChangeProjectTcp(logSendChangeProjectTcp, cameraPort, pCode);
                Task.Delay(Utils.DelaySendChangeProjectTcp).Wait();
                if (bl)
                {
                    btnCheck.Text = "检测结果";
                    btnCheck.BackColor = SystemColors.Control;
                }
                else
                {
                    btnCheck.Text = "切换视觉设备失败";
                    btnCheck.BackColor = Color.Red;
                }
            }
        }
        private void Home_Load(object sender, EventArgs e)
        {
            InitData();
            LoadPageData();
        }

        private void cbBoxProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selectedProduct = cbBoxProduct.SelectedItem as ParameterModel;
            if (selectedProduct == null) return;
            
            var data = new List<BarCodeModel>();
            if (selectedProduct.Id != -1)
            {
                 string harnessName = selectedProduct.HarnessName?.Trim();
                 if (!string.IsNullOrEmpty(harnessName))
                 {
                     var paramsWithName = _parameter.QueryWhere($"HarnessName = '{harnessName}'");
                     if (paramsWithName != null && paramsWithName.Count > 0)
                     {
                         var paramIds = string.Join(",", paramsWithName.Select(p => p.Id));
                         if (!string.IsNullOrEmpty(paramIds))
                         {
                             var result = _barCode.QueryWhere($" ParameterId IN ({paramIds})");
                             if (result != null) data.AddRange(result);
                         }
                     }
                 }
            }

            var dataWithDefault = new List<BarCodeModel>()
            {
                new BarCodeModel { Name = "请选择条码", Id = -1 }
            };
            // 合并查询到的原始数据
            dataWithDefault.AddRange(data);
            cobBoxCode.DataSource = dataWithDefault;
            cobBoxCode.DisplayMember = "Name";
            cobBoxCode.ValueMember = "Id";
            cobBoxCode.SelectedIndex = 0;

            if (data == null || data.Count < 1)
                cobBoxCode.Text = string.Empty;

            // 设置背景图片
            if (!string.IsNullOrEmpty(selectedProduct.BgImagePath) && System.IO.File.Exists(selectedProduct.BgImagePath))
            {
                panel6.BackgroundImage = Image.FromFile(selectedProduct.BgImagePath);
                panel6.BackgroundImageLayout = ImageLayout.Stretch;
            }
            else
            {
                panel6.BackgroundImage = null;
            }

            // 根据配置动态显示/隐藏列
            panel6.SuspendLayout();
            tlpCenterDetails.SuspendLayout();
            try
            {
                if (dgvData.Columns.Contains("DrvVanityCurr"))
                    dgvData.Columns["DrvVanityCurr"].Visible = selectedProduct.IsDrvVanityCurrEnabled;

                if (dgvData.Columns.Contains("DrvReadingCurr"))
                    dgvData.Columns["DrvReadingCurr"].Visible = selectedProduct.IsDrvReadingCurrEnabled;

                if (dgvData.Columns.Contains("PassVanityCurr"))
                    dgvData.Columns["PassVanityCurr"].Visible = selectedProduct.IsPassVanityCurrEnabled;

                if (dgvData.Columns.Contains("PassReadingCurr"))
                    dgvData.Columns["PassReadingCurr"].Visible = selectedProduct.IsPassReadingCurrEnabled;

                if (dgvData.Columns.Contains("IsVision1OK"))
                    dgvData.Columns["IsVision1OK"].Visible = selectedProduct.CameraStatus;

                if (dgvData.Columns.Contains("IsVision2OK"))
                    dgvData.Columns["IsVision2OK"].Visible = selectedProduct.CameraStatus;

                // 动态显示/隐藏详细信息控件
                // 副驾驶侧化妆灯
                label31.Visible = selectedProduct.IsPassVanityCurrEnabled;
                txtPassVanityCurr.Visible = selectedProduct.IsPassVanityCurrEnabled;
                pbPassVanityStatus.Visible = selectedProduct.IsPassVanityCurrEnabled;

                // 副驾驶侧阅读灯
                label30.Visible = selectedProduct.IsPassReadingCurrEnabled;
                txtPassReadingCurr.Visible = selectedProduct.IsPassReadingCurrEnabled;
                pbPassReadingStatus.Visible = selectedProduct.IsPassReadingCurrEnabled;

                // 主驾驶侧化妆灯
                label28.Visible = selectedProduct.IsDrvVanityCurrEnabled;
                txtDrvVanityCurr.Visible = selectedProduct.IsDrvVanityCurrEnabled;
                pbDrvVanityStatus.Visible = selectedProduct.IsDrvVanityCurrEnabled;

                // 主驾驶侧阅读灯
                label23.Visible = selectedProduct.IsDrvReadingCurrEnabled;
                txtDrvReadingCurr.Visible = selectedProduct.IsDrvReadingCurrEnabled;
                pbDrvReadingStatus.Visible = selectedProduct.IsDrvReadingCurrEnabled;

                // USB模块电流
                lblUsbCurr.Visible = selectedProduct.IsUsbCurrEnabled;
                txtUsbCurr.Visible = selectedProduct.IsUsbCurrEnabled;
                pbUsbCurrStatus.Visible = selectedProduct.IsUsbCurrEnabled;

                // 主阅读灯电流
                lblMainReadingCurr.Visible = selectedProduct.IsMainReadingCurrEnabled;
                txtMainReadingCurr.Visible = selectedProduct.IsMainReadingCurrEnabled;
                pbMainReadingStatus.Visible = selectedProduct.IsMainReadingCurrEnabled;

                // 视觉检测
                tlpVision.Visible = selectedProduct.CameraStatus;
            }
            finally
            {
                tlpCenterDetails.ResumeLayout(true);
                panel6.ResumeLayout(true);
            }
        }

        private void cobBoxCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            var product = (cbBoxProduct.SelectedItem as ParameterModel) ?? new ParameterModel();
            var boxCode = (cobBoxCode.SelectedItem as BarCodeModel);
            if (boxCode != null && boxCode.Id > 0)
            {
                txtName.Text = boxCode.Name;
                txtCertNo.Text = boxCode.CertNo;
                txtFactoryCode.Text = boxCode.FactoryCode;
                //txtProductCode.Text = boxCode.ProductCode;
                txtRoofCode.Text = boxCode.RoofCode;
                //txtCameraProgram.Text = boxCode.CameraProgram;
                lblCameraPoints.Text = boxCode.CameraProgram;


                var cameraPort01 = int.TryParse(ConfigurationManager.AppSettings["CameraPort01"], out int port01) ? port01 : 8000;
                StringBuilder logSendChangeProjectTcp = new StringBuilder();
                ChangeCamera(boxCode, logSendChangeProjectTcp, cameraPort01);
                var log = logSendChangeProjectTcp.ToString();
                if (!string.IsNullOrEmpty(log))
                    LogHelper.Log(log);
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
                PageResult<TestRecordModel> pageResult = _testRecord.QueryPage(_searchParam);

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

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblMainReadingCurr_Click(object sender, EventArgs e)
        {

        }
    }
}
