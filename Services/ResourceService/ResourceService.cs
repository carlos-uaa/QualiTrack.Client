using DigitalPIR.Client.DTOs;
using Microsoft.JSInterop;

namespace DigitalPIR.Client.Services.ResourceService
{
    public class ResourceService : IResourceService
    {
        private readonly IJSRuntime _js;

        public ResourceService(IJSRuntime js)
        {
            _js = js;
        }

        public async Task<string> CreateAccessTokenAsync(string uri)
        {
            var token = Guid.NewGuid().ToString();
            await _js.InvokeVoidAsync("tokenStorage.save", token, uri);
            return token;
        }

        public async Task<string> ResolveTokenAsync(string token)
        {
            var uri = await _js.InvokeAsync<string>("tokenStorage.resolveAndRemove", token);
            return uri;
        }

    }

}
