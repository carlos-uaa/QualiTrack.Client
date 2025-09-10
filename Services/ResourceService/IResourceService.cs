using DigitalPIR.Client.DTOs;

namespace DigitalPIR.Client.Services.ResourceService
{
    public interface IResourceService
    {
        Task<string> CreateAccessTokenAsync(string uri);
        Task<string> ResolveTokenAsync(string token);
    }

}
