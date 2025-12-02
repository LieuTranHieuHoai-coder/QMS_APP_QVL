using Newtonsoft.Json;
using QMS.Models;
using QMS.Models.QcModels;
using QmsMauiApp.Models.QmsModels;
using System.Net;
using System.Text;
using static Android.Gms.Common.Apis.Api;

namespace QmsMauiApp.Business
{
    public class QmsDefectBusiness
    {
        public QmsDefectBusiness() { }
        public async Task<List<ReturnBtn>> GetListDefect() // button defect
        {
            try
            {
                ReturnBtn res = new ReturnBtn();
                List<ReturnBtn> list = new List<ReturnBtn>();
                string apiUrl = "http://qvnqms.qve.com.vn/savedatabase.php";
                CookieContainer cookies = new CookieContainer();
                cookies.Add(new Uri("http://qvnqms.qve.com.vn"), new Cookie("SITE", "QVN"));
                cookies.Add(new Uri("http://qvnqms.qve.com.vn"), new Cookie("LANGUAGE", "vn"));

                HttpClientHandler handler = new HttpClientHandler();
                handler.CookieContainer = cookies;

                HttpClient client = new HttpClient(handler);

                FormUrlEncodedContent form = new FormUrlEncodedContent(new[] {
                new KeyValuePair<string,string>("func","SelectQCMaintainPart"),
            });
                HttpResponseMessage message = await client.PostAsync(apiUrl, form);

                if (message.IsSuccessStatusCode)
                {
                    var result = message.Content.ReadAsStringAsync();
                    string splitResult = result.Result.ToString();
                    string[] arrBtn = splitResult.Split('"', '\n', '[', ']', '{', '}', ':');
                    for (int i = 10; i < arrBtn.Length; i = i + 20)
                    {
                        if (!arrBtn[i].Equals(""))
                        {
                            res.DefectBtn = arrBtn[i];
                            //res.Color = arrBtn[i + 5];
                            res.xID = arrBtn[i + 10];
                            //string str = System.Text.Encoding.Unicode.GetString(array);
                            list.Add(new ReturnBtn()
                            {
                                DefectBtn = System.Uri.UnescapeDataString(System.Text.RegularExpressions.Regex.Unescape(res.DefectBtn)),
                                xID = res.xID
                            });
                        }
                    }
                    return list;
                }
                Global.ObjClass.errorMes = "List Defect Empty";
                return null;
            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message.ToString();
                return null;
            }
            
        }
        public async Task<List<xDefectCause>> GetDefectCode(int id) // get defect code 101, 102, 103 ....
        {
            try
            {
                HttpClient client = new HttpClient();

                //Get workno
                string apiUrl = Global.ApiUrls.qmsApiUrl + "/qc/defect/GetParentDefect?site=" + Global.ObjClass.WorkingSite;
                HttpResponseMessage message = await client.GetAsync(apiUrl);

                if (message.IsSuccessStatusCode)
                {
                    string result = await message.Content.ReadAsStringAsync();
                    var list = JsonConvert.DeserializeObject<List<xDefectCause>>(result);
                    var res = list.Where(x => x.ParentID == id).ToList();
                    return res;
                }
                else
                {
                    Global.ObjClass.errorMes = "List Defect Code Empty";
                    return null;
                }
            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message;
                return null;
            }
        }
        public async Task<List<DirectionDefect>> GetDirectDefect()
        {
            try
            {
                HttpClient client = new HttpClient();

                //Get workno
                string apiUrl = Global.ApiUrls.qmsApiUrl + "/qc/defect/GetDirectDefect";
                HttpResponseMessage message = await client.GetAsync(apiUrl);

                if (message.IsSuccessStatusCode)
                {
                    string result = await message.Content.ReadAsStringAsync();
                    var list = JsonConvert.DeserializeObject<List<DirectionDefect>>(result);
                    return list;
                }
                else
                {
                    Global.ObjClass.errorMes = "List Defect Direction Empty";
                    return null;
                }
            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message;
                return null;
            }
        }
        public async Task<List<ReturnBtn>> GetReturnBtns()
        {
            try
            {
                HttpClient client = new HttpClient();

                //Get workno
                string apiUrl = Global.ApiUrls.qmsApiUrl + "/qc/defect/GetReturnBtns?site=" + Global.ObjClass.WorkingSite;
                HttpResponseMessage message = await client.GetAsync(apiUrl);

                if (message.IsSuccessStatusCode)
                {
                    string result = await message.Content.ReadAsStringAsync();
                    var list = JsonConvert.DeserializeObject<List<ReturnBtn>>(result);
                    return list;
                }
                else
                {
                    Global.ObjClass.errorMes = "List Defect ReturnBtn Empty";
                    return null;
                }
            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message;
                return null;
            }
        }
        public async Task<List<DirectionDefect>> GetDirectionDefectBySite(string site)
        {
            try
            {
                HttpClient client = new HttpClient();

                //Get workno
                string apiUrl = Global.ApiUrls.qmsApiUrl + "/qc/defect/GetDirectDefectBySite?site=" + site;
                HttpResponseMessage message = await client.GetAsync(apiUrl);

                if (message.IsSuccessStatusCode)
                {
                    string result = await message.Content.ReadAsStringAsync();
                    var list = JsonConvert.DeserializeObject<List<DirectionDefect>>(result);
                    return list;
                }
                else
                {
                    Global.ObjClass.errorMes = "List Defect Direction Empty";
                    return null;
                }
            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message;
                return null;
            }
        }
        public async Task<List<DefectPositionView>> ShowDefectList(string qr)
        {
            try
            {
                HttpClient client = new HttpClient();
                List<DefectPositionView> defectPositionViews = new List<DefectPositionView>();
                var response = await client.GetAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/GetDefectPositions/" + qr);

                
                if (response.ReasonPhrase.Contains("Not Found"))
                {
                    Global.ObjClass.errorMes = "List Defect Empty";
                    return null;
                }
                else
                {
                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadAsStringAsync();
                        var message = JsonConvert.DeserializeObject<List<DefectPositionView>>(result);
                        if (message == null)
                        {
                            Global.ObjClass.errorMes = "Áo chưa bắt lỗi";
                            return null;
                        }
                        else
                        {
                            defectPositionViews = JsonConvert.DeserializeObject<List<DefectPositionView>>(result);

                            for (int i = 0; i < defectPositionViews.Count; i++)
                            {
                                string separator = (defectPositionViews[i].ReasonVN.Length > 15) ? "\n " : " ";

                                if (defectPositionViews[i].ImageID == "Front")
                                {
                                    defectPositionViews[i].ImageID = "- " + defectPositionViews[i].DefineCode + " - " +
                                                                      "Áo chính" + " - " +
                                                                      defectPositionViews[i].PartNameVN + " - " +
                                                                      "\n"+
                                                                      defectPositionViews[i].viVN + " - " +
                                                                      separator +
                                                                      defectPositionViews[i].ReasonVN;
                                }
                                else
                                {
                                    defectPositionViews[i].ImageID = "- " + defectPositionViews[i].DefineCode + " - " +
                                                                      "Áo lót" + " - " +
                                                                      defectPositionViews[i].PartNameVN + " - " +
                                                                      "\n" +
                                                                      defectPositionViews[i].viVN + " - " +
                                                                      separator + 
                                                                      defectPositionViews[i].ReasonVN;
                                }

                            }

                        }

                        return defectPositionViews.Where(x => x.Status.Equals("A")).ToList();
                    }
                    else
                    {
                        Global.ObjClass.errorMes = "Áo chưa bắt lỗi";
                        return null;
                    }
                }

            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message; ;
                return null;
            }
        }

