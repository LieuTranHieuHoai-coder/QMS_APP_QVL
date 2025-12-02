using MASMauiApp.Models.QmsModels;
using Newtonsoft.Json;
using QMS.Models;

namespace QmsMauiApp.Business
{
    public class QmsSettingBusiness
    {
        public QmsSettingBusiness() { }
        public async Task<List<xFactory>> GetSites()
        {
            try
            {
                using (var client = new HttpClient { BaseAddress = new Uri(Global.ApiUrls.qmsApiUrl) })
                {
                    var api = "/qc/master/GetSites";
                    var response = await client.GetAsync(api);
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        if (!string.IsNullOrEmpty(content))
                        {
                            return JsonConvert.DeserializeObject<List<xFactory>>(content);
                        }
                    }
                    return null;
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        public async Task<List<xFactory>> GetFactories(string site)
        {
            try
            {
                using (var client = new HttpClient { BaseAddress = new Uri(Global.ApiUrls.qmsApiUrl) })
                {
                    var api = "/qc/master/GetFactories/" + site;
                    var response = await client.GetAsync(api);
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        if (!string.IsNullOrEmpty(content))
                        {
                            return JsonConvert.DeserializeObject<List<xFactory>>(content);
                        }
                    }
                    return null;
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        public async Task<List<xFactory>> GetSewLines(string site, string fact)
        {
            try
            {
                using (var client = new HttpClient { BaseAddress = new Uri(Global.ApiUrls.qmsApiUrl) })
                {
                    var api = $"/qc/master/GetSewLines?site={site}&fty={fact}";
                    var response = await client.GetAsync(api);
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        if (!string.IsNullOrEmpty(content))
                        {
                            return JsonConvert.DeserializeObject<List<xFactory>>(content);
                        }
                    }
                    return null;
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        public async Task<string> SaveWorkPlace(string site, string fac, string line)
        {
            try
            {
                Global.ObjClass.WorkingSite = site;
                Global.ObjClass.WorkingFactory = fac;
                Global.ObjClass.WorkingLine = line;
                var userid = "";
                if (Global.ObjClass.userid == null)
                {
                    userid = Global.ObjClass.LoggedUser.Uid;
                }
                else
                {
                    userid = Global.ObjClass.userid;
                }
                UserWorkPlace userWorkPlace = new UserWorkPlace
                {
                    WorkingSite = site,
                    WorkingFact = fac,
                    WorkingLine = line,
                    Uid = userid
                };
                using (var client = new HttpClient { BaseAddress = new Uri(Global.ApiUrls.qmsApiUrl) })
                {
                    var json = JsonConvert.SerializeObject(userWorkPlace);
                    var data = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                    var response = await client.PostAsync(Global.ApiUrls.qmsApiUrl + "/qc/master/SaveWorkPlace", data);
                    if (!response.IsSuccessStatusCode)
                    {
                        return "NotFound";
                    }
                    return "Ok";
                }
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }
    }
}
