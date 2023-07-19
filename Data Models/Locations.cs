using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Client.Data_Models
{
    public class Locations
    {
        public int LocationID { get; set; }

        [Required]
        public string Code { get; set; }

        [MaxLength(300)]
        [StringLength(300)]
        public string Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