        public async Task<List<DefectPositionView>> ShowDefectListSemi(string qr)
        {
            try
            {
                HttpClient client = new HttpClient();
                List<DefectPositionView> defectPositionViews = new List<DefectPositionView>();
                var response = await client.GetAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/GetDefectPositions/" + qr);


                if (response.ReasonPhrase.Contains("Not Found"))
                {
                    Global.ObjClass.errorMes = "List Defect Empty";
                    return null;
                }
                else
                {
                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadAsStringAsync();
                        var message = JsonConvert.DeserializeObject<List<DefectPositionView>>(result);
                        if (message == null)
                        {
                            Global.ObjClass.errorMes = "Áo chưa bắt lỗi";
                            return null;
                        }
                        else
                        {
                            defectPositionViews = JsonConvert.DeserializeObject<List<DefectPositionView>>(result);

                            for (int i = 0; i < defectPositionViews.Count; i++)
                            {
                                string separator = (defectPositionViews[i].ReasonVN.Length > 15) ? "\n " : " ";

                                if (defectPositionViews[i].ImageID == "Front")
                                {
                                    defectPositionViews[i].ImageID = "- " + defectPositionViews[i].DefineCode + " - " +
                                                                      "Áo chính" + " - " +
                                                                      defectPositionViews[i].PartNameVN + " - " +
                                                                      "\n" +
                                                                      defectPositionViews[i].viVN + " - " +
                                                                      separator +
                                                                      defectPositionViews[i].ReasonVN;
                                }
                                else
                                {
                                    defectPositionViews[i].ImageID = "- " + defectPositionViews[i].DefineCode + " - " +
                                                                      "Áo lót" + " - " +
                                                                      defectPositionViews[i].PartNameVN + " - " +
                                                                      "\n" +
                                                                      defectPositionViews[i].viVN + " - " +
                                                                      separator +
                                                                      defectPositionViews[i].ReasonVN;
                                }

                            }

                        }

                        return defectPositionViews.Where(x => x.Status.Equals("A")).ToList();
                    }
                    else
                    {
                        Global.ObjClass.errorMes = "Áo chưa bắt lỗi";
                        return null;
                    }
                }

            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message; ;
                return null;
            }
        }

        public async Task<int> DeleteDefect(DefectPositionView item)
        {
            try
            {
                HttpClient client = new HttpClient();
                var api = Global.ApiUrls.qmsApiUrl + "/qc/defect/DeleteDefectPosition/" + item.xID;
                
                var result = await client.GetAsync(api);
                if (result.IsSuccessStatusCode)
                {
                    var delImg = await client.GetAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/DeleteImage?xID=" + item.xIDImg);
                    return 1;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message;
                return -1;
            }
        }
        public async Task<xDefectImage> GetImage (string dpid)
        {
            try
            {
                HttpClient client = new HttpClient();
                xDefectImage res = new xDefectImage();
                var api = Global.ApiUrls.qmsApiUrl + "/qc/defect/GetDefectImage/" + dpid;
                var response = await client.GetAsync(api);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    Global.ObjClass.xDefectImage = JsonConvert.DeserializeObject<xDefectImage>(result);
                    return Global.ObjClass.xDefectImage;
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
        public async Task<string> PassDefect(List<DefectPositionView> defectPositionViews)
        {
            try
            {
                HttpClient client = new HttpClient();
                string uid = "";

                if (Global.ObjClass.userid == null || (Global.ObjClass.userid == ""))
                {
                    uid = Global.ObjClass.LoggedUser.Uid;
                }
                else
                {
                    uid = Global.ObjClass.userid;
                }
                for (int i = 0; i < defectPositionViews.Count; i++)
                {
                    if (defectPositionViews[i].Status == "A" && defectPositionViews[i].ProcStatus == "D")
                    {
                        HttpResponseMessage message = await client.GetAsync(Global.ApiUrls.qmsApiUrl 
                            + "/qc/defect/SetDefectPointF?xID=" + defectPositionViews[i].xID 
                            + "&user=" + uid + "&xIDImg=" + defectPositionViews[i].xIDImg);
                        //var setDoneProc = client.GetAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/SetDefectProcessStatusIsDone/" + defectPositionViews[i].Id);

                        var newRow = await client.GetAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/GetPcode/" + Global.ObjClass.QcQrCode);
                        if (newRow.IsSuccessStatusCode)
                        {
                            var resultNewRow = await newRow.Content.ReadAsStringAsync();
                            var dataNewRow = JsonConvert.DeserializeObject<List<xProductionProcess>>(resultNewRow);

                            DetailQcQrCode qrCode = new DetailQcQrCode()
                            {
                                Pcode = dataNewRow[0].Pcode.ToString(),
                                QrCode = Global.ObjClass.QcQrCode,
                                UId = uid,
                                CreateBy = uid,
                                Status = "Pass"
                            };
                            var jsonDetail = JsonConvert.SerializeObject(qrCode);
                            var apiDetail = new StringContent(jsonDetail, Encoding.UTF8, "application/json");
                            var newDetail = await client.PostAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/DetailQcQrCode", apiDetail);
                            var delImg = await client.GetAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/DeleteImage?xID=" + defectPositionViews[i].xIDImg);
                        }
                        
                    }
                }

                var responseAgain = await client.GetAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/GetDefectPositions/" + Global.ObjClass.QcQrCode);
                
                if (responseAgain.ReasonPhrase.Contains("Not Found"))
                {
                    var api = Global.ApiUrls.qmsApiUrl + "/qc/defect/SetPassStatus?qr=" + Global.ObjClass.QcQrCode + "&user=" + uid;
                    var response = await client.GetAsync(api);

                    if (response.IsSuccessStatusCode)
                    {
                        return "linkscan";
                    }
                }
                return "passdefect";
            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message;
                return ex.Message;
            }
        }
        public async Task<string> PassDefectSemi(List<DefectPositionView> defectPositionViews)
        {
            try
            {
                HttpClient client = new HttpClient();
                string uid = "";

                if (Global.ObjClass.userid == null || (Global.ObjClass.userid == ""))
                {
                    uid = Global.ObjClass.LoggedUser.Uid;
                }
                else
                {
                    uid = Global.ObjClass.userid;
                }
                for (int i = 0; i < defectPositionViews.Count; i++)
                {
                    if (defectPositionViews[i].Status == "A" && defectPositionViews[i].ProcStatus == "D")
                    {
                        HttpResponseMessage message = await client.GetAsync(Global.ApiUrls.qmsApiUrl
                            + "/qc/defect/SetDefectPointF?xID=" + defectPositionViews[i].xID
                            + "&user=" + uid + "&xIDImg=" + defectPositionViews[i].xIDImg);
                        //var setDoneProc = client.GetAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/SetDefectProcessStatusIsDone/" + defectPositionViews[i].Id);

                        var newRow = await client.GetAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/GetPcode/" + Global.ObjClass.QcQrCode);
                        if (newRow.IsSuccessStatusCode)
                        {
                            var resultNewRow = await newRow.Content.ReadAsStringAsync();
                            var dataNewRow = JsonConvert.DeserializeObject<List<xProductionProcess>>(resultNewRow);

                            DetailQcQrCode qrCode = new DetailQcQrCode()
                            {
                                Pcode = dataNewRow[0].Pcode.ToString(),
                                QrCode = Global.ObjClass.QcQrCode,
                                UId = uid,
                                CreateBy = uid,
                                Status = "Pass"
                            };
                            var jsonDetail = JsonConvert.SerializeObject(qrCode);
                            var apiDetail = new StringContent(jsonDetail, Encoding.UTF8, "application/json");
                            var newDetail = await client.PostAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/DetailQcQrCode", apiDetail);
                            var delImg = await client.GetAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/DeleteImage?xID=" + defectPositionViews[i].xIDImg);
                        }

                    }
                }

                var responseAgain = await client.GetAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/GetDefectPositions/" + Global.ObjClass.QcQrCode);

                if (responseAgain.ReasonPhrase.Contains("Not Found"))
                {
                    var api = Global.ApiUrls.qmsApiUrl + "/qc/defect/SetPassStatusSemi?qr=" + Global.ObjClass.QcQrCode + "&user=" + uid;
                    var response = await client.GetAsync(api);

                    if (response.IsSuccessStatusCode)
                    {
                        return "linkscan";
                    }
                }
                return "passdefect";
            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message;
                return ex.Message;
            }
        }
        public async Task<string> PassC()
        {
            try
            {
                string uid = "";

                if (Global.ObjClass.userid == null || (Global.ObjClass.userid == ""))
                {
                    uid = Global.ObjClass.LoggedUser.Uid;
                }
                else
                {
                    uid = Global.ObjClass.userid;
                }
                HttpClient client = new HttpClient();
                var api = Global.ApiUrls.qmsApiUrl + "/qc/defect/SetBrokenStatus?qr=" + Global.ObjClass.QcQrCode + "&user=" + uid;
                var response = await client.GetAsync(api);
                if (response.IsSuccessStatusCode)
                {
                    return "PassC";
                }
                return "PassFail";
            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message;
                return ex.Message;
            }
        }
        public async Task<string> ReturnDefect(DefectPositionView refresh)
        {
            try
            {
                string uid = "";

                if (Global.ObjClass.userid == null || (Global.ObjClass.userid == ""))
                {
                    uid = Global.ObjClass.LoggedUser.Uid;
                }
                else
                {
                    uid = Global.ObjClass.userid;
                }
                //var param = (DefectPositionView)button.CommandParameter;
                var dataBtn = refresh.ProcStatus;
                DefectProcessStatus defect = new DefectProcessStatus();
                defect.ProcessPerson = uid;
                defect.LastProcessPerson = uid;
                defect.Id = refresh.Id;
                defect.DefectId = refresh.xID;
                #region old code 
                //if (dataBtn == null || dataBtn == "")
                //{
                //    return "NoWorkersToFix";
                //}
                //else
                //{
                //    if (dataBtn == "P")
                //    {
                //        return "Fixing";
                //    }
                //    else
                //    {
                //        var json = JsonConvert.SerializeObject(defect);
                //        var data = new StringContent(json, Encoding.UTF8, "application/json");
                //        HttpClient client = new HttpClient();
                //        var response = await client.PostAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/SaveDefectProcess", data);
                //        if (response.IsSuccessStatusCode)
                //        {
                //            var pcode = await GetPcode(Global.ObjClass.QcQrCode);
                //            _ = await CountRework(pcode);
                //            return "Ok";
                //        }
                //        else
                //        {
                //            return "Fail";
                //        }
                //    }

                //}
                #endregion
                var json = JsonConvert.SerializeObject(defect);
                var data = new StringContent(json, Encoding.UTF8, "application/json");
                HttpClient client = new HttpClient();
                var response = await client.PostAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/SaveDefectProcess", data);
                if (response.IsSuccessStatusCode)
                {
                    var pcode = await GetPcode(Global.ObjClass.QcQrCode);
                    _ = await CountRework(pcode);
                    return "Ok";
                }
                else
                {
                    return "Fail";
                }

            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.ToString();
                return ex.Message;
            }
        }
        public async Task<string> GetPcode(string qrcode)
        {
            try
            {
                HttpClient client = new HttpClient();
                var api = Global.ApiUrls.qmsApiUrl + "/qc/defect/GetPcode/" + qrcode;
                var response = await client.GetAsync(api);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    var process = JsonConvert.DeserializeObject<List<xProductionProcess>>(result);
                    return process[0].Pcode.ToString();
                }
                else
                {
                    return null;
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        public async Task<int> UpdateRePrint(string id)
        {
            try
            {
                HttpClient client = new HttpClient();

                string api = Global.ApiUrls.qmsApiUrl + "/qc/defect/UpdateRePrint/" + id;
                HttpResponseMessage message = await client.GetAsync(api);
                if (message.IsSuccessStatusCode)
                {
                    return 200;
                }
                return 404;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                return 404;
            }
        }
        public async Task<List<xProductionProcess>> GetPcodeByQr(string qrcode)
        {
            try
            {
                HttpClient client = new HttpClient();
                var api = Global.ApiUrls.qmsApiUrl + "/qc/defect/GetPcode/" + qrcode;
                var response = await client.GetAsync(api);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    var process = JsonConvert.DeserializeObject<List<xProductionProcess>>(result);
                    return process;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        public async Task<int> UpdatePcode(string pcode, string qr)
        {
            try
            {
                HttpClient client = new HttpClient();

                string api = Global.ApiUrls.qmsApiUrl + "/qc/defect/UpdatePcode?pcode=" + pcode + "&qr=" + qr;
                HttpResponseMessage message = await client.GetAsync(api);
                if (message.IsSuccessStatusCode)
                {
                    return 200;
                }
                return 404;
            }
            catch (Exception ex)
            {
                string mess = ex.Message;
                return 404;
            }
        }
        public async Task<int> CountRework(string pcode)
        {
            try
            {
                HttpClient client = new HttpClient();
                var api = $"{Global.ApiUrls.qmsApiUrl}/qc/defect/CountRework/{pcode}";

                // Create an empty request body
                var response = await client.GetAsync(api);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    var process = JsonConvert.DeserializeObject<xProductionProcess>(result);

                    return process?.Rework ?? 0;  // Ensure null safety
                }
                else
                {
                    return -1;  // API request failed
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return -1; // Return -1 on failure
            }
        }
        public async Task<xProductionProcess> GetProductionProcess(string qrcode)
        {
            try
            {
                HttpClient client = new HttpClient();
                var api = Global.ApiUrls.qmsApiUrl + "/qc/defect/GetProductionProcess/" + qrcode;
                var response = await client.GetAsync(api);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    var process = JsonConvert.DeserializeObject<xProductionProcess>(result);
                    return process;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
    
}
