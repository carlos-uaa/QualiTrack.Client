using DocumentFormat.OpenXml.Office.CustomUI;

namespace DigitalPIR.Client.Services.SharedServices.LoadingDialogService
{
    public interface ILoadingDialogService
    {
        Task Show(string text);

        Task<MudBlazor.IDialogReference> ShowReturn(string text);
        Task Hide();
    }
}
