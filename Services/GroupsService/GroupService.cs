using DigitalPIR.Client.Data_Models;
using DigitalPIR.Client.Services.GroupsService;
using System.Net.Http.Json;
using System.Text.Json;

namespace DigitalPIR.Client.Services.GroupsService
{
    public class GroupService : IGroupsService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _options;

        public GroupService(HttpClient http)
        {
            _http = http;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }
        public async Task<Groups> CreateGroup(Groups group)
        {
            var response = await _http.PostAsJsonAsync("Groups", group);
            group = await response.Content.ReadFromJsonAsync<Groups>();
            return group;
        }

        public async Task<bool> DeleteGroup(Groups group)
        {
            var response = await _http.DeleteAsync($"Groups/{group.GroupID}");
            return response.IsSuccessStatusCode;
        }

        public async Task<Groups> GetGroupById(int groupId)
        {
            return await _http.GetFromJsonAsync<Groups>($"Groups{groupId}");
        }

        public async Task<List<Groups>> GetGroups()
        {
            return await _http.GetFromJsonAsync<List<Groups>>("Groups");
        }

        public async Task<Groups> UpdateGroup(Groups group)
        {
            var response = await _http.PutAsJsonAsync("Groups", group);
            group = await response.Content.ReadFromJsonAsync<Groups>();
            return group;
        }
    }
}
