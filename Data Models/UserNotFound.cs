namespace DigitalPIR.Client.DataModels
{
    public class UserNotFound
    {
        public int UserNotFoundId { get; set; }
        public string? ObjectId { get; set; }
        public string? Name { get; set; }
        public bool? IsActive { get; set; } = false;
    }
}