using DigitalPIR.Client.DataModels;
using DigitalPIR.Server.DTOs;
using Microsoft.JSInterop;
using MudBlazor;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace DigitalPIR.Client.Services.UserService
{
    public class UserService : IUserService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _options;
        private readonly IJSRuntime _js;
        private readonly ISnackbar _snackbar;

        public UserService(HttpClient http, IJSRuntime  jSRuntime, ISnackbar snackbar)
        {
            _http = http;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            _js = jSRuntime;
            _snackbar = snackbar;
        }

        public async Task<List<Users>?> GetUsers()
        {
            return await _http.GetFromJsonAsync<List<Users>>("User");
        }
        
        public async Task<List<Users>?> GetUsersByPosition(int position)
        {
            return await _http.GetFromJsonAsync<List<Users>>($"User/GetUsersByPosition/{position}");
        }

        public async Task<List<Users>?> GetUsersBySupplier(int supplierID)
        {
            return await _http.GetFromJsonAsync<List<Users>>($"User/GetUsersBySupplierId/{supplierID}");
        }
        public async Task<List<Users>?> GetInactiveUsers()
        {
            return await _http.GetFromJsonAsync<List<Users>>("User/GetInactiveUsers");
        }
        
        public async Task<List<Users>?> GetGenerals()
        {
            return await _http.GetFromJsonAsync<List<Users>>("User/GetGenerals");
        }

        public async Task<List<Users>?> GetforNG(string search)
        {
            return await _http.GetFromJsonAsync<List<Users>>($"User/GetforNG?search={search}");
        }

        public async Task<List<Users>?> GetUsersThatCanCreatePirs()
        {
            return await _http.GetFromJsonAsync<List<Users>>($"User/CreatePirs");
        }

        public async Task<Users> GetUserById(Guid id)
        {
            return await _http.GetFromJsonAsync<Users>($"User/{id}");
        }

        public async Task<Users> GetUserByBddID(int id)
        {
            return await _http.GetFromJsonAsync<Users>($"UserID/{id}");
        }

        public async Task<Users> CreateUser(DTOs.UserDto user)
        {
            var response = await _http.PostAsJsonAsync("User", user);

            if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                var error = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
                _snackbar.Add(error["message"], Severity.Error);
                throw new InvalidOperationException(error["message"]);
            }

            response.EnsureSuccessStatusCode(); // Asegura que no hayan otros errores

            var userRet = await response.Content.ReadFromJsonAsync<Users>();
            return userRet;
        }

        public async Task<UserNotFound> CreateUnregisteredUser(UserNotFound _newUser)
        {
            var response = await _http.PostAsJsonAsync($"UserNotFound", _newUser);

            if (response.IsSuccessStatusCode)
            {
                var newUser = await response.Content.ReadFromJsonAsync<UserNotFound>();
                return newUser;
            }
            else
            {
                await _js.InvokeVoidAsync("alert", $"Error Upload Data error: {response.Content.ReadAsStringAsync().Result}");
            }

            return null;

        }

        public async Task<Users> GetUserByObjectIdWithCollections(string ObjectId)
        {
            var response = await _http.GetAsync($"User/ByObjectId?ObjectId={ObjectId}&collections=true");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadFromJsonAsync<Users>();
                return content;
            }

            return null;
        }

        public async Task<Users?> UpdateUser(DTOs.UserDto user)
        {
            var response = await _http.PutAsJsonAsync("User", user);
            var userRet = await response.Content.ReadFromJsonAsync<Users>();
            return userRet;
        }

        public async Task<bool> ReactivateUser(Users user)
        {
            var response = await _http.DeleteAsync($"User/ReactivateUser/{user.UserID}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteUser(Users user)
        {
            var response = await _http.DeleteAsync($"User/{user.UserID}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> Hierarchy(string jsonString)
        {
            //jsonString = $"{{\"value\":{jsonString}}}";
			var request = new HttpRequestMessage(new HttpMethod("PATCH"), "User");

			request.Content = new StringContent(jsonString, Encoding.UTF8, "application/json");
			var response = await _http.SendAsync(request);

            return response.IsSuccessStatusCode;
        }

		public async Task<List<UserType>?> GetUserTypes()
        {
            return await _http.GetFromJsonAsync<List<UserType>>("UserType");
        }

        public async Task<List<UserType>?> GetPermitedTypes()
        {
            return await _http.GetFromJsonAsync<List<UserType>>("UserType/Permited");
        }

        public async Task<UserType> GetUserTypeById(int id)
        {
            return await _http.GetFromJsonAsync<UserType>($"UserType/{id}");
        }

        public async Task<UserType> CreateUserType(UserType type)
        {
            var response = await _http.PostAsJsonAsync("UserType", type);
            type = await response.Content.ReadFromJsonAsync<UserType>();
            return type;
        }

        public async Task<UserType?> UpdateUserType(UserType type)
        {
            var response = await _http.PutAsJsonAsync("UserType", type);
            type = await response.Content.ReadFromJsonAsync<UserType>();
            return type;
        }

        public async Task<bool> DeleteUserType(UserType type)
        {
            var response = await _http.DeleteAsync($"UserType/{type.UserTypeID}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<GetUsersTypeDto>?> GetAlternativeUserTypes(int userID)
        {
            return await _http.GetFromJsonAsync<List<GetUsersTypeDto>>($"UserType/GetAlternativeUserTypes/{userID}");
        }
    }
}
