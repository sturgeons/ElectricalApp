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
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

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
        private Label _lblVision1Badge = null!;
        private Label _lblVision2Badge = null!;

        public static Home Instance { get; private set; }
        public Home()
        {
            InitializeComponent();
            Instance = this;
            HomeUiTheme.StyleFooter(panel9, tlpFooterSplit, panelPaginationHost, btnPrevPage, lblPageInfo, btnNextPage, txtFooterLog);

            _editPrintCode = new PrintCode();

            ApplyResultPanelTheme();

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

            HomeUiTheme.StyleMainResultLabel(labResultStatus, "NC");

            InitDataGridViewColumns();

            // 绑定行新增事件（生成序号）
            dgvData.RowsAdded += dgvData_RowsAdded;
            dgvData.CellFormatting += dgvData_CellFormatting;

            // 开启双缓冲减少闪烁
            this.DoubleBuffered = true;
            SetDoubleBuffered(panel6);
            SetDoubleBuffered(tlpCenterDetails);

            SubscribeLogHelperUi();

            WireCurrentHostsCentering();
            // 线束/分页初始化需在 Load 之后：句柄未创建时不得 BeginInvoke（见 cbBoxProduct_SelectedIndexChanged）
            Load += Home_Load;
        }

        /// <summary>
        /// 六路电流：文本+状态灯在各自单元格内水平、垂直居中。
        /// </summary>
        private void WireCurrentHostsCentering()
        {
            void wire(Panel host, FlowLayoutPanel inner)
            {
                void center() => CenterCurrRowInner(host, inner);
                host.SizeChanged += (_, _) => center();
                inner.SizeChanged += (_, _) => center();
                center();
            }

            wire(flowHostPassVanityCurr, innerFlowPassVanityCurr);
            wire(flowHostPassReadingCurr, innerFlowPassReadingCurr);
            wire(flowHostUsbCurr, innerFlowUsbCurr);
            wire(flowHostMainReadingCurr, innerFlowMainReadingCurr);
            wire(flowHostDrvVanityCurr, innerFlowDrvVanityCurr);
            wire(flowHostDrvReadingCurr, innerFlowDrvReadingCurr);
            wire(panelPaginationHost, flowPaginationLeft);
        }

        private static void CenterCurrRowInner(Panel host, FlowLayoutPanel inner)
        {
            if (host.IsDisposed || inner.IsDisposed) return;
            if (!host.IsHandleCreated) return;
            inner.Left = Math.Max(0, (host.ClientSize.Width - inner.Width) / 2);
            inner.Top = Math.Max(0, (host.ClientSize.Height - inner.Height) / 2);
        }

        private void CenterAllCurrentRowInners()
        {
            CenterCurrRowInner(flowHostPassVanityCurr, innerFlowPassVanityCurr);
            CenterCurrRowInner(flowHostPassReadingCurr, innerFlowPassReadingCurr);
            CenterCurrRowInner(flowHostUsbCurr, innerFlowUsbCurr);
            CenterCurrRowInner(flowHostMainReadingCurr, innerFlowMainReadingCurr);
            CenterCurrRowInner(flowHostDrvVanityCurr, innerFlowDrvVanityCurr);
            CenterCurrRowInner(flowHostDrvReadingCurr, innerFlowDrvReadingCurr);
            CenterCurrRowInner(panelPaginationHost, flowPaginationLeft);
        }

        /// <summary>句柄未创建时不能 BeginInvoke；直接居中子面板在无句柄时由 CenterCurrRowInner 安全跳过。</summary>
        private void ScheduleCenterAllCurrentRowInners()
        {
            if (IsDisposed) return;
            if (IsHandleCreated)
                BeginInvoke(new Action(CenterAllCurrentRowInners));
            else
                CenterAllCurrentRowInners();
        }

        private const int FooterLogMaxLines = 10;

        /// <summary>
        /// 订阅 LogHelper.UiMessage，在底部文本框显示最近报错（与写文件并行）。
        /// </summary>
        private void SubscribeLogHelperUi()
        {
            LogHelper.UiMessage += OnLogHelperUiMessage;
        }

        private void OnLogHelperUiMessage(string message)
        {
            if (IsDisposed) return;
            var line = $"{DateTime.Now:HH:mm:ss} {message}";
            if (InvokeRequired)
            {
                if (!IsHandleCreated) return;
                try { BeginInvoke(new Action(() => OnLogHelperUiMessage(message))); }
                catch (ObjectDisposedException) { }
                catch (InvalidOperationException) { }
                return;
            }
            AppendFooterLog(line);
        }

        private void AppendFooterLog(string line)
        {
            if (txtFooterLog.IsDisposed) return;
            line = line.Replace("\r\n", " ").Replace('\r', ' ').Replace('\n', ' ').Trim();
            if (line.Length == 0) return;

            var lines = txtFooterLog.Lines.Where(s => !string.IsNullOrEmpty(s)).ToList();
            lines.Add(line);
            if (lines.Count > FooterLogMaxLines)
                lines.RemoveRange(0, lines.Count - FooterLogMaxLines);
            txtFooterLog.Lines = lines.ToArray();
            txtFooterLog.SelectionStart = txtFooterLog.TextLength;
            txtFooterLog.SelectionLength = 0;
            txtFooterLog.ScrollToCaret();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            LogHelper.UiMessage -= OnLogHelperUiMessage;
            base.OnFormClosed(e);
        }

        private void SetAllCurrentStatusLightsIdle()
        {
            marqueePassVanityCurr.SetIdle();
            marqueePassReadingCurr.SetIdle();
            marqueeUsbCurr.SetIdle();
            marqueeMainReadingCurr.SetIdle();
            marqueeDrvVanityCurr.SetIdle();
            marqueeDrvReadingCurr.SetIdle();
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
            // Fill 模式下用 FillWeight 控制线束/名称/最总结果等列相对变窄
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
            HomeUiTheme.StyleDataGrid(dgvData);
        }

        private void ApplyResultPanelTheme()
        {
            tableLayoutPanel1.BackColor = HomeUiTheme.AppBg;
            tableLayoutPanel1.Padding = new Padding(6);
            SetDoubleBuffered(panel3);
            SetDoubleBuffered(panel5);
            SetDoubleBuffered(panel4);

            _lblVision1Badge = HomeUiTheme.SetupVisionResultCard(panel3, "视觉检测 ①", label3, piBoxVision1);
            _lblVision2Badge = HomeUiTheme.SetupVisionResultCard(panel5, "视觉检测 ②", label4, piBoxVision2);

            HomeUiTheme.SetupSummaryPanel(
                panel4, labResultStatus,
                label12, radVision1OK, label24, radVision2OK,
                label20, radVanityOK, btnCheck);

            ConfigureStatusLabel(radVanityOK);
            ConfigureStatusLabel(radVision1OK);
            ConfigureStatusLabel(radVision2OK);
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

        /// <summary>MySQL tinyint / 整型读入后可能不是 bool，统一转成 bool 供表格显示 OK/NOK。</summary>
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

        /// <summary>
        /// 9202 收到 JSON action=reset 时复位检测区：总结果为 NC，各状态角标为 NC，电流显示清零，视觉图为占位图。
        /// </summary>
        public void ResetInspectionUiFromTcp()
        {
            if (InvokeRequired)
            {
                if (IsHandleCreated)
                {
                    try { BeginInvoke(new Action(ResetInspectionUiFromTcp)); }
                    catch (ObjectDisposedException) { }
                    catch (InvalidOperationException) { }
                }
                return;
            }

            HomeUiTheme.StyleMainResultLabel(labResultStatus, "NC");
            UpdateStatusLabel(radVanityOK, null);
            UpdateStatusLabel(radVision1OK, null);
            UpdateStatusLabel(radVision2OK, null);
            UpdateVisionBadges(null, null, false, false);

            ApplyVisionImage(piBoxVision1, null, null, false, true);
            ApplyVisionImage(piBoxVision2, null, null, false, true);

            pbPassVanityStatus.ImageLocation = null;
            pbPassReadingStatus.ImageLocation = null;
            pbDrvVanityStatus.ImageLocation = null;
            pbDrvReadingStatus.ImageLocation = null;
            pbMainReadingStatus.ImageLocation = null;
            pbUsbCurrStatus.ImageLocation = null;

            SetAllCurrentStatusLightsIdle();

            txtDrvVanityCurr.Text = "0.00";
            txtDrvReadingCurr.Text = "0.00";
            txtPassVanityCurr.Text = "0.00";
            txtPassReadingCurr.Text = "0.00";
            txtMainReadingCurr.Text = "0.00";
            txtUsbCurr.Text = "0.00";

            btnCheck.Enabled = true;
            btnCheck.Text = "检测结果";
            btnCheck.BackColor = Color.White;
            btnCheck.ForeColor = HomeUiTheme.HeaderBg;
        }

        private void ConfigureStatusLabel(RadioButton rb)
        {
            rb.AutoCheck = false;
            rb.Appearance = Appearance.Button;
            rb.Show();
            HomeUiTheme.StyleStatusBadge(rb, null);
        }

        private void UpdateStatusLabel(RadioButton rb, bool? isSuccess)
        {
            HomeUiTheme.StyleStatusBadge(rb, isSuccess);
        }

        private static string GetSysImagePath(string fileName)
        {
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sysimg", fileName);
            return File.Exists(path) ? path : string.Empty;
        }

        private static void ReleaseVisionImage(PictureBox pictureBox)
        {
            pictureBox.ImageLocation = string.Empty;
            if (pictureBox.Image == null) return;
            var old = pictureBox.Image;
            pictureBox.Image = null;
            old.Dispose();
        }

        private static (Bitmap? Bitmap, bool Loaded) LoadVisionBitmapOffUi(string? plannedPath)
        {
            if (string.IsNullOrWhiteSpace(plannedPath))
                return (null, false);
            if (!ImageFileHelper.WaitUntilReady(plannedPath))
                return (null, false);
            var bitmap = ImageFileHelper.LoadBitmap(plannedPath);
            return bitmap != null ? (bitmap, true) : (null, false);
        }

        private void ApplyVisionImage(PictureBox pictureBox, Bitmap? bitmap, string? plannedPath, bool loaded, bool showPlaceholderOnFail)
        {
            ReleaseVisionImage(pictureBox);
            pictureBox.Tag = plannedPath ?? string.Empty;
            if (loaded && bitmap != null)
            {
                pictureBox.Image = bitmap;
                return;
            }
            bitmap?.Dispose();
            if (showPlaceholderOnFail)
                LoadPlaceholderImage(pictureBox);
        }

        private void UpdateVisionBadges(
            string? plannedVision1Path,
            string? plannedVision2Path,
            bool vision1Loaded,
            bool vision2Loaded,
            bool? vision1Ok = null,
            bool? vision2Ok = null)
        {
            HomeUiTheme.StyleVisionPathBadge(_lblVision1Badge, plannedVision1Path, vision1Loaded, vision1Ok);
            HomeUiTheme.StyleVisionPathBadge(_lblVision2Badge, plannedVision2Path, vision2Loaded, vision2Ok);
        }

        private static void LoadPlaceholderImage(PictureBox pictureBox)
        {
            var noPic = GetSysImagePath("noPicture.png");
            if (string.IsNullOrEmpty(noPic)) return;
            try
            {
                using var fs = new FileStream(noPic, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var img = Image.FromStream(fs);
                pictureBox.Image = new Bitmap(img);
            }
            catch (Exception ex)
            {
                LogHelper.Log($"加载占位图失败：{noPic}，{ex.Message}");
            }
        }

        public async void Testing(CurrentRequestDto currentRequest)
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

            btnCheck.Text = "检测中。";
            btnCheck.BackColor = Color.Yellow;
            btnCheck.Enabled = false;

            HomeUiTheme.StyleMainResultLabel(labResultStatus, "NC");
            UpdateStatusLabel(radVanityOK, null);
            UpdateStatusLabel(radVision1OK, null);
            UpdateStatusLabel(radVision2OK, null);
            UpdateVisionBadges(null, null, false, false);

            var cameraPort01 = int.TryParse(ConfigurationManager.AppSettings["CameraPort01"], out int port01) ? port01 : 8000;
            var cameraPort02 = int.TryParse(ConfigurationManager.AppSettings["CameraPort02"], out int port02) ? port02 : 8001;
            var cameraCode01 = ConfigurationManager.AppSettings["CameraCode01"] ?? "TC01#";
            var cameraCode02 = ConfigurationManager.AppSettings["CameraCode02"] ?? "TC02#";

            var batchId = Utils.GetId();
            try
            {
                if (Program.TcpListener != null)
                    _ = Program.TcpListener.BroadcastMeasurementStatusAsync(
                        MeasurementBroadcastStatus.Measuring, "测量中", batchId);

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

                if (product.CameraStatus)
                {
                    await Task.WhenAll(
                        Task.Run(() =>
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
                        }),
                        Task.Run(() =>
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
                }

                var plannedVision1Path = resuls.FirstOrDefault(f => f.CkResultType == CkResultType.Camera01)?.ImaPath ?? string.Empty;
                var plannedVision2Path = resuls.FirstOrDefault(f => f.CkResultType == CkResultType.Camera02)?.ImaPath ?? string.Empty;
                var vision1Loaded = false;
                var vision2Loaded = false;

                bool? cameral01IsSuccess = null;
                bool? cameral02IsSuccess = null;
                if (product.CameraStatus)
                {
                    cameral01IsSuccess = resuls.FirstOrDefault(f => f.CkResultType == CkResultType.Camera01)?.IsSuccess;
                    cameral02IsSuccess = resuls.FirstOrDefault(f => f.CkResultType == CkResultType.Camera02)?.IsSuccess;
                }

                // 相机结果已出即可更新角标颜色，避免视觉①等图期间与视觉②不一致
                UpdateVisionBadges(plannedVision1Path, plannedVision2Path, false, false, cameral01IsSuccess, cameral02IsSuccess);

                if (product.CameraStatus)
                {
                    var load1Task = Task.Run(() => LoadVisionBitmapOffUi(plannedVision1Path));
                    var load2Task = Task.Run(() => LoadVisionBitmapOffUi(plannedVision2Path));
                    await Task.WhenAll(load1Task, load2Task);

                    var r1 = load1Task.Result;
                    var r2 = load2Task.Result;
                    ApplyVisionImage(piBoxVision1, r1.Bitmap, plannedVision1Path, r1.Loaded, true);
                    ApplyVisionImage(piBoxVision2, r2.Bitmap, plannedVision2Path, r2.Loaded, true);
                    vision1Loaded = r1.Loaded;
                    vision2Loaded = r2.Loaded;
                }
                else
                {
                    ApplyVisionImage(piBoxVision1, null, null, false, true);
                    ApplyVisionImage(piBoxVision2, null, null, false, true);
                    plannedVision1Path = string.Empty;
                    plannedVision2Path = string.Empty;
                }

                UpdateVisionBadges(plannedVision1Path, plannedVision2Path, vision1Loaded, vision2Loaded, cameral01IsSuccess, cameral02IsSuccess);

                //var testLog = $";img1:{resuls.FirstOrDefault(f => f.CkResultType == CkResultType.Camera01)?.ImaPath},ok1:{File.Exists(resuls.FirstOrDefault(f => f.CkResultType == CkResultType.Camera01)?.ImaPath)};";
                //testLog += $"img2:{resuls.FirstOrDefault(f => f.CkResultType == CkResultType.Camera02)?.ImaPath},ok2:{File.Exists(resuls.FirstOrDefault(f => f.CkResultType == CkResultType.Camera02)?.ImaPath)}";

                _ = Task.Run(() =>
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



                UpdateStatusLabel(radVision1OK, cameral01IsSuccess);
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

                SetAllCurrentStatusLightsIdle();

                // Handle Visibility based on Configuration（与参数一致）
                label31.Visible = product.IsPassVanityCurrEnabled;
                flowHostPassVanityCurr.Visible = product.IsPassVanityCurrEnabled;
                pbPassVanityStatus.Visible = product.IsPassVanityCurrEnabled;

                label30.Visible = product.IsPassReadingCurrEnabled;
                flowHostPassReadingCurr.Visible = product.IsPassReadingCurrEnabled;
                pbPassReadingStatus.Visible = product.IsPassReadingCurrEnabled;

                label28.Visible = product.IsDrvVanityCurrEnabled;
                flowHostDrvVanityCurr.Visible = product.IsDrvVanityCurrEnabled;
                pbDrvVanityStatus.Visible = product.IsDrvVanityCurrEnabled;

                label23.Visible = product.IsDrvReadingCurrEnabled;
                flowHostDrvReadingCurr.Visible = product.IsDrvReadingCurrEnabled;
                pbDrvReadingStatus.Visible = product.IsDrvReadingCurrEnabled;

                lblUsbCurr.Visible = product.IsUsbCurrEnabled;
                flowHostUsbCurr.Visible = product.IsUsbCurrEnabled;
                pbUsbCurrStatus.Visible = product.IsUsbCurrEnabled;

                lblMainReadingCurr.Visible = product.IsMainReadingCurrEnabled;
                flowHostMainReadingCurr.Visible = product.IsMainReadingCurrEnabled;
                pbMainReadingStatus.Visible = product.IsMainReadingCurrEnabled;

                var currentFails = new List<string>();
                var isCurrentOK = true;
                if (product.IsDrvVanityCurrEnabled && currentRequest.driver_vanity_light >= 0)
                {
                    bool ok = currentRequest.driver_vanity_light >= product.DrvVanityCurrLow && currentRequest.driver_vanity_light <= product.DrvVanityCurrUp;
                    if (!ok)
                    {
                        isCurrentOK = false;
                        currentFails.Add($"主驾化妆灯{currentRequest.driver_vanity_light}不在{product.DrvVanityCurrLow}-{product.DrvVanityCurrUp}");
                    }
                    pbDrvVanityStatus.ImageLocation = ok ? greenPath : redPath;
                    if (ok) marqueeDrvVanityCurr.SetPass(); else marqueeDrvVanityCurr.SetFail();
                }
                else if (product.IsDrvVanityCurrEnabled)
                    currentFails.Add($"主驾化妆灯未测到({currentRequest.driver_vanity_light})，未参与判定");

                if (product.IsDrvReadingCurrEnabled && currentRequest.driver_reading_light >= 0)
                {
                    bool ok = currentRequest.driver_reading_light >= product.DrvReadingCurrLow && currentRequest.driver_reading_light <= product.DrvReadingCurrUp;
                    if (!ok)
                    {
                        isCurrentOK = false;
                        currentFails.Add($"主驾阅读灯{currentRequest.driver_reading_light}不在{product.DrvReadingCurrLow}-{product.DrvReadingCurrUp}");
                    }
                    pbDrvReadingStatus.ImageLocation = ok ? greenPath : redPath;
                    if (ok) marqueeDrvReadingCurr.SetPass(); else marqueeDrvReadingCurr.SetFail();
                }
                else if (product.IsDrvReadingCurrEnabled)
                    currentFails.Add($"主驾阅读灯未测到({currentRequest.driver_reading_light})，未参与判定");

                if (product.IsPassVanityCurrEnabled && currentRequest.passenger_vanity_light >= 0)
                {
                    bool ok = currentRequest.passenger_vanity_light >= product.PassVanityCurrLow && currentRequest.passenger_vanity_light <= product.PassVanityCurrUp;
                    if (!ok)
                    {
                        isCurrentOK = false;
                        currentFails.Add($"副驾化妆灯{currentRequest.passenger_vanity_light}不在{product.PassVanityCurrLow}-{product.PassVanityCurrUp}");
                    }
                    pbPassVanityStatus.ImageLocation = ok ? greenPath : redPath;
                    if (ok) marqueePassVanityCurr.SetPass(); else marqueePassVanityCurr.SetFail();
                }
                else if (product.IsPassVanityCurrEnabled)
                    currentFails.Add($"副驾化妆灯未测到({currentRequest.passenger_vanity_light})，未参与判定");

                if (product.IsPassReadingCurrEnabled && currentRequest.passenger_reading_light >= 0)
                {
                    bool ok = currentRequest.passenger_reading_light >= product.PassReadingCurrLow && currentRequest.passenger_reading_light <= product.PassReadingCurrUp;
                    if (!ok)
                    {
                        isCurrentOK = false;
                        currentFails.Add($"副驾阅读灯{currentRequest.passenger_reading_light}不在{product.PassReadingCurrLow}-{product.PassReadingCurrUp}");
                    }
                    pbPassReadingStatus.ImageLocation = ok ? greenPath : redPath;
                    if (ok) marqueePassReadingCurr.SetPass(); else marqueePassReadingCurr.SetFail();
                }
                else if (product.IsPassReadingCurrEnabled)
                    currentFails.Add($"副驾阅读灯未测到({currentRequest.passenger_reading_light})，未参与判定");

                if (product.IsMainReadingCurrEnabled && currentRequest.main_read_light >= 0)
                {
                    bool ok = currentRequest.main_read_light >= product.MainReadingCurrLow && currentRequest.main_read_light <= product.MainReadingCurrUp;
                    if (!ok)
                    {
                        isCurrentOK = false;
                        currentFails.Add($"主阅读灯{currentRequest.main_read_light}不在{product.MainReadingCurrLow}-{product.MainReadingCurrUp}");
                    }
                    pbMainReadingStatus.ImageLocation = ok ? greenPath : redPath;
                    if (ok) marqueeMainReadingCurr.SetPass(); else marqueeMainReadingCurr.SetFail();
                    txtMainReadingCurr.Text = currentRequest.main_read_light.ToString("0.00");
                }
                else if (product.IsMainReadingCurrEnabled)
                    currentFails.Add($"主阅读灯未测到({currentRequest.main_read_light})，未参与判定");

                if (product.IsUsbCurrEnabled && currentRequest.msg_payload_USB >= 0)
                {
                    bool ok = currentRequest.msg_payload_USB >= product.UsbCurrLow && currentRequest.msg_payload_USB <= product.UsbCurrUp;
                    if (!ok)
                    {
                        isCurrentOK = false;
                        currentFails.Add($"USB{currentRequest.msg_payload_USB}不在{product.UsbCurrLow}-{product.UsbCurrUp}");
                    }
                    pbUsbCurrStatus.ImageLocation = ok ? greenPath : redPath;
                    if (ok) marqueeUsbCurr.SetPass(); else marqueeUsbCurr.SetFail();
                    txtUsbCurr.Text = currentRequest.msg_payload_USB.ToString("0.00");
                }
                else if (product.IsUsbCurrEnabled)
                    currentFails.Add($"USB未测到({currentRequest.msg_payload_USB})，未参与判定");

                UpdateStatusLabel(radVanityOK, isCurrentOK);

                var isResultOK = isCurrentOK;
                if (product.CameraStatus)
                    isResultOK = isResultOK && resuls.All(f => f != null && f.IsSuccess);

                HomeUiTheme.StyleMainResultLabel(labResultStatus, isResultOK ? "OK" : "NOK");

                string resultCode = "";
                if (isResultOK)
                {
                    var date = DateTime.Now.Date;
                    int dailySerial = _printRecord.Count($" ParameterId={boxCode.ParameterId} and CreateTime>= '{date}' and CreateTime<='{date.AddDays(1)}' ");
                    new PrintService().Print(dailySerial, boxCode, out resultCode, "自动检测");
                }
                else
                {
                    var reason = new List<string>();
                    if (!isCurrentOK)
                        reason.Add(string.Join("；", currentFails.Where(s => !s.Contains("未参与判定"))));
                    else if (currentFails.Count > 0)
                        reason.Add(string.Join("；", currentFails));
                    if (product.CameraStatus && cameral01IsSuccess != true)
                        reason.Add("视觉1未通过");
                    if (product.CameraStatus && cameral02IsSuccess != true)
                        reason.Add("视觉2未通过");
                    if (reason.Count == 0 || reason.All(string.IsNullOrWhiteSpace))
                        reason = new List<string> { "判定未合格，但没有记录到具体超限项" };
                    LogHelper.Log($"自动打印未执行：{string.Join("；", reason.Where(s => !string.IsNullOrWhiteSpace(s)))}。条码名称={boxCode.Name}。手动打印不看检测结果，所以手动仍可能出标。");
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
                    Vision1Path = plannedVision1Path,
                    Vision2Path = plannedVision2Path,
                    IsResultOK = isResultOK,
                    Rule = JsonConvert.SerializeObject(product),
                    CameraProgram = boxCode.CameraProgram,
                    BatchId = batchId,
                    ResultCode = resultCode,
                });
                LoadPageData();

                // 广播不得阻塞打印：TCP 客户端不读导致 Write 阻塞时，不得影响条码与打印
                if (Program.TcpListener != null)
                {
                    if (isResultOK)
                        _ = Program.TcpListener.BroadcastMeasurementStatusAsync(MeasurementBroadcastStatus.Pass, "合格", batchId);
                    else
                        _ = Program.TcpListener.BroadcastMeasurementStatusAsync(MeasurementBroadcastStatus.Fail, "不合格", batchId);
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(ex);
                if (Program.TcpListener != null)
                    _ = Program.TcpListener.BroadcastMeasurementStatusAsync(
                        MeasurementBroadcastStatus.Fail, "不合格", batchId, ex.Message);
                MessageBox.Show($"检测失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCheck.Enabled = true;
                btnCheck.Text = "检测结果";
                btnCheck.BackColor = Color.White;
            }



        }
        /// <summary>
        /// 切换相机工程（后台发指令，仅成功时等待可配置时长）
        /// </summary>
        private async Task ChangeCameraAsync(BarCodeModel boxCode, StringBuilder logSendChangeProjectTcp, int cameraPort)
        {
            if (CurrentProject == boxCode.CameraProgram)
                return;

            var targetProject = boxCode.CameraProgram;
            var pCode = "";
            if (targetProject == "J01有窗")
                pCode = ConfigurationManager.AppSettings["ProjectCode01"];
            if (targetProject == "J01无窗")
                pCode = ConfigurationManager.AppSettings["ProjectCode02"];

            if (string.IsNullOrEmpty(pCode))
                return;

            var delayMs = Utils.ChangeProjectDelayMs;
            btnCheck.BackColor = Color.Yellow;
            btnCheck.Text = $"切换视觉中…(约{delayMs / 1000}秒)";

            var bl = await Task.Run(() => new CameraHelper().SendChangeProjectTcp(logSendChangeProjectTcp, cameraPort, pCode));
            if (bl && delayMs > 0)
                await Task.Delay(delayMs);

            if (bl)
            {
                CurrentProject = targetProject;
                btnCheck.Text = "检测结果";
                btnCheck.BackColor = Color.White;
                btnCheck.ForeColor = HomeUiTheme.HeaderBg;
            }
            else
            {
                btnCheck.Text = "切换视觉失败";
                btnCheck.BackColor = HomeUiTheme.BadgeNg;
                btnCheck.ForeColor = Color.White;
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
                // 未选具体线束时占位项 CameraStatus=false，但表格仍需展示历史里的相机/电流列
                bool maskDgvByProduct = selectedProduct.Id != -1;

                if (dgvData.Columns.Contains("DrvVanityCurr"))
                    dgvData.Columns["DrvVanityCurr"].Visible = !maskDgvByProduct || selectedProduct.IsDrvVanityCurrEnabled;

                if (dgvData.Columns.Contains("DrvReadingCurr"))
                    dgvData.Columns["DrvReadingCurr"].Visible = !maskDgvByProduct || selectedProduct.IsDrvReadingCurrEnabled;

                if (dgvData.Columns.Contains("PassVanityCurr"))
                    dgvData.Columns["PassVanityCurr"].Visible = !maskDgvByProduct || selectedProduct.IsPassVanityCurrEnabled;

                if (dgvData.Columns.Contains("PassReadingCurr"))
                    dgvData.Columns["PassReadingCurr"].Visible = !maskDgvByProduct || selectedProduct.IsPassReadingCurrEnabled;

                if (dgvData.Columns.Contains("MainReadingCurr"))
                    dgvData.Columns["MainReadingCurr"].Visible = !maskDgvByProduct || selectedProduct.IsMainReadingCurrEnabled;

                if (dgvData.Columns.Contains("UsbCurr"))
                    dgvData.Columns["UsbCurr"].Visible = !maskDgvByProduct || selectedProduct.IsUsbCurrEnabled;

                if (dgvData.Columns.Contains("IsVision1OK"))
                    dgvData.Columns["IsVision1OK"].Visible = !maskDgvByProduct || selectedProduct.CameraStatus;

                if (dgvData.Columns.Contains("IsVision2OK"))
                    dgvData.Columns["IsVision2OK"].Visible = !maskDgvByProduct || selectedProduct.CameraStatus;

                // 动态显示/隐藏详细信息控件
                // 副驾驶侧化妆灯
                label31.Visible = selectedProduct.IsPassVanityCurrEnabled;
                flowHostPassVanityCurr.Visible = selectedProduct.IsPassVanityCurrEnabled;
                pbPassVanityStatus.Visible = selectedProduct.IsPassVanityCurrEnabled;

                // 副驾驶侧阅读灯
                label30.Visible = selectedProduct.IsPassReadingCurrEnabled;
                flowHostPassReadingCurr.Visible = selectedProduct.IsPassReadingCurrEnabled;
                pbPassReadingStatus.Visible = selectedProduct.IsPassReadingCurrEnabled;

                // 主驾驶侧化妆灯
                label28.Visible = selectedProduct.IsDrvVanityCurrEnabled;
                flowHostDrvVanityCurr.Visible = selectedProduct.IsDrvVanityCurrEnabled;
                pbDrvVanityStatus.Visible = selectedProduct.IsDrvVanityCurrEnabled;

                // 主驾驶侧阅读灯
                label23.Visible = selectedProduct.IsDrvReadingCurrEnabled;
                flowHostDrvReadingCurr.Visible = selectedProduct.IsDrvReadingCurrEnabled;
                pbDrvReadingStatus.Visible = selectedProduct.IsDrvReadingCurrEnabled;

                // USB模块电流
                lblUsbCurr.Visible = selectedProduct.IsUsbCurrEnabled;
                flowHostUsbCurr.Visible = selectedProduct.IsUsbCurrEnabled;
                pbUsbCurrStatus.Visible = selectedProduct.IsUsbCurrEnabled;

                // 主阅读灯电流
                lblMainReadingCurr.Visible = selectedProduct.IsMainReadingCurrEnabled;
                flowHostMainReadingCurr.Visible = selectedProduct.IsMainReadingCurrEnabled;
                pbMainReadingStatus.Visible = selectedProduct.IsMainReadingCurrEnabled;

                // 视觉检测
                //tlpVision.Visible = selectedProduct.CameraStatus;
            }
            finally
            {
                tlpCenterDetails.ResumeLayout(true);
                panel6.ResumeLayout(true);
                ScheduleCenterAllCurrentRowInners();
            }
        }

        private async void cobBoxCode_SelectedIndexChanged(object sender, EventArgs e)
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

                var cameraPort01 = int.TryParse(ConfigurationManager.AppSettings["CameraPort01"], out int port01) ? port01 : 8000;
                var logSendChangeProjectTcp = new StringBuilder();
                await ChangeCameraAsync(boxCode, logSendChangeProjectTcp, cameraPort01);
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
                CenterCurrRowInner(panelPaginationHost, flowPaginationLeft);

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

        private void tlpContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
