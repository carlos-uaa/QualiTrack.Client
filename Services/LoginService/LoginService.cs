using Microsoft.JSInterop;
using Newtonsoft.Json;
using System.Text;
using System.Text.Json.Serialization;
using System.Net.Http.Json;
using System.Net;
using System.Text.Json;

namespace DigitalPIR.Client.Services.LoginService
{
    public class LoginService : ILoginService
    {
        private readonly HttpClient _http;
        private readonly HttpClient _httpAD;
        private readonly IJSRuntime _js;

        // Constructor
        public LoginService(HttpClient http, HttpClient httpAD, IJSRuntime jSRuntime)
        {
            _http = http;
            _httpAD = httpAD;
            _js = jSRuntime;
        }

        public async Task<AD_User> LoginAD(string username, string password)
        {


            var data = new
            {
                username = username,
                password = password
            };

            var json = JsonConvert.SerializeObject(data);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await _http.PostAsync($"login?username={username}&password={password}", content);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    return null;
                }

                var result = await response.Content.ReadFromJsonAsync<AD_User>(); // Leemos la respuesta

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.ToString());
                return null;
            }

        }
    }
}
