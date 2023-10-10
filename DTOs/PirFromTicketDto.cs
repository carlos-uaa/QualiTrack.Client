namespace DigitalPIR.Client.DTOs
{
    public class PirFromTicketDto
    {
        public bool? FromTicket { get; set; } = false;
        public string? Part {get; set;}
        public string? Model { get; set;}
        public ResourceUri? Evidence { get; set; }
        public int? StaffID { get; set; }
    }
}
