namespace DigitalPIR.Client.Services.SharedServices.LoadingDialogService
{
    public interface ILoadingDialogService
    {
        Task Show(string text);
        Task Hide();
    }
}
