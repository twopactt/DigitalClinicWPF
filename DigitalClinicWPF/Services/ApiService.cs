using DigitalClinicWPF.Requests;
using DigitalClinicWPF.Responses;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace DigitalClinicWPF.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl = "https://localhost:7126";

        public ApiService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<LoginResponse> Login(string login, string password)
        {
            var request = new LoginRequest { Login = login, Password = password };

            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_baseUrl}/api/auth/login", content);

            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<LoginResponse>(responseJson);
                return result;
            }

            return new LoginResponse { Success = false, Message = "Ошибка подключения к серверу" };
        }
        public async Task<LogoutResponse> Logout()
        {
            var response = await _httpClient.PostAsync($"{_baseUrl}/api/auth/logout", null);

            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<LogoutResponse>(responseJson);
                return result;
            }

            return new LogoutResponse { Success = false, Message = "Ошибка при выходе" };
        }
    }
}
