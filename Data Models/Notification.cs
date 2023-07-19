using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Client.DataModels
{
    public class Notification
    {
        public int NotificationID { get; set; }

        [Required]
        [MaxLength(50)]
        [StringLength(50)]
        public string? MadeBy { get; set; }

        public int TargetRelation { get; set; }
        public string NotificationType { get; set; }
        public string? Message { get; set; }

        public virtual int? StaffId { get; set; }

        public bool IsAccepted { get; set; } = false;
        public DateTime EntryDate { get; set; } = DateTime.Now;
    }
}
