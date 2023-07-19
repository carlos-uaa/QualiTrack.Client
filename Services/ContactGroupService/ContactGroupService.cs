using DigitalPIR.Client.DataModels;
using System.Net.Http.Json;
using System.Text.Json;
using static System.Net.WebRequestMethods;

namespace DigitalPIR.Client.Services.ContactGroupService
{
    public class ContactGroupService : IContactGroupService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _options;

        public ContactGroupService(HttpClient http)
        {
            _http = http;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        public Task<ContactGroup> GetContactGroup(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<ContactGroup>> GetContactGroups()
        {
            return await _http.GetFromJsonAsync<List<ContactGroup>>("ContactGroup");
        }

        public async Task<ContactGroup> CreateContactGroup(ContactGroup group)
        {
            var response = await _http.PostAsJsonAsync("ContactGroup", group);
            group = await response.Content.ReadFromJsonAsync<ContactGroup>();
            return group;
        }

        public async Task<ContactGroup> UpdateContactGroup(ContactGroup group)
        {
            var response = await _http.PutAsJsonAsync("ContactGroup", group);
            group = await response.Content.ReadFromJsonAsync<ContactGroup>();
            return group;
        }

        public async Task<bool> DeleteContactGroup(ContactGroup group)
        {
            var response = await _http.DeleteAsync($"ContactGroup/{group.ContactGroupId}");
            return response.IsSuccessStatusCode;
        }
    }
}
