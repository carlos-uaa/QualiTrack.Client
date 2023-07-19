using Microsoft.AspNetCore.Components.Forms;

namespace DigitalPIR.Client.Services.AreasFileService
{
    public interface IAreasFileService
    {
        Task<bool> UploadFiles(MultipartFormDataContent request);
    }
}
