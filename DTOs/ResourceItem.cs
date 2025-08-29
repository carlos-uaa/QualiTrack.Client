namespace DigitalPIR.Client.DTOs
{
    public class ResourceItem
    {
        public ResourceUri Resource { get; set; }
        public string ThumbnailUrl { get; set; } // <-- la que se llena dinámicamente
    }
}
