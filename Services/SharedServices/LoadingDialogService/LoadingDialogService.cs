using DigitalPIR.Client.Shared;
using MudBlazor;

namespace DigitalPIR.Client.Services.SharedServices.LoadingDialogService
{
    public class LoadingDialogService : ILoadingDialogService
    {
        private readonly IDialogService _dialogService;
        private IDialogReference _dialogReference;

        public LoadingDialogService(IDialogService dialogService)
        {
            _dialogService = dialogService;
        }

        public async Task Show(string text)
        {
            var parameters = new DialogParameters();
            parameters.Add("ContentText", text);
            var options = new DialogOptions { CloseButton = false, DisableBackdropClick = true, MaxWidth = MaxWidth.Small, NoHeader = true};
            _dialogReference = _dialogService.Show<LoadingDialog>("Loading", parameters, options);
        }

        public async Task Hide()
        {
            _dialogReference?.Close();
        }
    }
}
