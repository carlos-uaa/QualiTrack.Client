namespace DigitalPIR.Client.DTOs
{
    public class ResourceItem
    {
        public ResourceUri Resource { get; set; } = new ResourceUri();
        public string? ThumbnailUrl { get; set; } // <-- la que se llena dinámicamente
    }
}
