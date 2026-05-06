using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ElectricalApp
{
    public enum CkResultType
    {
        /// <summary>
        /// 相机1
        /// </summary>
        Camera01 = 1,
        /// <summary>
        /// 相机2
        /// </summary>
        Camera02 = 2,
        /// <summary>
        /// 电流1
        /// </summary>
        Current10 = 10,
        /// <summary>
        /// 电流2
        /// </summary>
        Current12 = 12,
    }

    public class CheckService
    {
        private static string CurrentProject = "";

        private readonly BaseRepository<BusinessLogModel> _businessLog = new BaseRepository<BusinessLogModel>();
        private readonly BaseRepository<ParameterModel> _parameter = new BaseRepository<ParameterModel>();
        private readonly BaseRepository<BarCodeModel> _barCode = new BaseRepository<BarCodeModel>();
        private readonly BaseRepository<TestRecordModel> _testRecord = new BaseRepository<TestRecordModel>();
        public void Check()
        {
            var cameraPort01 = int.TryParse(ConfigurationManager.AppSettings["CameraPort01"], out int port01) ? port01 : 8000;
            var cameraPort02 = int.TryParse(ConfigurationManager.AppSettings["CameraPort02"], out int port02) ? port02 : 8001;
            var cameraCode01 = ConfigurationManager.AppSettings["CameraCode01"] ?? "TC01#";
            var cameraCode02 = ConfigurationManager.AppSettings["CameraCode02"] ?? "TC02#";
            /*
            var batchId = Utils.GetId();
            try
            {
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
                        StringBuilder log = new StringBuilder();
                        new CameraHelper().SendChangeProjectTcp(log, cameraPort01, pCode);
                    }
                }

                var resuls = new List<CkResultDto>();

                var taskList = new List<Task>();
                taskList.Add(Task.Factory.StartNew(() =>
                {
                    StringBuilder log = new StringBuilder();
                    var imgPath = new CameraHelper().SendCaptureCommandViaTcp(log, cameraPort01, cameraCode01);
                    resuls.Add(new CkResultDto
                    {
                        CkResultType = CkResultType.Camera01,
                        ImaPath = imgPath,
                        Log = log.ToString(),
                        IsSuccess = !string.IsNullOrEmpty(imgPath)
                    });
                }));

                taskList.Add(Task.Factory.StartNew(() =>
                {
                    StringBuilder log = new StringBuilder();
                    var imgPath = new CameraHelper().SendCaptureCommandViaTcp(log, cameraPort02, cameraCode02);
                    resuls.Add(new CkResultDto
                    {
                        CkResultType = CkResultType.Camera02,
                        ImaPath = imgPath,
                        Log = log.ToString(),
                        IsSuccess = !string.IsNullOrEmpty(imgPath)
                    });
                }));

                Task.WaitAll(taskList.ToArray());

                var logs = resuls.Select(f => f.Log).ToList();
                _businessLog.Insert(new BusinessLogModel
                {
                    Id = Utils.GetId(),
                    BusinessId = batchId,
                    Log = string.Join(";", logs),
                    CreateTime = DateTime.Now
                });

                piBoxVision1.ImageLocation = resuls.FirstOrDefault(f => f.CkResultType == CkResultType.Camera01)?.ImaPath;
                piBoxVision2.ImageLocation = resuls.FirstOrDefault(f => f.CkResultType == CkResultType.Camera02)?.ImaPath;


                var cameral01IsSuccess = resuls.FirstOrDefault(f => f.CkResultType == CkResultType.Camera01)?.IsSuccess;
                if (cameral01IsSuccess.HasValue && cameral01IsSuccess.Value)
                    radVision1OK.Show();
                else
                    radVision1Fail.Show();


                var cameral02IsSuccess = resuls.FirstOrDefault(f => f.CkResultType == CkResultType.Camera02)?.IsSuccess;
                if (cameral02IsSuccess.HasValue && cameral02IsSuccess.Value)
                    radVision2OK.Show();
                else
                    radVision2Fail.Show();

                var isResultOK = true;
                var product = (cbBoxProduct.SelectedItem as ParameterModel) ?? new ParameterModel();
                if (product.CameraStatus)
                    isResultOK = resuls.Exists(f => f.IsSuccess == false);
                labResultStatus.Text = isResultOK ? "NOK" : "OK";

                var barCode = (cobBoxCode.SelectedItem as BarCodeModel) ?? new BarCodeModel();
                _testRecord.Insert(new TestRecordModel
                {
                    HarnessName = product.HarnessName,
                    ParameterId = product.Id,
                    BarCodeId = barCode.Id,
                    BarCodeName = barCode.Name,

                    IsVision1OK = (cameral01IsSuccess.HasValue && cameral01IsSuccess.Value),
                    IsVision2OK = (cameral02IsSuccess.HasValue && cameral02IsSuccess.Value),
                    Vision1Path = piBoxVision1.ImageLocation,
                    Vision2Path = piBoxVision2.ImageLocation,
                    IsResultOK = isResultOK,
                    Rule = JsonConvert.SerializeObject(product),
                    CameraProgram = boxCode.CameraProgram,
                    BatchId = batchId,
                });
                LoadPageData();
            }
            catch (Exception ex)
            {
                LogHelper.Log(ex);
            }
            finally
            {
                btnCheck.Enabled = true;
                btnCheck.Text = "等待检测";
            }
            */
        }
    }
}
