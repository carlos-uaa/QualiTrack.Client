namespace DigitalPIR.Client.Services.ProgressService
{
    public class ProgressService
    {
        public event Action<double> OnProgressChanged;
        public void SetProgress(double value) => OnProgressChanged?.Invoke(value);
    }
}
