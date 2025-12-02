using MASMauiApp.Models.QmsModels;
using Newtonsoft.Json;
using QMS.Models.PermitModels;
using QmsMauiApp.Models.QmsModels;
using System.Security.Cryptography;

namespace QmsMauiApp.Business
{
    public class QmsLoginBusiness
    {
        public QmsLoginBusiness()
        {

        }
        public async Task<int> GetPermision(int id)
        {
            try
            {
                using (var client = new HttpClient { BaseAddress = new Uri(Global.ApiUrls.qmsApiUrl) })
                {
                    var api = $"/getperm/{id}";
                    var response = await client.GetAsync(api);
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        if (!string.IsNullOrEmpty(content))
                        {
                            var perms = JsonConvert.DeserializeObject<List<AdminGroupPerm>>(content);
                            Global.ObjClass.Permisions = perms;

                            return 1;
                        }
                        return 1;
                    }
                    else { return 0; }
                }
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                return -1;
            }
        }
        public async Task<int> SetWorkPlace(string uid)
        {
            try
            {
                using (var client = new HttpClient { BaseAddress = new Uri(Global.ApiUrls.qmsApiUrl) })
                {
                    var api = "/qc/master/GetUserWorkPlace/" + uid;
                    var response = await client.GetAsync(api);
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        if (!string.IsNullOrEmpty(content))
                        {
                            var place = JsonConvert.DeserializeObject<UserWorkPlace>(content);
                            if (place != null)
                            {
                                Global.ObjClass.WorkingFactory = place.WorkingFact;
                                Global.ObjClass.WorkingSite = place.WorkingSite;
                                Global.ObjClass.WorkingLine = place.WorkingLine;
                            }
                        }
                        return 1;
                    }
                    else
                    {
                        return 0;
                    }
                }
            }
            catch (Exception ex)
            {
               string msg = ex.Message;
               return -1;
            }
        }
        
        public async Task<Models.QmsModels.Version> CheckVersion()
        {
            try
            {
                using (var client = new HttpClient() { BaseAddress = new Uri(Global.ApiUrls.qmsApiUrl)})
                {
                    var api = $"/CheckVersion";
                    var response = await client.GetAsync(api);
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        var version = JsonConvert.DeserializeObject<Models.QmsModels.Version>(content);
                        return version;
                    }
                    return null;
                }
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                return null;
            }
        }

        #region Login
        public async Task<string> Login(string authorCode, string uid = null, string pw = null)
        {
            try
            {
                using var client = new HttpClient { BaseAddress = new Uri(Global.ApiUrls.qmsApiUrl) };

                // Try login with authorCode first
                var user = await TryLoginWithAuthorCode(client, authorCode);
                if (user != null)
                {
                    return await ProcessSuccessfulLogin(client, user);
                }

                // If uid and pw are provided, try local login
                if (!string.IsNullOrEmpty(uid) && !string.IsNullOrEmpty(pw))
                {
                    var localUser = await TryLocalLogin(client, uid, pw);
                    if (localUser != null)
                    {
                        return await ProcessSuccessfulLogin(client, localUser);
                    }
                }

                // Fallback to login by code
                var codeUser = await TryLoginByCode(client, authorCode);
                if (codeUser != null)
                {
                    return await ProcessSuccessfulLogin(client, codeUser);
                }

                return "Not Found";
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Network error during login: {ex.Message}");
                return $"Network error: {ex.Message}";
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"JSON deserialization error: {ex.Message}");
                return $"Data error: {ex.Message}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error during login: {ex.Message}");
                return $"Unexpected error: {ex.Message}";
            }
        }

        private async Task<xUser> TryLoginWithAuthorCode(HttpClient client, string authorCode)
        {
            var api = $"/login/{authorCode}";
            var response = await client.GetAsync(api);

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Author code login failed with status: {response.StatusCode}");
                return null;
            }

            var content = await response.Content.ReadAsStringAsync();
            return string.IsNullOrEmpty(content)
                ? null
                : JsonConvert.DeserializeObject<xUser>(content);
        }

        private async Task<Employee> TryLocalLogin(HttpClient client, string uid, string pw)
        {
            // Try apiLocal first
            var employee = await TryApiWithFallback<Employee>(client, $"/login/LoginByHash?uid={uid}&pw={pw}");

            if (employee == null)
            {
                Console.WriteLine($"Local login failed on both servers");
            }

            return employee;
        }

        private async Task<Employee> TryLoginByCode(HttpClient client, string authorCode)
        {
            // Try apiLocal first, fallback to apiLocalLA
            var employee = await TryApiWithFallback<Employee>(client, $"/login/loginbycode?code={authorCode}");

            if (employee == null)
            {
                Console.WriteLine($"Code login failed on both servers");
            }

            return employee;
        }

        private async Task<T> TryApiWithFallback<T>(HttpClient client, string endpoint) where T : class
        {
            // Try primary server (apiLocal)
            var apiUrl = $"{Global.ApiUrls.apiLocal}{endpoint}";
            var result = await TryGetFromApi<T>(client, apiUrl, "apiLocal");
            if (result != null) return result;

            // Fallback to backup server (apiLocalLA)
            Console.WriteLine($"Primary server failed, trying backup LA server for: {endpoint}");
            var apiUrlLA = $"{Global.ApiUrls.apiLocalLA}{endpoint}";
            return await TryGetFromApi<T>(client, apiUrlLA, "apiLocalLA");
        }

        private async Task<T> TryGetFromApi<T>(HttpClient client, string url, string serverName) where T : class
        {
            try
            {
                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"{serverName} request failed with status: {response.StatusCode}");
                    return null;
                }

                var content = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrEmpty(content))
                {
                    Console.WriteLine($"{serverName} returned empty content");
                    return null;
                }

                return JsonConvert.DeserializeObject<T>(content);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{serverName} error: {ex.Message}");
                return null;
            }
        }

        private async Task<string> ProcessSuccessfulLogin(HttpClient client, object user)
        {
            if (user is xUser xUser)
            {
                Global.ObjClass.LoggedUser = xUser;
                Global.ObjClass.userid = xUser.Uid.ToString();
                Global.ObjClass.FullName = xUser.Fullname;
                await GetPermision(xUser.Id);
                await SetWorkPlace(xUser.Uid);
            }
            else if (user is Employee employee)
            {
                Global.ObjClass.userid = employee.EmpID;
                Global.ObjClass.FullName = employee.EmpName;
                await SetWorkPlace(employee.EmpID);
            }

            // Update employee information
            var empId = user is xUser u ? u.Uid : (user as Employee)?.EmpID;
            if (!string.IsNullOrEmpty(empId))
            {
                var apiEmployees = $"/cutting/GetEmployees?user={empId}";
                try
                {
                    var responseEmployees = await client.GetAsync(apiEmployees);
                    if (responseEmployees.IsSuccessStatusCode)
                    {
                        var contentEmployees = await responseEmployees.Content.ReadAsStringAsync();
                        var userEmployees = JsonConvert.DeserializeObject<Employee>(contentEmployees);

                        if (userEmployees != null)
                        {
                            Global.ObjClass.FullName = userEmployees.EmpName;
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Employee data fetch failed with status: {responseEmployees.StatusCode}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error fetching employee data: {ex.Message}");
                }
            }

            return "Ok";
        }
        #endregion
    }
}
