using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ElectricalApp
{
    public partial class BarCode : Form
    {
        /// <summary>
        /// 参数id
        /// </summary>
        public long ParameterId { get; set; }

        public BarCodeModel Data { get; set; }
        // 定义事件，保存成功时触发
        public event Action OnDataBarCodeSaved;

        private readonly BaseRepository<BarCodeModel> _parameter = new BaseRepository<BarCodeModel>();
        public BarCode()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            ParameterId = 0;
            Data = null;
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string cameraProgram = cbbCameraProgram.SelectedItem?.ToString() ?? "";
            long id = 0;
            if (Data == null)
                id = _parameter.Insert(new BarCodeModel
                {
                    ParameterId = ParameterId,
                    Name = txtName.Text,
                    RoofCode = txtRoofCode.Text,
                    FactoryCode = txtFactoryCode.Text,
                    ProductCode = txtProductCode.Text,
                    CertNo = txtCertNo.Text,
                    CameraProgram = cameraProgram,
                });
            else
            {
                Data.Name = txtName.Text;
                Data.RoofCode = txtRoofCode.Text;
                Data.FactoryCode = txtFactoryCode.Text;
                Data.ProductCode = txtProductCode.Text;
                Data.CertNo = txtCertNo.Text;
                Data.CameraProgram = cameraProgram;
                Data.UpdateTime = DateTime.Now;
                id = _parameter.Update(Data) ? Data.Id : 0;
            }
            ;
            MessageBox.Show(id > 0 ? "保存成功!" : "保存失败!");

            if (id > 0) OnDataBarCodeSaved?.Invoke(); // 关键：触发事件通知刷新
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Text = "";
            txtRoofCode.Text = "";
            txtFactoryCode.Text = "";
            txtProductCode.Text = "";
            txtCertNo.Text = "";
        }

        private void BarCode_Load(object sender, EventArgs e)
        {
            txtName.Text = Data?.Name ?? "";
            txtRoofCode.Text = Data?.RoofCode ?? "";
            txtFactoryCode.Text = Data?.FactoryCode ?? "";
            txtProductCode.Text = Data?.ProductCode ?? "";
            txtCertNo.Text = Data?.CertNo ?? "";
        }
    }
}
