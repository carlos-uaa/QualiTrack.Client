using DigitalPIR.Client.DataModels;
using System.Net.Http.Json;
using System.Text.Json;

namespace DigitalPIR.Client.Services.UserService
{
    public class UserService : IUserService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _options;

        public UserService(HttpClient http)
        {
            _http = http;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        public async Task<List<Users>?> GetUsers()
        {
            return await _http.GetFromJsonAsync<List<Users>>("User");
        }

        public async Task<List<Users>?> GetTechAndEngi(string search)
        {
            return await _http.GetFromJsonAsync<List<Users>>($"User/GetTandE?search={search}");
        }

        public async Task<Users> GetUserById(Guid id)
        {
            return await _http.GetFromJsonAsync<Users>($"User/{id}");
        }

        public async Task<Users> CreateUser(Users user)
        {
            var response = await _http.PostAsJsonAsync("User", user);
            user = await response.Content.ReadFromJsonAsync<Users>();
            return user;
        }

        public async Task<Users?> UpdateUser(Users user)
        {
            var response = await _http.PutAsJsonAsync("User", user);
            user = await response.Content.ReadFromJsonAsync<Users>();
            return user;
        }

        public async Task<bool> DeleteUser(Users user)
        {
            var response = await _http.DeleteAsync($"User/{user.UserID}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<UserType>?> GetUserTypes()
        {
            return await _http.GetFromJsonAsync<List<UserType>>("UserType");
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
    }
}
