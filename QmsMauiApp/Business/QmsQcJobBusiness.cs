using Newtonsoft.Json;
using QMS.Models;
using QMS.Models.QcModels;
using QmsMauiApp.Models.QmsModels;
using System.Text;

namespace QmsMauiApp.Business
{
    public class QmsQcJobBusiness
    {

        public QmsQcJobBusiness() { }
        public async Task<List<QMS.ViewModels.xPBSOrderManuMainView>> GetStyle(string line)
        {
            try
            {
                HttpClient client = new HttpClient();

                //Get workno
                string apiUrl = Global.ApiUrls.qmsApiUrl + "/qc/buyplan/GetStyleBySewingLine?line=" + line;
                var message = await client.GetAsync(apiUrl);
                if (message.IsSuccessStatusCode)
                {
                    string result = await message.Content.ReadAsStringAsync();
                    List<QMS.ViewModels.xPBSOrderManuMainView> info = new List<QMS.ViewModels.xPBSOrderManuMainView>();
                    info = new List<QMS.ViewModels.xPBSOrderManuMainView>(JsonConvert.DeserializeObject<List<QMS.ViewModels.xPBSOrderManuMainView>>(result));
                    for (int i = 0; i < info.Count; i++)
                    {
                        if (!string.IsNullOrEmpty(info[i].Style))
                        {
                            var temp = info[i].Style;
                            if (info[i].Style.Contains("-"))
                            {
                                temp = info[i].Style.Split(new string[] { "-" }, StringSplitOptions.None)[0];
                            }
                            var sl = temp.Length;
                            if (sl > 8)
                            {
                                temp = temp.Substring(sl - 8, 8);
                            }
                            info[i].Style = temp;
                        }
                    }
                    return info;
                }
                return null;
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
                return null;
            }
        }
        public async Task<List<ButtonColorSize>> GetColor(string planNo)
        {
            try
            {
                HttpClient client = new HttpClient();

                string apiColor = Global.ApiUrls.qmsApiUrl + "/qc/buyplan/GetButtonColor?planno=" + planNo;
                HttpResponseMessage messageColor = await client.GetAsync(apiColor);
                if (messageColor.IsSuccessStatusCode)
                {
                    string resultColor = await messageColor.Content.ReadAsStringAsync();
                    List<ButtonColorSize> list = new List<ButtonColorSize>(JsonConvert.DeserializeObject<List<ButtonColorSize>>(resultColor));
                    return list;
                }
                return null;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                return null;
            }
        }
        public async Task<List<ButtonColorSize>> GetSize(string planNo, string color)
        {
            try
            {
                HttpClient client = new HttpClient();

                string apiColor = Global.ApiUrls.qmsApiUrl + "/qc/buyplan/GetButtonSize?planno=" + planNo + "&color=" + color;
                HttpResponseMessage messageColor = await client.GetAsync(apiColor);
                if (messageColor.IsSuccessStatusCode)
                {
                    string resultColor = await messageColor.Content.ReadAsStringAsync();
                    List<ButtonColorSize> list = new List<ButtonColorSize>(JsonConvert.DeserializeObject<List<ButtonColorSize>>(resultColor));
                    return list;
                }
                return null;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                return null;
            }
        }
        public async Task<string> PassRFT(string line)
        {
            try
            {
                string uid = "";
                HttpClient client = new HttpClient();
                if(Global.ObjClass.userid == null || (Global.ObjClass.userid == "")){
                    uid = Global.ObjClass.LoggedUser.Uid;
                }
                else
                {
                    uid = Global.ObjClass.userid;
                }
                xProductionProcess process = new xProductionProcess()
                {
                    WorkNo = "",
                    OriginalFactory = Global.ObjClass.WorkingSite,
                    OperatorFactory = Global.ObjClass.WorkingSite,
                    Floor = Global.ObjClass.WorkingFactory,
                    Customer = Global.ObjClass.Customer,
                    BuyMonth = Global.ObjClass.BuyMonth,
                    Season = Global.ObjClass.Season,
                    OrderNo = Global.ObjClass.QcOrderNo,
                    SewingLine = line,
                    StyleID = 0,
                    Pass = 1,
                    Style = Global.ObjClass.Style,
                    ColorName = Global.ObjClass.ColorName,
                    SizeName = Global.ObjClass.SizeName,
                    Qrcode = DateTime.Now.ToString("yyMMddHHmmssff").ToString(),
                    CreateUser = uid,
                    BundleUser = uid,
                    FPass = 1,
                    FDefect = 0,
                    ProdType = Global.ObjClass.ProdType
                };
                var json = JsonConvert.SerializeObject(process);
                var apiData = new StringContent(json, Encoding.UTF8, "application/json");
                var newRow = await client.PostAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/InsertxProductionProcess", apiData);


                if (newRow.IsSuccessStatusCode)
                {
                    return "Ok";
                }
                else
                {
                    return "NotFound";
                }
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }
        public async Task<string> PassRFTSemi(string line)
        {
            try
            {
                string uid = "";
                HttpClient client = new HttpClient();
                if (Global.ObjClass.userid == null || (Global.ObjClass.userid == ""))
                {
                    uid = Global.ObjClass.LoggedUser.Uid;
                }
                else
                {
                    uid = Global.ObjClass.userid;
                }
                xProductionProcess process = new xProductionProcess()
                {
                    WorkNo = "",
                    OriginalFactory = Global.ObjClass.WorkingSite,
                    OperatorFactory = Global.ObjClass.WorkingSite,
                    Floor = Global.ObjClass.WorkingFactory,
                    Customer = Global.ObjClass.Customer,
                    BuyMonth = Global.ObjClass.BuyMonth,
                    Season = Global.ObjClass.Season,
                    OrderNo = Global.ObjClass.QcOrderNo,
                    SewingLine = line,
                    StyleID = 0,
                    Pass = 1,
                    Style = Global.ObjClass.Style,
                    ColorName = Global.ObjClass.ColorName,
                    SizeName = Global.ObjClass.SizeName,
                    Qrcode = DateTime.Now.ToString("yyMMddHHmmssff").ToString(),
                    CreateUser = uid,
                    BundleUser = uid,
                    FPass = 1,
                    FDefect = 0,
                    ProdType = Global.ObjClass.ProdType
                };
                var json = JsonConvert.SerializeObject(process);
                var apiData = new StringContent(json, Encoding.UTF8, "application/json");
                var newRow = await client.PostAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/InsertxProductionProcessSemi", apiData);
                   
                if (newRow.IsSuccessStatusCode)
                {
                    return "Ok";
                }
                else
                {
                    return "NotFound";
                }
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }
        public async Task<string> SaveOutsideQty(string line, int sl)
        {
            try
            {
                string uid = "";
                HttpClient client = new HttpClient();
                if (Global.ObjClass.userid == null || (Global.ObjClass.userid == ""))
                {
                    uid = Global.ObjClass.LoggedUser.Uid;
                }
                else
                {
                    uid = Global.ObjClass.userid;
                }
                xProductionProcess process = new xProductionProcess()
                {
                    WorkNo = "",
                    OriginalFactory = Global.ObjClass.WorkingSite,
                    OperatorFactory = "O",
                    Floor = Global.ObjClass.WorkingFactory,
                    Customer = Global.ObjClass.Customer,
                    BuyMonth = Global.ObjClass.BuyMonth,
                    Season = Global.ObjClass.Season,
                    OrderNo = Global.ObjClass.QcOrderNo,
                    SewingLine = line,
                    StyleID = 0,
                    Pass = 1,
                    Style = Global.ObjClass.Style,
                    ColorName = Global.ObjClass.ColorName,
                    SizeName = Global.ObjClass.SizeName,
                    Qrcode = DateTime.Now.ToString("yyMMddHHmmssff").ToString(),
                    CreateUser = uid,
                    BundleUser = uid,
                    FPass = 1,
                    FDefect = 0,
                    ProdType = Global.ObjClass.ProdType
                };
                var json = JsonConvert.SerializeObject(process);
                var apiData = new StringContent(json, Encoding.UTF8, "application/json");
                var newRow = await client.PostAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/InsertxProductionProcessLoop?sluong=" + sl, apiData);
                if (newRow.IsSuccessStatusCode)
                {
                    return "Ok";
                }
                else
                {
                    return "NotFound";
                }
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }
        public async Task<string> ScanDefect(string line, string qrcode,string key)
        {
            try
            {
                HttpClient client = new HttpClient();
                var checkQrcode = await client.GetAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/GetDetailQcQrCode/" + qrcode); // check Qrcode exist in database 
                // if global.objclass.key == "recheck" link to RecheckQms.razor
                if( key == "recheck")
                {
                    if (!checkQrcode.IsSuccessStatusCode)
                    {
                        return "wrongQR";
                    }
                    else
                    {
                        var response = await client.GetAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/GetProductionProcess/" + qrcode); // get info qrcode scanned. defect == 1 qrcode is repairing
                        if (response.IsSuccessStatusCode)
                        {
                            Global.ObjClass.QcQrCode = qrcode;
                            var resultAPI = await response.Content.ReadAsStringAsync();
                            var checkDefectStatus = JsonConvert.DeserializeObject<xProductionProcess>(resultAPI);
                            if (checkDefectStatus.Defect == 1)
                            {
                                return "recheck";
                            }
                            if (checkDefectStatus.Pass == 1)
                            {
                                return "passed";
                            }
                            if (checkDefectStatus.Broken == 1)
                            {
                                return "broken";
                            }
                            
                        }

                        return "recheck";
                    }
                }
                else
                {
                    if (!checkQrcode.IsSuccessStatusCode)
                    {
                        return "wrongQR";
                    }
                    else
                    {
                        var response = await client.GetAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/GetProductionProcess/" + qrcode); // get info qrcode scanned. defect == 1 qrcode is repairing
                        if (response.IsSuccessStatusCode)
                        {
                            Global.ObjClass.QcQrCode = qrcode;
                            var resultAPI = await response.Content.ReadAsStringAsync();
                            var checkDefectStatus = JsonConvert.DeserializeObject<xProductionProcess>(resultAPI);
                            Global.ObjClass.Pcode = checkDefectStatus.Pcode;
                            if (checkDefectStatus.Defect == 1)
                            {
                                Global.ObjClass.errorMes = "Tổ: "
                                    + checkDefectStatus.SewingLine
                                    + " Mã hàng: " + checkDefectStatus.Style
                                    + " Tháng: " + checkDefectStatus.BuyMonth
                                    + " Màu: " + checkDefectStatus.ColorName
                                    + " Size: " + checkDefectStatus.SizeName
                                    + " Người bắt: " + checkDefectStatus.CreateUser;
                                return "repair";
                            }
                            else { return checkDefectStatus.Qrcode; }
                        }
                        else
                        {


                            if (response.ReasonPhrase.Contains("Not Found")) // if qr exist and defect == 0 , Pass = 1 , => add to ProductionProcessQVN
                            {
                                Global.ObjClass.QcQrCode = qrcode;
                                string uid = "";
                                if (Global.ObjClass.userid == null || (Global.ObjClass.userid == ""))
                                {
                                    uid = Global.ObjClass.LoggedUser.Uid;
                                }
                                else
                                {
                                    uid = Global.ObjClass.userid;
                                }
                                xProductionProcess process = new xProductionProcess()
                                {
                                    WorkNo = "",
                                    OriginalFactory = Global.ObjClass.WorkingSite,
                                    OperatorFactory = Global.ObjClass.WorkingSite,
                                    Floor = Global.ObjClass.WorkingFactory,
                                    Customer = Global.ObjClass.Customer,
                                    BuyMonth = Global.ObjClass.BuyMonth,
                                    Season = Global.ObjClass.Season,
                                    OrderNo = Global.ObjClass.QcOrderNo,
                                    SewingLine = line,
                                    StyleID = 1,
                                    Defect = 1,
                                    Style = Global.ObjClass.Style,
                                    ColorName = Global.ObjClass.ColorName,
                                    SizeName = Global.ObjClass.SizeName,
                                    Qrcode = Global.ObjClass.QcQrCode,
                                    CreateUser = uid,
                                    BundleUser = uid,
                                    FPass = 1,
                                    FDefect = 0,
                                    ProdType = Global.ObjClass.ProdType
                                };
                                var json = JsonConvert.SerializeObject(process);
                                var apiData = new StringContent(json, Encoding.UTF8, "application/json");
                                var newRow = await client.PostAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/InsertxProductionProcess", apiData); // insert to ProductionProcessQVN
                                if (newRow.IsSuccessStatusCode)
                                {
                                    var resultNewRow = await newRow.Content.ReadAsStringAsync();
                                    var dataNewRow = JsonConvert.DeserializeObject<DetailQcQrCode>(resultNewRow);
                                    Global.ObjClass.Pcode = int.Parse(dataNewRow.Pcode);
                                    DetailQcQrCode qrCode = new DetailQcQrCode()
                                    {
                                        Pcode = dataNewRow.Pcode,
                                        QrCode = Global.ObjClass.QcQrCode,
                                        UId = uid,
                                        CreateBy = uid,
                                        Status = "Defect"
                                    };
                                    var jsonDetail = JsonConvert.SerializeObject(qrCode);
                                    var apiDetail = new StringContent(jsonDetail, Encoding.UTF8, "application/json");
                                    var newDetail = await client.PostAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/DetailQcQrCode", apiDetail); // insert to DetailQcQrCode
                                    if (newDetail.IsSuccessStatusCode)
                                    {
                                        return "LinkDefect";
                                    }
                                    else
                                    {
                                        return "FailDetail";
                                    }
                                }
                                else
                                {
                                    return "Fail"; // Fail insert to ProductionProcessQVN
                                }
                            }
                            else
                            {
                                return "NotFound";
                            }
                        }
                    }
                } 
            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message.ToString();
                return ex.Message.ToString();
            }
        }
        public async Task<string> ScanDefectSemi(string line, string qrcode, string key)
        {
            try
            {
                HttpClient client = new HttpClient();
                var checkQrcode = await client.GetAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/GetDetailQcQrCode/" + qrcode); // check Qrcode exist in database 
                // if global.objclass.key == "recheck" link to RecheckQms.razor
                if (key == "recheck")
                {
                    if (!checkQrcode.IsSuccessStatusCode)
                    {
                        return "wrongQR";
                    }
                    else
                    {
                        var response = await client.GetAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/GetProductionProcessSemi/" + qrcode); // get info qrcode scanned. defect == 1 qrcode is repairing
                        if (response.IsSuccessStatusCode)
                        {
                            Global.ObjClass.QcQrCode = qrcode;
                            var resultAPI = await response.Content.ReadAsStringAsync();
                            var checkDefectStatus = JsonConvert.DeserializeObject<xProductionProcess>(resultAPI);
                            if (checkDefectStatus.Defect == 1)
                            {
                                return "recheck";
                            }
                            if (checkDefectStatus.Pass == 1)
                            {
                                return "passed";
                            }
                            if (checkDefectStatus.Broken == 1)
                            {
                                return "broken";
                            }

                        }

                        return "recheck";
                    }
                }
                else
                {
                    if (!checkQrcode.IsSuccessStatusCode)
                    {
                        return "wrongQR";
                    }
                    else
                    {
                        var response = await client.GetAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/GetProductionProcessSemi/" + qrcode); // get info qrcode scanned. defect == 1 qrcode is repairing
                        if (response.IsSuccessStatusCode)
                        {
                            Global.ObjClass.QcQrCode = qrcode;
                            var resultAPI = await response.Content.ReadAsStringAsync();
                            var checkDefectStatus = JsonConvert.DeserializeObject<xProductionProcess>(resultAPI);
                            Global.ObjClass.Pcode = checkDefectStatus.Pcode;
                            if (checkDefectStatus.Defect == 1)
                            {
                                Global.ObjClass.errorMes = "Tổ: "
                                    + checkDefectStatus.SewingLine
                                    + " Mã hàng: " + checkDefectStatus.Style
                                    + " Tháng: " + checkDefectStatus.BuyMonth
                                    + " Màu: " + checkDefectStatus.ColorName
                                    + " Size: " + checkDefectStatus.SizeName
                                    + " Người bắt: " + checkDefectStatus.CreateUser;
                                return "repair";
                            }
                            else { return checkDefectStatus.Qrcode; }
                        }
                        else
                        {


                            if (response.ReasonPhrase.Contains("Not Found")) // if qr exist and defect == 0 , Pass = 1 , => add to ProductionProcessQVN
                            {
                                Global.ObjClass.QcQrCode = qrcode;
                                string uid = "";
                                if (Global.ObjClass.userid == null || (Global.ObjClass.userid == ""))
                                {
                                    uid = Global.ObjClass.LoggedUser.Uid;
                                }
                                else
                                {
                                    uid = Global.ObjClass.userid;
                                }
                                xProductionProcess process = new xProductionProcess()
                                {
                                    WorkNo = "",
                                    OriginalFactory = Global.ObjClass.WorkingSite,
                                    OperatorFactory = Global.ObjClass.WorkingSite,
                                    Floor = Global.ObjClass.WorkingFactory,
                                    Customer = Global.ObjClass.Customer,
                                    BuyMonth = Global.ObjClass.BuyMonth,
                                    Season = Global.ObjClass.Season,
                                    OrderNo = Global.ObjClass.QcOrderNo,
                                    SewingLine = line,
                                    StyleID = 1,
                                    Defect = 1,
                                    Style = Global.ObjClass.Style,
                                    ColorName = Global.ObjClass.ColorName,
                                    SizeName = Global.ObjClass.SizeName,
                                    Qrcode = Global.ObjClass.QcQrCode,
                                    CreateUser = uid,
                                    BundleUser = uid,
                                    FPass = 1,
                                    FDefect = 0,
                                    ProdType = Global.ObjClass.ProdType
                                };
                                var json = JsonConvert.SerializeObject(process);
                                var apiData = new StringContent(json, Encoding.UTF8, "application/json");
                                var newRow = await client.PostAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/InsertxProductionProcessSemi", apiData); // insert to ProductionProcessQVNSemi
                                if (newRow.IsSuccessStatusCode)
                                {
                                    var resultNewRow = await newRow.Content.ReadAsStringAsync();
                                    var dataNewRow = JsonConvert.DeserializeObject<DetailQcQrCode>(resultNewRow);
                                    Global.ObjClass.Pcode = int.Parse(dataNewRow.Pcode);
                                    DetailQcQrCode qrCode = new DetailQcQrCode()
                                    {
                                        Pcode = dataNewRow.Pcode,
                                        QrCode = Global.ObjClass.QcQrCode,
                                        UId = uid,
                                        CreateBy = uid,
                                        Status = "Defect"
                                    };
                                    var jsonDetail = JsonConvert.SerializeObject(qrCode);
                                    var apiDetail = new StringContent(jsonDetail, Encoding.UTF8, "application/json");
                                    var newDetail = await client.PostAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/DetailQcQrCode", apiDetail); // insert to DetailQcQrCode
                                    if (newDetail.IsSuccessStatusCode)
                                    {
                                        return "LinkDefect";
                                    }
                                    else
                                    {
                                        return "FailDetail";
                                    }
                                }
                                else
                                {
                                    return "Fail"; // Fail insert to ProductionProcessQVN
                                }
                            }
                            else
                            {
                                return "NotFound";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message.ToString();
                return ex.Message.ToString();
            }
        }
        public async Task<string> ScanReCheck(string line, string qrcode)
        {
            try
            {
                HttpClient client = new HttpClient();
                var checkQrcode = await client.GetAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/GetDetailQcQrCode/" + qrcode); // check Qrcode exist in database 
                string uid = "";
                if (Global.ObjClass.userid == null || (Global.ObjClass.userid == ""))
                {
                    uid = Global.ObjClass.LoggedUser.Uid;
                }
                else
                {
                    uid = Global.ObjClass.userid;
                }

                if (!checkQrcode.IsSuccessStatusCode)
                {
                    return "wrongQR";
                }
                else
                {
                    var response = await client.GetAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/GetProductionProcess/" + qrcode); // get info qrcode scanned. defect == 1 qrcode is repairing
                    if (response.IsSuccessStatusCode)
                    {
                        var resultAPI = await response.Content.ReadAsStringAsync();
                        var checkDefectStatus = JsonConvert.DeserializeObject<xProductionProcess>(resultAPI);
                        if (checkDefectStatus.Defect == 1)
                        {
                            return "repair";
                        }
                        else { return checkDefectStatus.Qrcode; }
                    }
                    else
                    {
                        if (response.ReasonPhrase.Contains("Not Found")) // if qr exist and defect == 0 , Pass = 1 , => add to ProductionProcessQVN
                        {
                            Global.ObjClass.QcQrCode = qrcode;
                            xProductionProcess process = new xProductionProcess()
                            {
                                WorkNo = "",
                                OriginalFactory = Global.ObjClass.WorkingSite,
                                OperatorFactory = Global.ObjClass.WorkingSite,
                                Floor = Global.ObjClass.WorkingFactory,
                                Customer = Global.ObjClass.Customer,
                                BuyMonth = Global.ObjClass.BuyMonth,
                                Season = Global.ObjClass.Season,
                                OrderNo = Global.ObjClass.QcOrderNo,
                                SewingLine = line,
                                StyleID = 1,
                                Defect = 1,
                                Style = Global.ObjClass.Style,
                                ColorName = Global.ObjClass.ColorName,
                                SizeName = Global.ObjClass.SizeName,
                                Qrcode = Global.ObjClass.QcQrCode,
                                CreateUser = uid,
                                BundleUser = uid,
                                FPass = 1,
                                FDefect = 0,
                                ProdType = Global.ObjClass.ProdType
                            };
                            var json = JsonConvert.SerializeObject(process);
                            var apiData = new StringContent(json, Encoding.UTF8, "application/json");
                            var newRow = await client.PostAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/InsertxProductionProcess", apiData); // insert to ProductionProcessQVN
                            if (newRow.IsSuccessStatusCode)
                            {
                                var resultNewRow = await newRow.Content.ReadAsStringAsync();
                                var dataNewRow = JsonConvert.DeserializeObject<DetailQcQrCode>(resultNewRow);
                                Global.ObjClass.Pcode = int.Parse(dataNewRow.Pcode);
                                DetailQcQrCode qrCode = new DetailQcQrCode()
                                {
                                    Pcode = dataNewRow.Pcode,
                                    QrCode = Global.ObjClass.QcQrCode,
                                    UId = uid,
                                    CreateBy = uid,
                                    Status = "Defect"
                                };
                                var jsonDetail = JsonConvert.SerializeObject(qrCode);
                                var apiDetail = new StringContent(jsonDetail, Encoding.UTF8, "application/json");
                                var newDetail = await client.PostAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/DetailQcQrCode", apiDetail); // insert to DetailQcQrCode
                                if (newDetail.IsSuccessStatusCode)
                                {
                                    return "LinkDefect";
                                }
                                else
                                {
                                    return "FailDetail";
                                }
                            }
                            else
                            {
                                return "Fail"; // Fail insert to ProductionProcessQVN
                            }
                        }
                        else
                        {
                            return "NotFound";
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message.ToString();
                return ex.Message.ToString();
            }
        }
        public async Task<List<buyplanimage>> GetBPImage(string style)
        {
            try
            {
                HttpClient client = new HttpClient();
                List<buyplanimage> res = new List<buyplanimage>();
                var api = Global.ApiUrls.qmsApiUrl + "/qc/buyplan/GetBPImage?style=" + style;
                var response = await client.GetAsync(api);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    Global.ObjClass.buyplanimages = JsonConvert.DeserializeObject<List<buyplanimage>>(result);
                    return Global.ObjClass.buyplanimages;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message;
                return null;
            }

        }
        public async Task<List<xDefectCause>> GetParentDefect()
        {
            try
            {
                HttpClient client = new HttpClient();

                string apiColor = Global.ApiUrls.qmsApiUrl + "/qc/defect/GetParentDefect?site=QVN" ;
                HttpResponseMessage messageColor = await client.GetAsync(apiColor);
                if (messageColor.IsSuccessStatusCode)
                {
                    string resultColor = await messageColor.Content.ReadAsStringAsync();
                    List<xDefectCause> list = new List<xDefectCause>(JsonConvert.DeserializeObject<List<xDefectCause>>(resultColor));
                    return list;
                }
                return null;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                return null;
            }
        }
        
        public async Task<string> InsertQcQrCode(string qr)
        {
            try
            {
                HttpClient client = new HttpClient();
                var newRow = await client.GetAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/InsertQcQrCode?qr=" + qr);
                if (newRow.IsSuccessStatusCode)
                {
                    return "Ok";
                }
                else
                {
                    return "NotFound";
                }
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }
        public async Task<List<xProductionProcess>> GetDefectViewsRaw(string? line, string? fd, string? td, string? qr, string? user)
        {
            try
            {
                HttpClient client = new HttpClient();

                string api = Global.ApiUrls.qmsApiUrl + $@"/qc/report/DefectViewsRaw?line={line}&fd={fd}&td={td}&qr={qr}&user={user}";
                HttpResponseMessage messageColor = await client.GetAsync(api);
                if (messageColor.IsSuccessStatusCode)
                {
                    string resultColor = await messageColor.Content.ReadAsStringAsync();
                    List<xProductionProcess> list = new List<xProductionProcess>(JsonConvert.DeserializeObject<List<xProductionProcess>>(resultColor));
                    return list;
                }
                return null;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                return null;
            }
        }
    }
}
