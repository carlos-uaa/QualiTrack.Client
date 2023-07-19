using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Client.DataModels
{
    public class Plants
    {
        public int PlantID { get; set; }

        [Required]
        [MaxLength(50)]
        [StringLength(50)]
        public string Code { get; set; }

        [Required]
        [MaxLength(50)]
        [StringLength(50)]
        public string Description { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;
    }
}
