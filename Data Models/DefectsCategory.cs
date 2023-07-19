using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Client.DataModels
{
    public class DefectsCategory
    {
        public int DefectID { get; set; }

        [Required]
        public string Code { get; set; }

        [Required]
        public string Description { get; set; } = "";
        public bool IsActive { get; set; } = true;
    }
}
